using System;
using System.IO;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.Debugging;
using YesYourGraceAccess.Game;
using YesYourGraceAccess.Nav;
using YesYourGraceAccess.Speech;

namespace YesYourGraceAccess
{
    [BepInPlugin(Guid, Name, ModVersion.Value)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "com.hasajaza.yesyourgraceaccess";
        public const string Name = "Yes, Your Grace Access";

        private void Awake()
        {
            Log.Init(Logger);
            Log.Info(Name + " version " + ModVersion.Value + " starting.");
            try { ModConfig.Init(Config); }
            catch (Exception ex) { Log.Exception("ModConfig.Init", ex); }

            Safe.Run("Speech.Init", () =>
            {
                var backend = new UniversalSpeechBackend();
                string error;
                string pluginDir = Path.GetDirectoryName(Info.Location);
                if (!backend.Init(Paths.GameRootPath, pluginDir, ModConfig.SapiFallback.Value, out error))
                    Log.Error(string.Format(Str.SpeechFailedLog, error));
                Speaker.Init(backend);
            });

            Safe.Run("Harmony", () =>
            {
                var harmony = new Harmony(Guid);
                foreach (var type in typeof(Plugin).Assembly.GetTypes())
                {
                    try
                    {
                        // One patch class at a time, so a game change that breaks one patch does not stop the others.
                        if (type.GetCustomAttributes(typeof(HarmonyPatch), false).Length > 0)
                            harmony.CreateClassProcessor(type).Patch();
                    }
                    catch (Exception ex) { Log.Exception("Patch " + type.Name, ex); }
                }
            });

            Safe.Run("AutoReader.Init", AutoReader.Init);

            var go = new GameObject("YesYourGraceAccess");
            DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<Runner>();
        }
    }

    /// <summary>Per-frame driver. Every step is guarded, so one failure never stops the rest or the game.</summary>
    internal class Runner : MonoBehaviour
    {
        private bool _announced;
        private bool _suspended;
        private int _frames;

        private void Update()
        {
            _frames++;
            if (!_announced && _frames > 2)
            {
                _announced = true;
                string text = string.Format(Str.Loaded, ModVersion.Value);
                Log.Info(text);
                Speaker.Say(text);
            }

            Safe.Run("Runner.Diagnostics", Diagnostics.ReportSettingsOnce);
            Safe.Run("Runner.EventSystem", () => { if (!_suspended) Navigator.UpdateEventSystem(); });
            Safe.Run("Runner.Refresh", () => { if (!_suspended) Navigator.Refresh(false); });
            Safe.Run("Runner.AutoReader", AutoReader.Update);
            Safe.Run("Runner.TextWatcher", TextWatcher.Update);
            Safe.Run("Runner.StateWatcher", StateWatcher.Update);
            Safe.Run("Runner.Situation", Situation.Update);
            Safe.Run("Runner.DialogueLog", DialogueLog.Update);
            Safe.Run("Runner.Pending", Navigator.UpdatePending);

            if (!Application.isFocused) return;
            Safe.Run("Runner.Keys", HandleKeys);
        }

        private void HandleKeys()
        {
            if (!Input.anyKeyDown) return;
            if (ModConfig.Pressed("SuspendKeys"))
            {
                _suspended = !_suspended;
                if (_suspended) Navigator.RestoreEventSystem();
                Speaker.Say(_suspended ? Str.ModPaused : Str.ModResumed);
                return;
            }
            if (_suspended) return;
            if (Navigator.IsTyping()) return;

            foreach (var pair in ModConfig.AllKeys())
                if (pair.Value.IsDown()) Diagnostics.CheckConflicts(pair.Key);

            if (ModConfig.Pressed("HistoryBack")) { Speaker.Browse(-1); return; }
            if (ModConfig.Pressed("HistoryForward")) { Speaker.Browse(1); return; }
            if (ModConfig.Pressed("RepeatLast")) { Speaker.RepeatLast(); return; }
            if (ModConfig.Pressed("Dump"))
            {
                Speaker.Say(Diagnostics.WriteDump() ? Str.DumpSaved : Str.DumpFailed);
                return;
            }
            if (ModConfig.Pressed("TimedChoices")) { TimedChoices.Toggle(); return; }
            if (ModConfig.Pressed("VerboseLog"))
            {
                ModConfig.VerboseLogging.Value = !ModConfig.VerboseLogging.Value;
                Speaker.Say(ModConfig.VerboseLogging.Value ? Str.VerboseOn : Str.VerboseOff);
                return;
            }
            Navigator.HandleKeys();
        }

        private void OnDestroy()
        {
            Safe.Run("Runner.OnDestroy", Navigator.RestoreEventSystem);
        }
    }
}
