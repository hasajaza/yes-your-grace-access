using System;
using System.Collections.Generic;
using BepInEx.Logging;

namespace YesYourGraceAccess.Core
{
    /// <summary>
    /// All log lines start with [YYGAccess]. Errors from repeating code (per-frame handlers, patches)
    /// are written once per context so the log stays readable.
    /// </summary>
    internal static class Log
    {
        private const string Prefix = "[YYGAccess] ";
        private static ManualLogSource _source;
        private static readonly HashSet<string> _reported = new HashSet<string>();

        public static bool Verbose { get; set; }

        public static void Init(ManualLogSource source) { _source = source; }

        public static void Info(string message) { Write(LogLevel.Info, message); }
        public static void Warn(string message) { Write(LogLevel.Warning, message); }
        public static void Error(string message) { Write(LogLevel.Error, message); }

        /// <summary>Only written when verbose logging is on (Ctrl+Shift+L or the config).</summary>
        public static void Debug(string message)
        {
            if (Verbose) Write(LogLevel.Info, "(verbose) " + message);
        }

        /// <summary>Logs an exception once for this context; later identical failures are counted silently.</summary>
        public static void Exception(string context, Exception ex)
        {
            string key = context + "|" + (ex == null ? "" : ex.GetType().Name + ":" + ex.Message);
            if (_reported.Contains(key)) return;
            if (_reported.Count > 2000) _reported.Clear();
            _reported.Add(key);
            Write(LogLevel.Error, "Error in " + context + ": " + ex + " (further identical errors here are not logged)");
        }

        private static void Write(LogLevel level, string message)
        {
            try
            {
                if (_source != null) _source.Log(level, Prefix + message);
                else UnityEngine.Debug.Log(Prefix + message);
            }
            catch
            {
                // Logging must never break the game.
            }
        }
    }

    /// <summary>Runs code so that a failure is logged and never escapes into the game.</summary>
    internal static class Safe
    {
        public static void Run(string context, Action action)
        {
            try { action(); }
            catch (Exception ex) { Log.Exception(context, ex); }
        }

        public static T Get<T>(string context, Func<T> func, T fallback = default(T))
        {
            try { return func(); }
            catch (Exception ex) { Log.Exception(context, ex); return fallback; }
        }
    }
}
