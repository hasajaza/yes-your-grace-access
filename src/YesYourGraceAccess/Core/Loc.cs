using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace YesYourGraceAccess.Core
{
    /// <summary>
    /// The mod's messages in the game's language. Translations are embedded from Lang/&lt;code&gt;.txt (lines Key=text);
    /// the game's language numbers (AC Options.GetLanguage, the order of the SpeechManager's languages) are
    /// 0 English, 1 Chinese, 2 French, 3 German, 4 Russian, 5 Polish, 6 Japanese, 7 Spanish, 8 Italian, 9 Portuguese (Brazil).
    /// A message missing from a translation is spoken in English.
    /// </summary>
    internal static class Loc
    {
        public static readonly string[] Codes = { "en", "zh", "fr", "de", "ru", "pl", "ja", "es", "it", "pt" };
        private static readonly Dictionary<string, string>[] _tables = new Dictionary<string, string>[Codes.Length];
        private static readonly bool[] _loaded = new bool[Codes.Length];

        public static string Get(string key, string english)
        {
            int lang = Current();
            if (lang <= 0 || lang >= Codes.Length) return english;
            var table = Table(lang);
            string v;
            return table != null && table.TryGetValue(key, out v) && v.Length > 0 ? v : english;
        }

        /// <summary>The language of the mod's messages: the setting, or the game's language when it is "auto".</summary>
        public static int Current()
        {
            try
            {
                string setting = ModConfig.MessageLanguage != null ? ModConfig.MessageLanguage.Value : "auto";
                if (!string.IsNullOrEmpty(setting) && !setting.Equals("auto", StringComparison.OrdinalIgnoreCase))
                {
                    int i = Array.IndexOf(Codes, setting.Trim().ToLowerInvariant());
                    if (i >= 0) return i;
                }
                return AC.Options.GetLanguage();
            }
            catch { return 0; }
        }

        private static Dictionary<string, string> Table(int lang)
        {
            if (_loaded[lang]) return _tables[lang];
            _loaded[lang] = true;
            try
            {
                var asm = Assembly.GetExecutingAssembly();
                using (var stream = asm.GetManifestResourceStream("Lang." + Codes[lang] + ".txt"))
                {
                    if (stream == null) return null;
                    var table = new Dictionary<string, string>();
                    using (var reader = new StreamReader(stream, Encoding.UTF8))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line.Length == 0 || line[0] == '#') continue;
                            int eq = line.IndexOf('=');
                            if (eq <= 0) continue;
                            table[line.Substring(0, eq).Trim()] = line.Substring(eq + 1).Trim();
                        }
                    }
                    _tables[lang] = table;
                    Log.Info("Messages in " + Codes[lang] + ": " + table.Count + " translated.");
                }
            }
            catch (Exception ex) { Log.Exception("Loc.Table", ex); }
            return _tables[lang];
        }
    }
}
