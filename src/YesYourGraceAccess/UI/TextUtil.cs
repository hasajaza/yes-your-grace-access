using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace YesYourGraceAccess.UI
{
    internal static class TextUtil
    {
        private static readonly Regex Tags = new Regex(@"<\/?(b|i|u|s|color|size|material|quad|sprite|font|mark|sup|sub|link|align|alpha|cspace|indent|line-height|line-indent|lowercase|uppercase|smallcaps|margin|mspace|noparse|nobr|page|pos|rotate|style|voffset|width|gradient)(=[^>]*)?>", RegexOptions.IgnoreCase);
        private static readonly Regex Spaces = new Regex(@"[ \t ]+");
        private static readonly Regex Breaks = new Regex(@"\s*[\r\n]+\s*");

        /// <summary>Removes rich-text tags and collapses whitespace. Line breaks become a single space.</summary>
        public static string Clean(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            string s = Tags.Replace(text, string.Empty);
            s = Breaks.Replace(s, " ");
            s = Spaces.Replace(s, " ");
            return s.Trim();
        }

        public static bool HasContent(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            for (int i = 0; i < text.Length; i++) if (!char.IsWhiteSpace(text[i])) return true;
            return false;
        }

        /// <summary>Joins non-empty parts with the separator, skipping exact repeats.</summary>
        public static string Join(string separator, IEnumerable<string> parts)
        {
            var sb = new StringBuilder();
            var seen = new HashSet<string>();
            foreach (string p in parts)
            {
                string c = Clean(p);
                if (c.Length == 0 || seen.Contains(c)) continue;
                seen.Add(c);
                if (sb.Length > 0)
                {
                    // "...the walls." + ". " + "Continue": the sentence already ends, so only the space is added.
                    char last = sb[sb.Length - 1];
                    bool ended = last == '.' || last == '!' || last == '?' || last == '\u3002' || last == '\uFF01' || last == '\uFF1F';
                    sb.Append(ended && separator.StartsWith(".") ? separator.Substring(1) : separator);
                }
                sb.Append(c);
            }
            return sb.ToString();
        }

        public static string Join(string separator, params string[] parts) { return Join(separator, (IEnumerable<string>)parts); }

        /// <summary>Turns internal object names like "Next Turn Inactive" or "goldIcon" into speakable words.</summary>
        public static string Humanize(string name)
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;
            string s = name.Replace("(Clone)", "").Replace('_', ' ').Replace('-', ' ');
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (i > 0 && char.IsUpper(c) && char.IsLower(s[i - 1])) sb.Append(' ');
                sb.Append(c);
            }
            return Clean(sb.ToString());
        }

        /// <summary>Signed number, for example +5 or -3.</summary>
        public static string Signed(int value) { return value > 0 ? "+" + value : value.ToString(); }
    }
}
