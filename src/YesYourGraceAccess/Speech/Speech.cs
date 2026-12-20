using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using YesYourGraceAccess.Core;

namespace YesYourGraceAccess.Speech
{
    /// <summary>Speech backend. The rest of the mod only talks to this interface.</summary>
    internal interface ISpeech
    {
        bool Available { get; }
        string Describe();
        void Speak(string text, bool interrupt);
        void Braille(string text);
        void Stop();
    }

    /// <summary>
    /// Universal Speech (github.com/qtnc/UniversalSpeech), 32-bit build, placed next to the game exe together
    /// with its 32-bit helpers (nvdaControllerClient.dll and others). It picks NVDA, JAWS (through JAWS's
    /// COM API, which JAWS registers for 32-bit programs), other screen readers, or SAPI.
    /// Signatures from include/UniversalSpeech.h (cdecl, wide strings).
    /// </summary>
    internal sealed class UniversalSpeechBackend : ISpeech
    {
        private const string Lib = "UniversalSpeech";
        private const int SP_ENABLE_NATIVE_SPEECH = 0xFFFF;
        private const int SP_ENGINE = 0x40000;

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        private static extern int speechSay([MarshalAs(UnmanagedType.LPWStr)] string str, int interrupt);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        private static extern int brailleDisplay([MarshalAs(UnmanagedType.LPWStr)] string str);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        private static extern int speechStop();

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        private static extern int speechGetValue(int what);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        private static extern int speechSetValue(int what, int value);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr speechGetString(int what);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl, EntryPoint = "jfwLoad")]
        private static extern int jfwLoad();

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl, EntryPoint = "jfwIsAvailable")]
        private static extern int jfwIsAvailable();

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadLibraryW(string path);

        public bool Available { get; private set; }
        private string _loadedFrom;

        public bool Init(string gameRoot, string pluginDir, bool sapiFallback, out string error)
        {
            error = null;
            try
            {
                // Load explicitly from the game folder (or the plugin folder) so the DllImports above find it.
                string[] dirs = { gameRoot, pluginDir };
                foreach (string dir in dirs)
                {
                    if (string.IsNullOrEmpty(dir)) continue;
                    string path = Path.Combine(dir, "UniversalSpeech.dll");
                    if (!File.Exists(path)) continue;
                    IntPtr h = LoadLibraryW(path);
                    if (h != IntPtr.Zero) { _loadedFrom = path; break; }
                    error = "Found " + path + " but Windows could not load it (error " + Marshal.GetLastWin32Error() + "). It must be the 32-bit DLL.";
                }
                if (_loadedFrom == null)
                {
                    if (error == null) error = "UniversalSpeech.dll was not found next to the game exe (" + gameRoot + ")";
                    return false;
                }
                speechSetValue(SP_ENABLE_NATIVE_SPEECH, sapiFallback ? 1 : 0);
                Available = true;
                Log.Info("Universal Speech loaded from " + _loadedFrom + ". Engine: " + (EngineName() ?? "none detected yet") + ".");
                CheckJaws();
                return true;
            }
            catch (Exception ex)
            {
                error = ex.GetType().Name + ": " + ex.Message;
                Available = false;
                return false;
            }
        }

        /// <summary>JAWS is reached from this 32-bit process through Universal Speech's COM route; log whether that works.</summary>
        private void CheckJaws()
        {
            try
            {
                if (jfwIsAvailable() == 0) { Log.Info("JAWS is not running."); return; }
                int ok = jfwLoad();
                if (ok != 0) Log.Info("JAWS is running and its API (FreedomSci.JawsApi) was opened from the 32-bit game process.");
                else Log.Warn("JAWS is running but its API (FreedomSci.JawsApi) could not be created. Speech may fall back to SAPI. Reinstalling or repairing JAWS registers the API again.");
            }
            catch (Exception ex) { Log.Warn("JAWS check failed: " + ex.Message); }
        }

        public string EngineName()
        {
            try
            {
                int index = speechGetValue(SP_ENGINE);
                if (index < 0) return null;
                IntPtr p = speechGetString(SP_ENGINE + index);
                return p == IntPtr.Zero ? null : Marshal.PtrToStringUni(p);
            }
            catch { return null; }
        }

        public string Describe() { return "Universal Speech (" + (EngineName() ?? "no engine") + ")"; }

        public void Speak(string text, bool interrupt)
        {
            if (!Available) return;
            try { speechSay(text, interrupt ? 1 : 0); }
            catch (Exception ex) { Log.Exception("speechSay", ex); }
        }

        public void Braille(string text)
        {
            if (!Available) return;
            try { brailleDisplay(text); }
            catch (Exception ex) { Log.Exception("brailleDisplay", ex); }
        }

        public void Stop()
        {
            if (!Available) return;
            try { speechStop(); }
            catch (Exception ex) { Log.Exception("speechStop", ex); }
        }
    }

    /// <summary>Single path for everything the mod says: cleaning, duplicate filter, history, braille, log.</summary>
    internal static class Speaker
    {
        private const int HistoryLimit = 100;
        private static ISpeech _backend;
        private static readonly List<string> _history = new List<string>();
        private static int _historyIndex = -1;
        private static string _lastAuto;
        private static float _lastAutoTime = -100f;

        public static void Init(ISpeech backend) { _backend = backend; }

        public static bool Available { get { return _backend != null && _backend.Available; } }

        /// <summary>Speak in answer to a key press: interrupts.</summary>
        public static void Say(string text) { Output(text, true, false); }

        /// <summary>Automatic speech: queued after what is being said, duplicates dropped.</summary>
        public static void Queue(string text) { Output(text, false, true); }

        /// <summary>Automatic speech that should cut off the previous message (for example a new screen).</summary>
        public static void SayAuto(string text) { Output(text, true, true); }

        private static void Output(string text, bool interrupt, bool automatic)
        {
            text = UI.TextUtil.Clean(text);
            if (string.IsNullOrEmpty(text)) return;
            float now = UnityEngine.Time.realtimeSinceStartup;
            if (automatic)
            {
                if (text == _lastAuto && now - _lastAutoTime < ModConfig.DuplicateWindowSeconds.Value) return;
                _lastAuto = text;
                _lastAutoTime = now;
            }
            _history.Add(text);
            if (_history.Count > HistoryLimit) _history.RemoveAt(0);
            _historyIndex = -1;
            Log.Debug("SAY" + (interrupt ? "!" : "+") + " " + text);
            if (_backend == null || !_backend.Available) return;
            _backend.Speak(text, interrupt);
            if (ModConfig.Braille.Value) _backend.Braille(text);
        }

        public static void RepeatLast()
        {
            if (_history.Count == 0) { SpeakRaw(Str.NothingSpoken); return; }
            SpeakRaw(_history[_history.Count - 1]);
        }

        /// <summary>Browse the history without adding to it. delta -1 = older, +1 = newer.</summary>
        public static void Browse(int delta)
        {
            if (_history.Count == 0) { SpeakRaw(Str.NothingSpoken); return; }
            if (_historyIndex < 0) _historyIndex = _history.Count - 1;
            int target = _historyIndex + delta;
            if (target < 0) { SpeakRaw(Str.HistoryStart + ". " + _history[0]); _historyIndex = 0; return; }
            if (target >= _history.Count) { SpeakRaw(Str.HistoryEnd + ". " + _history[_history.Count - 1]); _historyIndex = _history.Count - 1; return; }
            _historyIndex = target;
            SpeakRaw(string.Format(Str.HistoryItem, target + 1, _history.Count, _history[target]));
        }

        private static void SpeakRaw(string text)
        {
            if (_backend == null || !_backend.Available) { Log.Debug("SAY(raw) " + text); return; }
            _backend.Speak(text, true);
            if (ModConfig.Braille.Value) _backend.Braille(text);
        }

        public static void Stop() { if (_backend != null) _backend.Stop(); }
    }
}
