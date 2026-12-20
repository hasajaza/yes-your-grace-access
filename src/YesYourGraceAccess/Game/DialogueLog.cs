using System.Collections.Generic;
using AC;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.UI;

namespace YesYourGraceAccess.Game
{
    /// <summary>
    /// The dialogue lines said so far (as AutoReader reads them), to go back over them line by line and word by word.
    /// A new conversation starts at the first line said after a moment of normal play.
    /// </summary>
    internal static class DialogueLog
    {
        private const int Max = 300;
        private static readonly List<string> _lines = new List<string>();
        private static int _line = -1;      // line under review
        private static int _word = -1;      // word under review in that line, -1 = none yet
        private static int _start;          // first line of the current conversation
        private static bool _newConversation = true;

        public static void Add(string line)
        {
            if (!TextUtil.HasContent(line)) return;
            if (_newConversation) { _start = _lines.Count; _newConversation = false; }
            _lines.Add(line);
            if (_lines.Count > Max)
            {
                int cut = _lines.Count - Max;
                _lines.RemoveRange(0, cut);
                _start = System.Math.Max(0, _start - cut);
            }
            _line = _lines.Count - 1;
            _word = -1;
        }

        /// <summary>Called every frame: normal play between lines ends the current conversation.</summary>
        public static void Update()
        {
            if (Situation.State == GameState.Normal && Situation.HeldLine() == null) _newConversation = true;
        }

        public static void MoveLine(int delta)
        {
            if (_lines.Count == 0) { Speech.Speaker.Say(Str.NoDialogueYet); return; }
            int target = _line + delta;
            string edge = null;
            if (target < _start) { target = _start; edge = Str.FirstLine; }
            if (target > _lines.Count - 1) { target = _lines.Count - 1; edge = Str.LastLine; }
            _line = target; _word = -1;
            Speech.Speaker.Say(TextUtil.Join(". ", edge, _lines[_line]));
        }

        public static void FirstOrLast(bool last)
        {
            if (_lines.Count == 0) { Speech.Speaker.Say(Str.NoDialogueYet); return; }
            _line = last ? _lines.Count - 1 : _start; _word = -1;
            Speech.Speaker.Say(_lines[_line]);
        }

        public static void Repeat()
        {
            if (_lines.Count == 0) { Speech.Speaker.Say(Str.NoDialogueYet); return; }
            if (_line < 0 || _line >= _lines.Count) _line = _lines.Count - 1;
            _word = -1;
            Speech.Speaker.Say(_lines[_line]);
        }

        public static void MoveWord(int delta)
        {
            if (_lines.Count == 0) { Speech.Speaker.Say(Str.NoDialogueYet); return; }
            if (_line < 0 || _line >= _lines.Count) _line = _lines.Count - 1;
            string[] words = _lines[_line].Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0) return;
            int target = _word < 0 ? (delta > 0 ? 0 : words.Length - 1) : _word + delta;
            if (target < 0) { _word = 0; Speech.Speaker.Say(Str.FirstWord + ". " + words[0]); return; }
            if (target >= words.Length) { _word = words.Length - 1; Speech.Speaker.Say(Str.LastWord + ". " + words[_word]); return; }
            _word = target;
            Speech.Speaker.Say(words[_word]);
        }
    }
}
