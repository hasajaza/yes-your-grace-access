using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;

namespace YesYourGraceAccess.Core
{
    internal enum Verbosity { Low, Normal, High }

    /// <summary>A key with exact modifiers, for example "Ctrl+Shift+D". Left and right modifier keys both count.</summary>
    internal sealed class KeyCombo
    {
        public KeyCode Key;
        public bool Ctrl, Shift, Alt;

        public static KeyCombo Parse(string text)
        {
            var combo = new KeyCombo { Key = KeyCode.None };
            if (string.IsNullOrEmpty(text)) return combo;
            foreach (string raw in text.Split('+'))
            {
                string part = raw.Trim();
                if (part.Length == 0) continue;
                string lower = part.ToLowerInvariant();
                if (lower == "ctrl" || lower == "control") combo.Ctrl = true;
                else if (lower == "shift") combo.Shift = true;
                else if (lower == "alt") combo.Alt = true;
                else
                {
                    try { combo.Key = (KeyCode)Enum.Parse(typeof(KeyCode), part, true); }
                    catch { Log.Warn("Unknown key name in config: '" + part + "' in '" + text + "'"); combo.Key = KeyCode.None; }
                }
            }
            return combo;
        }

        public static bool CtrlHeld { get { return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl); } }
        public static bool ShiftHeld { get { return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift); } }
        public static bool AltHeld { get { return Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt) || Input.GetKey(KeyCode.AltGr); } }

        public bool IsDown()
        {
            if (Key == KeyCode.None) return false;
            if (!Input.GetKeyDown(Key)) return false;
            return CtrlHeld == Ctrl && ShiftHeld == Shift && AltHeld == Alt;
        }

        public override string ToString()
        {
            string s = "";
            if (Ctrl) s += "Ctrl+";
            if (Shift) s += "Shift+";
            if (Alt) s += "Alt+";
            return s + Key;
        }
    }

    internal static class ModConfig
    {
        private static ConfigFile _file;
        private static readonly Dictionary<string, KeyCombo> _keys = new Dictionary<string, KeyCombo>();
        private static readonly Dictionary<string, ConfigEntry<string>> _keyEntries = new Dictionary<string, ConfigEntry<string>>();

        // Automatic speech
        public static ConfigEntry<bool> AutoDialogue;
        public static ConfigEntry<bool> AutoBackgroundDialogue;
        public static ConfigEntry<bool> AutoChoices;
        public static ConfigEntry<bool> AutoNotifications;
        public static ConfigEntry<bool> AutoResourceChanges;
        public static ConfigEntry<bool> AutoWeekChange;
        public static ConfigEntry<bool> AutoPetitioners;
        public static ConfigEntry<bool> AutoPopups;
        public static ConfigEntry<bool> AutoTooltips;
        public static ConfigEntry<bool> AutoLetters;
        public static ConfigEntry<bool> AutoMessages;
        public static ConfigEntry<bool> WaitHints;
        public static ConfigEntry<bool> ReviewDuringScenes;
        public static ConfigEntry<bool> TrailLog;
        public static ConfigEntry<bool> AutoHints;

        // Behaviour
        public static ConfigEntry<bool> HoverOnFocus;
        public static ConfigEntry<bool> TakeOverUiNavigation;
        public static ConfigEntry<Verbosity> VerbosityLevel;
        public static ConfigEntry<bool> AnnouncePositions;
        public static ConfigEntry<bool> WaitForTimedChoices;

        // Speech
        public static ConfigEntry<bool> Braille;
        public static ConfigEntry<string> MessageLanguage;
        public static ConfigEntry<bool> SapiFallback;
        public static ConfigEntry<float> DuplicateWindowSeconds;

        // Debug
        public static ConfigEntry<bool> VerboseLogging;
        public static ConfigEntry<bool> LogKeyConflicts;

        public static void Init(ConfigFile file)
        {
            _file = file;

            AutoDialogue = file.Bind("Speak automatically", "Dialogue", true, "Read every dialogue line with the speaker's name as it appears.");
            AutoBackgroundDialogue = file.Bind("Speak automatically", "BackgroundDialogue", true, "Also read background lines (remarks that do not stop the game).");
            AutoChoices = file.Bind("Speak automatically", "Choices", true, "Announce dialogue choices when they appear.");
            AutoNotifications = file.Bind("Speak automatically", "Notifications", true, "Read the game's notifications (resource changes, agents, entries).");
            AutoResourceChanges = file.Bind("Speak automatically", "ResourceChanges", true, "Announce changes of gold, supplies, army and happiness that the game did not already notify.");
            AutoWeekChange = file.Bind("Speak automatically", "WeekChange", true, "Announce the new week.");
            AutoPetitioners = file.Bind("Speak automatically", "Petitioners", true, "Announce how many petitioners wait when the queue changes.");
            AutoPopups = file.Bind("Speak automatically", "Popups", true, "Read the text of windows and popups when they open.");
            AutoTooltips = file.Bind("Speak automatically", "TooltipsOnFocus", true, "Read details and info texts that change when an item gets focus or is used.");
            AutoLetters = file.Bind("Speak automatically", "Letters", true, "Read letters when they are opened.");
            AutoMessages = file.Bind("Speak automatically", "Messages", true, "Read short messages such as 'No pigeons available' when the game shows them.");
            ReviewDuringScenes = file.Bind("Navigation", "ReviewDialogueDuringScenes", true, "While a scene or conversation plays and the room is the current area, the arrows, Home, End and R go over the dialogue lines instead of the room.");
            WaitHints = file.Bind("Speak automatically", "WaitHints", true, "Say 'press Enter to continue' once when a dialogue line has waited a while for you.");
            TrailLog = file.Bind("Debugging", "TrailLog", true, "Write what happens in the game (screens, menus, scenes, lines, your Enter presses) to LogOutput.log, so problems can be found.");
            AutoHints = file.Bind("Speak automatically", "Hints", true, "Read tutorial boxes and hints when they appear.");

            HoverOnFocus = file.Bind("Behaviour", "HoverOnFocus", true, "When an item gets focus, act as if the mouse moved over it, so the game shows the same hover details a sighted player sees.");
            TakeOverUiNavigation = file.Bind("Behaviour", "TakeOverUiNavigation", true, "Let the mod handle arrow keys and Enter in menus, so Unity's own keyboard navigation does not move focus a second time.");
            VerbosityLevel = file.Bind("Behaviour", "Verbosity", Verbosity.Normal, "Low: labels only. Normal: labels and roles. High: also positions like 3 of 10.");
            AnnouncePositions = file.Bind("Behaviour", "AnnouncePositions", false, "Always say the position in the list (same as Verbosity High).");
            WaitForTimedChoices = file.Bind("Behaviour", "WaitForTimedChoices", true, "Stop the countdown of timed dialogue choices (5 to 10 seconds in the game), so there is time to hear every answer. The answer the game would pick when time runs out stays in the list. Also toggled with Ctrl+Shift+T. Set to false to keep the game's timer.");

            MessageLanguage = file.Bind("Speech", "MessageLanguage", "auto", "Language of the mod's own messages: auto (the game's language), en, zh, fr, de, ru, pl, ja, es, it or pt. The game's texts are always in the game's language.");
            Braille = file.Bind("Speech", "Braille", true, "Also send messages to the braille display.");
            SapiFallback = file.Bind("Speech", "SapiFallback", true, "Use Windows SAPI voices when no screen reader is running.");
            DuplicateWindowSeconds = file.Bind("Speech", "DuplicateWindowSeconds", 1.0f, "Automatic messages identical to the previous one within this many seconds are not repeated.");

            VerboseLogging = file.Bind("Debug", "VerboseLogging", false, "Write detailed log lines (also toggled with Ctrl+Shift+L).");
            LogKeyConflicts = file.Bind("Debug", "LogKeyConflicts", true, "Log a warning when a mod key also triggers one of the game's input buttons.");

            BindKey("Next", "DownArrow", "Next item in the current list.");
            BindKey("Previous", "UpArrow", "Previous item in the current list.");
            BindKey("First", "Home", "First item.");
            BindKey("Last", "End", "Last item.");
            BindKey("Activate", "Return", "Activate the current item (Space is not used: the game uses Space to fast forward).");
            BindKey("Examine", "Shift+Return", "In a room: look at the current person or object.");
            BindKey("Increase", "RightArrow", "Change a value up, or next option.");
            BindKey("Decrease", "LeftArrow", "Change a value down, or previous option.");
            BindKey("NextRegion", "Tab", "Next area of the screen.");
            BindKey("PreviousRegion", "Shift+Tab", "Previous area of the screen.");
            BindKey("Repeat", "R", "Repeat the current item.");
            BindKey("ReadAll", "Ctrl+R", "Read the whole current area, or the current dialogue again.");
            BindKey("Details", "T", "Read the tooltip or details of the current item.");
            BindKey("Info", "I", "Information about the current character or petitioner.");
            BindKey("Status", "S", "Status summary: week, resources, agents, petitioners.");
            BindKey("Tasks", "Q", "What to do now: what the game waits for on this screen, then petitioners, letters, family members who need you, whether the week can end.");
            BindKey("LinePrevious", "Alt+UpArrow", "Previous dialogue line.");
            BindKey("LineNext", "Alt+DownArrow", "Next dialogue line.");
            BindKey("WordPrevious", "Alt+LeftArrow", "Previous word of the dialogue line.");
            BindKey("WordNext", "Alt+RightArrow", "Next word of the dialogue line.");
            BindKey("Inventory", "V", "Go to the king's inventory (the items he carries, such as the crown).");
            BindKey("Archives", "A", "Open the Archives (the game's record of hearings and family matters), as the Archives button on the resource panel does.");
            BindKey("Map", "M", "Open the Map (locations and agents to send), as the Map button on the resource panel does.");
            BindKey("Allies", "L", "Open the Allies (lords), as the Allies button on the resource panel does.");
            BindKey("Agents", "G", "Open the Agents panel, as the Agents button on the resource panel does.");
            BindKey("Options", "O", "Open the game's Options, as the Options button on the resource panel does.");
            BindKey("NextWeek", "N", "End the week with the Next Turn button (press twice).");
            BindKey("CastleMap", "C", "Walk to the nearest room exit, which opens the castle map.");
            BindKey("Petitioner", "P", "Go to the first petitioner in the room list.");
            BindKey("Throne", "K", "Go to the throne in the room list.");
            BindKey("Door", "D", "Use the nearest door of the room (the Castle Wall's doors, the Gardens' door).");
            BindKey("MapEntry", "E", "On a place of the map: read its Archives entry (the hearing it belongs to), without opening the Archives.");
            BindKey("Gold", "Alt+G", "Gold.");
            BindKey("Supplies", "Alt+U", "Supplies.");
            BindKey("Army", "Alt+A", "Army.");
            BindKey("Happiness", "Alt+H", "Happiness.");
            BindKey("Week", "Alt+W", "Week and time left.");
            BindKey("Supplies2", "Alt+S", "Supplies (second key, as Alt+U).");
            BindKey("Agents2", "Alt+E", "Agents available now: generals, witches, hunters, pigeons.");
            BindKey("Help", "F1", "Help for the current screen.");
            BindKey("HistoryBack", "Ctrl+Shift+UpArrow", "Previous message in the speech history.");
            BindKey("HistoryForward", "Ctrl+Shift+DownArrow", "Next message in the speech history.");
            BindKey("RepeatLast", "Ctrl+Shift+R", "Repeat the last spoken message.");
            BindKey("Dump", "Ctrl+Shift+D", "Write a debug dump of the current screen.");
            BindKey("VerboseLog", "Ctrl+Shift+L", "Turn verbose logging on or off.");
            BindKey("TimedChoices", "Ctrl+Shift+T", "Stop the timer of timed dialogue choices, or keep the game's timer.");
            BindKey("SuspendKeys", "Ctrl+Shift+F12", "Turn all other mod keys off or on (in case of a conflict).");

            Log.Verbose = VerboseLogging.Value;
        }

        private static void BindKey(string name, string def, string description)
        {
            var entry = _file.Bind("Keys", name, def, description + " Format: Ctrl+Shift+Alt+KeyName (Unity KeyCode names).");
            _keyEntries[name] = entry;
            _keys[name] = KeyCombo.Parse(entry.Value);
            entry.SettingChanged += (s, e) => _keys[name] = KeyCombo.Parse(entry.Value);
        }

        public static KeyCombo Key(string name)
        {
            KeyCombo k;
            return _keys.TryGetValue(name, out k) ? k : new KeyCombo { Key = KeyCode.None };
        }

        public static bool Pressed(string name) { return Key(name).IsDown(); }

        public static IEnumerable<KeyValuePair<string, KeyCombo>> AllKeys() { return _keys; }

        public static bool SayRoles { get { return VerbosityLevel.Value != Verbosity.Low; } }
        public static bool SayPositions { get { return VerbosityLevel.Value == Verbosity.High || AnnouncePositions.Value; } }
    }
}
