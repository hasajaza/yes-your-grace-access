using System;
using System.Collections.Generic;
using AC;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.Speech;
using YesYourGraceAccess.UI;

namespace YesYourGraceAccess.Game
{
    /// <summary>
    /// Automatic announcements. Dialogue, conversations and scene changes come from Adventure Creator's own
    /// EventManager events; notifications and letters from Harmony postfixes on the game's methods; resources,
    /// week, queue and map messages from AC global variables, compared every half second.
    /// </summary>
    internal static class AutoReader
    {
        public static string LastLine { get; private set; }
        public static string LastSpeakerName { get; private set; }
        public static AC.Char LastOtherSpeaker { get; private set; }
        private static string _lastLineClean;
        public static float LastSkipTime = -100f;

        private static readonly Dictionary<int, int> _vars = new Dictionary<int, int>();
        private static readonly Dictionary<int, float> _notifiedAt = new Dictionary<int, float>();
        /// <summary>
        /// The archive entry of each notification waiting in a NotificationPanel's own queue, in the same order.
        /// NotificationPanel.ShowNotification only enqueues; its Update shows one per second (ShowNotificationNow).
        /// UpdateArchives.Run does not always show one (add + complete shows none), and a scene change drops the
        /// panel with its queue, so the names travel with the game's own queue instead of a separate list.
        /// </summary>
        private static readonly Dictionary<NotificationPanel, Queue<string>> _pending = new Dictionary<NotificationPanel, Queue<string>>();
        private static string _archiveRunning;

        /// <summary>Before and after the game's "Update Archives" action runs: the entry its notification is about.</summary>
        public static void OnUpdateArchives(UpdateArchives action)
        {
            _archiveRunning = action != null ? TextUtil.Clean(action.questName) : null;
        }

        public static void OnUpdateArchivesDone() { _archiveRunning = null; }

        /// <summary>Prefix of NotificationPanel.ShowNotification: one name (or none) for each notification queued.</summary>
        public static void OnNotificationQueued(NotificationPanel panel, NotificationPanel.NotificationType type)
        {
            if (panel == null) return;
            var dead = new List<NotificationPanel>();
            foreach (var p in _pending.Keys) if (p == null) dead.Add(p);
            foreach (var p in dead) _pending.Remove(p);
            Queue<string> q;
            if (!_pending.TryGetValue(panel, out q)) { q = new Queue<string>(); _pending[panel] = q; }
            q.Enqueue(type.ToString().StartsWith("Quest") ? _archiveRunning : null);
        }

        /// <summary>The name for the notification being shown: the game's queue has just given up one item.</summary>
        private static string TakeQueuedName(NotificationPanel panel)
        {
            Queue<string> q;
            if (panel == null || !_pending.TryGetValue(panel, out q)) return null;
            int left = Traverse.Create(panel).Field("NotificationQueue").Property("Count").GetValue<int>();
            string name = null;
            bool took = false;
            while (q.Count > left) { name = q.Dequeue(); took = true; }
            return took ? name : null;
        }
        private static string _lastMapMessage;
        private static int _lastQueue = -1;
        private static float _nextPoll;
        private static float _quietUntil;

        public static void Init()
        {
            EventManager.OnStartSpeech_Alt += OnStartSpeech;
            EventManager.OnStartConversation += OnStartConversation;
            EventManager.OnAfterChangeScene += OnAfterChangeScene;
            EventManager.OnInventorySelect += OnInventorySelect;
            EventManager.OnInventoryDeselect += OnInventoryDeselect;
            EventManager.OnFinishLoading = (EventManager.Delegate_Generic)Delegate.Combine(EventManager.OnFinishLoading, new EventManager.Delegate_Generic(OnFinishLoading));
            Log.Info("Subscribed to Adventure Creator events (speech, conversations, scene changes, loading).");
        }

        // ---------- Inventory item in hand ----------

        /// <summary>When the mod used the item in hand on something; AC then puts it back (inventoryDisableLeft).</summary>
        public static float ItemUsedAt = -100f;

        /// <summary>
        /// Enter on an inventory item picks it up to use on something (MenuInventoryBox.HandleDefaultClick, context
        /// sensitive: RuntimeInventory.Use selects an item without a use action list); Enter on it again puts it back
        /// (Combine with itself calls SetNull). Both are said, as the only sign of them is the mouse cursor.
        /// </summary>
        private static void OnInventorySelect(InvItem item)
        {
            Safe.Run("AutoReader.OnInventorySelect", () =>
            {
                if (item == null) return;
                Speaker.Say(string.Format(Str.ItemInHand, TextUtil.Clean(item.GetLabel(GameData.Language))));
            });
        }

        private static void OnInventoryDeselect(InvItem item)
        {
            Safe.Run("AutoReader.OnInventoryDeselect", () =>
            {
                if (item == null || Time.realtimeSinceStartup - ItemUsedAt < 3f) return;
                Speaker.Say(string.Format(Str.ItemPutBack, TextUtil.Clean(item.GetLabel(GameData.Language))));
            });
        }

        // ---------- Speech ----------

        private static void OnStartSpeech(AC.Speech speech)
        {
            Safe.Run("AutoReader.OnStartSpeech", () =>
            {
                if (speech == null) return;
                string text = TextUtil.Clean(speech.FullText);
                if (!TextUtil.HasContent(text)) text = TextUtil.Clean(speech.displayText);
                if (!TextUtil.HasContent(text)) return;
                string name = GameData.SpeakerName(speech);
                AC.Char who = speech.speaker;
                if (who != null && KickStarter.player != null && who != (AC.Char)KickStarter.player) LastOtherSpeaker = who;
                else if (who != null && KickStarter.player == null) LastOtherSpeaker = who;
                LastSpeakerName = name;
                LastLine = TextUtil.HasContent(name) ? string.Format(Str.SpeakerSays, name, text) : text;
                _lastLineClean = text;
                DialogueLog.Add(LastLine);
                if (!ModConfig.AutoDialogue.Value) return;
                if (speech.isBackground && !ModConfig.AutoBackgroundDialogue.Value) return;
                if (Time.realtimeSinceStartup - LastSkipTime < 2f) Speaker.SayAuto(LastLine);
                else Speaker.Queue(LastLine);
            });
        }

        public static bool IsCurrentSpeech(string label)
        {
            if (_lastLineClean == null || label == null) return false;
            string c = TextUtil.Clean(label);
            return c.Length > 0 && (_lastLineClean.StartsWith(c) || c == _lastLineClean);
        }

        private static void OnStartConversation(Conversation conversation)
        {
            Safe.Run("AutoReader.OnStartConversation", () =>
            {
                if (conversation == null || !ModConfig.AutoChoices.Value) return;
                int n = conversation.GetCount();
                string msg = string.Format(Str.ChoiceCount, n);
                if (conversation.isTimed) msg += ". " + TimedChoices.Describe(conversation, false);
                Speaker.Queue(msg);
            });
        }

        /// <summary>Text for Ctrl+R during dialogue: the last line and, while choices are shown, how many there are.</summary>
        public static string DialogueSummary()
        {
            return LastLine;
        }

        // ---------- Scene and loading ----------

        private static void OnAfterChangeScene(LoadingGame loadingGame)
        {
            Safe.Run("AutoReader.OnAfterChangeScene", () => { ResetBaseline(); IconWords.Invalidate(); });
        }

        private static void OnFinishLoading()
        {
            Safe.Run("AutoReader.OnFinishLoading", ResetBaseline);
        }

        private static void ResetBaseline()
        {
            _vars.Clear();
            _lastMapMessage = null;
            _lastQueue = -1;
            _quietUntil = Time.realtimeSinceStartup + 2f;
        }

        // ---------- Notifications (Harmony postfix, see Patches) ----------

        public static void OnNotification(NotificationPanel panel, NotificationPanel.NotificationType type, bool isPositive)
        {
            string text = null;
            var field = Traverse.Create(panel).Field("notificationText").GetValue<Text>();
            if (field != null) text = field.text;
            int resourceVar = -1;
            string word = null;
            switch (type)
            {
                case NotificationPanel.NotificationType.Gold: word = Str.Gold; resourceVar = GameData.VarGold; break;
                case NotificationPanel.NotificationType.Supplies: word = Str.Supplies; resourceVar = GameData.VarSupplies; break;
                case NotificationPanel.NotificationType.Army: word = Str.Army; resourceVar = GameData.VarArmy; break;
                case NotificationPanel.NotificationType.Content: word = Str.Happiness; resourceVar = GameData.VarHappiness; break;
            }
            if (resourceVar >= 0) _notifiedAt[resourceVar] = Time.realtimeSinceStartup;
            string entry = TakeQueuedName(panel);
            if (!ModConfig.AutoNotifications.Value) return;
            string msg = word != null ? TextUtil.Join(" ", word, text) : text;
            if (!TextUtil.HasContent(msg)) msg = TextUtil.Humanize(type.ToString());
            if (type.ToString().StartsWith("Quest"))
            {
                // "New Entry", "Entry Updated"...: name the archive entry (UpdateArchives.questName) and where to read it.
                msg = TextUtil.Join(". ", TextUtil.Join(": ", msg, entry), Str.ArchivesWhere);
            }
            Speaker.Queue(msg);
        }

        public static bool IsNotificationText(Transform t)
        {
            foreach (var p in Notifications())
                if (p != null && p.notificationParentPanel != null && UiUtil.IsDescendantOf(t, p.notificationParentPanel.transform)) return true;
            return false;
        }

        private static NotificationPanel[] _panels = new NotificationPanel[0];
        private static float _panelsAt = -100f;
        private static NotificationPanel[] Notifications()
        {
            if (Time.realtimeSinceStartup - _panelsAt > 3f)
            {
                _panelsAt = Time.realtimeSinceStartup;
                _panels = UnityEngine.Object.FindObjectsOfType<NotificationPanel>();
            }
            return _panels;
        }

        // ---------- Subtitles ----------

        private static readonly List<Transform> _subtitleRoots = new List<Transform>();
        private static int _subtitleFrame = -1;

        public static bool IsSubtitleText(Transform t)
        {
            if (_subtitleFrame != Time.frameCount)
            {
                _subtitleFrame = Time.frameCount;
                _subtitleRoots.Clear();
                Safe.Run("SubtitleRoots", () =>
                {
                    if (KickStarter.playerMenus == null) return;
                    foreach (var m in PlayerMenus.GetMenus(true))
                    {
                        if (m == null || m.appearType != AppearType.WhenSpeechPlays) continue;
                        if (m.RuntimeCanvas != null) _subtitleRoots.Add(m.RuntimeCanvas.transform);
                        else if (m.rectTransform != null) _subtitleRoots.Add(m.rectTransform);
                    }
                });
            }
            foreach (var r in _subtitleRoots) if (r != null && UiUtil.IsDescendantOf(t, r)) return true;
            return false;
        }

        // ---------- Letters (Harmony postfix on Letter_GUI.UpdateLetter) ----------

        public static void OnLetter(Letter_GUI gui)
        {
            if (gui == null || gui.letterText == null || !ModConfig.AutoLetters.Value) return;
            // The letter's window opens with it: its announcement reads the letter, instead of cutting it off.
            Nav.Navigator.NoteForArea(gui.letterText.text, gui.letterText.transform);
        }

        // ---------- Variables, polled ----------

        public static void Update()
        {
            float now = Time.realtimeSinceStartup;
            if (now < _nextPoll) return;
            _nextPoll = now + 0.5f;
            if (!GameData.AcReady) return;
            bool quiet = now < _quietUntil;

            PollWeek(quiet);
            PollResource(GameData.VarGold, quiet, now);
            PollResource(GameData.VarSupplies, quiet, now);
            PollResource(GameData.VarArmy, quiet, now);
            PollResource(GameData.VarHappiness, quiet, now);
            PollQueue(quiet);
            PollMapMessage(quiet);
        }

        private static void PollWeek(bool quiet)
        {
            int v;
            if (!GameData.TryGetInt(GameData.VarWeek, out v)) return;
            int old;
            bool had = _vars.TryGetValue(GameData.VarWeek, out old);
            _vars[GameData.VarWeek] = v;
            if (!had || old == v || quiet || !ModConfig.AutoWeekChange.Value) return;
            // The game's own week title (Captions Screen, "Week: 2") may have said the week already.
            bool said = _weekSaid == v && Time.realtimeSinceStartup - _weekSaidAt < 60f;
            Speaker.Queue(said ? GameData.TimeLeftLine() : TextUtil.Join(". ", string.Format(Str.Week, v), GameData.TimeLeftLine()));
            _weekSaid = v; _weekSaidAt = Time.realtimeSinceStartup;
        }

        private static int _weekSaid = -1;
        private static float _weekSaidAt = -100f;

        /// <summary>
        /// For the game's week title (Captions Screen) when it appears: true if it only repeats the week that was just
        /// said (the mod says the week when it changes, which can be just before the title is shown).
        /// </summary>
        public static bool WeekTitleRepeats(string text)
        {
            int v;
            if (string.IsNullOrEmpty(text) || text.Length > 40 || !GameData.TryGetInt(GameData.VarWeek, out v)) return false;
            if (!System.Text.RegularExpressions.Regex.IsMatch(text, "(^|\\D)" + v + "(\\D|$)")) return false;
            float now = Time.realtimeSinceStartup;
            bool repeats = _weekSaid == v && now - _weekSaidAt < 60f;
            _weekSaid = v; _weekSaidAt = now;
            return repeats;
        }

        private static void PollResource(int id, bool quiet, float now)
        {
            int v;
            if (!GameData.TryGetInt(id, out v)) return;
            int old;
            bool had = _vars.TryGetValue(id, out old);
            _vars[id] = v;
            if (!had || old == v || quiet || !ModConfig.AutoResourceChanges.Value) return;
            float at;
            if (_notifiedAt.TryGetValue(id, out at) && now - at < 3f) return; // the game's own notification already said it
            Speaker.Queue(GameData.ResourceWord(id) + " " + TextUtil.Signed(v - old) + ", " + v);
        }

        private static void PollQueue(bool quiet)
        {
            var qm = QueueManager.instance;
            if (qm == null) return;
            int n = qm.queueCount;
            int old = _lastQueue;
            _lastQueue = n;
            if (old < 0 || old == n || quiet || !ModConfig.AutoPetitioners.Value) return;
            Speaker.Queue(GameData.PetitionersLine());
        }

        private static void PollMapMessage(bool quiet)
        {
            string s = GameData.GetString(GameData.VarMapMessage);
            string old = _lastMapMessage;
            _lastMapMessage = s;
            if (old == null || s == old || quiet || !ModConfig.AutoMessages.Value) return;
            if (TextUtil.HasContent(s)) Speaker.Queue(s);
        }
    }

    /// <summary>Harmony postfixes. Each one is wrapped so a failure is logged once and never reaches the game.</summary>
    [HarmonyPatch(typeof(NotificationPanel), nameof(NotificationPanel.ShowNotificationNow))]
    internal static class Patch_ShowNotificationNow
    {
        private static void Postfix(NotificationPanel __instance, NotificationPanel.NotificationType notificationType, bool isPositive)
        {
            try { AutoReader.OnNotification(__instance, notificationType, isPositive); }
            catch (Exception ex) { Log.Exception("Patch_ShowNotificationNow", ex); }
        }
    }

    [HarmonyPatch(typeof(UpdateArchives), nameof(UpdateArchives.Run))]
    internal static class Patch_UpdateArchivesRun
    {
        private static void Prefix(UpdateArchives __instance)
        {
            try { AutoReader.OnUpdateArchives(__instance); }
            catch (Exception ex) { Log.Exception("Patch_UpdateArchivesRun", ex); }
        }

        private static void Postfix()
        {
            try { AutoReader.OnUpdateArchivesDone(); }
            catch (Exception ex) { Log.Exception("Patch_UpdateArchivesRun.Postfix", ex); }
        }
    }

    [HarmonyPatch(typeof(NotificationPanel), nameof(NotificationPanel.ShowNotification))]
    internal static class Patch_ShowNotification
    {
        private static void Prefix(NotificationPanel __instance, NotificationPanel.NotificationType notificationType)
        {
            try { AutoReader.OnNotificationQueued(__instance, notificationType); }
            catch (Exception ex) { Log.Exception("Patch_ShowNotification", ex); }
        }
    }

    [HarmonyPatch(typeof(Letter_GUI), "UpdateLetter")]
    internal static class Patch_UpdateLetter
    {
        private static void Postfix(Letter_GUI __instance)
        {
            try { AutoReader.OnLetter(__instance); }
            catch (Exception ex) { Log.Exception("Patch_UpdateLetter", ex); }
        }
    }
}
