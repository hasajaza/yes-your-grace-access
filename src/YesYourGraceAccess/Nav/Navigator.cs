using System;
using System.Collections.Generic;
using AC;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.Game;
using YesYourGraceAccess.Speech;
using YesYourGraceAccess.UI;

namespace YesYourGraceAccess.Nav
{
    /// <summary>
    /// Knows which areas are on screen (AC menus, other canvases, the room), keeps them in the order they
    /// appeared, moves focus to windows when they open and back when they close, and handles the mod's keys.
    /// </summary>
    internal static class Navigator
    {
        private static readonly List<Region> _regions = new List<Region>();
        private static Region _current;
        private static List<NavItem> _items = new List<NavItem>();
        private static int _index;
        private static float _nextRefresh;
        private static float _lastUserAction = -100f;
        // Scene changes: the scene's name and when it changed (a new place builds a new Resource Panel).
        private static string _sceneName;
        private static float _sceneChangedAt = -100f;
        // The Resource Panel got the focus only because the room was not there yet (a scene loading).
        private static bool _hudUntilRoom;
        private static readonly HashSet<string> _reportedUnknown = new HashSet<string>();
        private static readonly Dictionary<object, float> _focusTimes = new Dictionary<object, float>();
        private static object _pendingStateItem;
        private static string _pendingStateLabel;
        private static float _pendingStateAt = -1f;
        private static bool _navigationTakenOver;

        public static Region Current { get { return _current; } }
        public static NavItem CurrentItem { get { return _index >= 0 && _index < _items.Count ? _items[_index] : null; } }
        public static IList<Region> Regions { get { return _regions; } }

        // ---------------- Region discovery ----------------

        private static List<Region> Discover()
        {
            var found = new List<Region>();
            var acCanvases = new HashSet<Canvas>();
            if (GameData.AcReady && KickStarter.playerMenus != null)
            {
                List<Menu> menus = Safe.Get("PlayerMenus.GetMenus", () => PlayerMenus.GetMenus(true), new List<Menu>());
                foreach (var m in menus)
                {
                    if (m == null) continue;
                    if (m.RuntimeCanvas != null) acCanvases.Add(m.RuntimeCanvas);
                    if (!MenuRegion.IsNavigable(m)) continue;
                    var r = new MenuRegion(m);
                    if (r.Alive()) found.Add(r);
                }
            }
            foreach (var c in UnityEngine.Object.FindObjectsOfType<Canvas>())
            {
                if (c == null || !c.isRootCanvas || !c.isActiveAndEnabled) continue;
                if (acCanvases.Contains(c)) continue;
                bool underAc = false;
                foreach (var ac in acCanvases) if (ac != null && UiUtil.IsDescendantOf(c.transform, ac.transform)) { underAc = true; break; }
                if (underAc) continue;
                found.Add(new CanvasRegion(c));
            }
            if (GameData.AcReady) found.Add(new RoomRegion());
            return found;
        }

        public static void Refresh(bool force)
        {
            float now = Time.realtimeSinceStartup;
            if (!force && now < _nextRefresh) return;
            _nextRefresh = now + 0.25f;

            // A note no window took in time is still read.
            if (_noteForNextArea != null && now >= _noteUntil) { Speaker.Queue(_noteForNextArea); _noteForNextArea = null; }

            string scene = GameData.SceneName;
            if (scene != _sceneName) { _sceneName = scene; _sceneChangedAt = now; }

            var discovered = Discover();
            var newcomers = new List<Region>();
            // Keep existing region objects (they remember focus), add new ones, drop dead ones.
            var next = new List<Region>();
            foreach (var d in discovered)
            {
                Region existing = _regions.Find(r => r.Key == d.Key);
                if (existing != null) next.Add(existing);
                else { d.AppearedAt = now; next.Add(d); newcomers.Add(d); }
            }
            bool currentGone = _current != null && !next.Contains(_current);
            var goneMenu = currentGone ? _current as MenuRegion : null;
            bool goneConversation = goneMenu != null && goneMenu.IsConversation;
            _regions.Clear();
            _regions.AddRange(next);
            // Room last; everything else in the order it appeared.
            _regions.Sort((a, b) => a.IsRoom != b.IsRoom ? (a.IsRoom ? 1 : -1) : a.AppearedAt.CompareTo(b.AppearedAt));

            // A newly opened window takes focus. Always-on panels (HUDs) do not, unless nothing else has focus.
            Region focusTarget = null;
            List<NavItem> targetItems = null;
            for (int i = newcomers.Count - 1; i >= 0; i--)
            {
                var r = newcomers[i];
                if (r.IsRoom) continue;
                var items = Safe.Get("Build " + r.Title, () => r.Build(), new List<NavItem>());
                if (r is CanvasRegion && items.Count > 0 && !_reportedUnknown.Contains(r.Title))
                {
                    _reportedUnknown.Add(r.Title);
                    Log.Info("Panel without a dedicated handler (read generically): '" + r.Title + "' path " + UiUtil.PathOf(r.Root));
                }
                if (items.Count == 0) continue;
                TextWatcher.ExcludeRoot(r.Root);
                // The Resource Panel is not a window that opens: a new place builds it anew and short scenes hide and
                // show it. It never takes the focus here; the room keeps it (while the king speaks, the room's arrows
                // go over the dialogue lines). With nothing else to focus, the fallback below takes it.
                if (r.IsHud) continue;
                // The game's week title (Captions Screen, "Grevno, Week 2", shown by the Throne Room's OnStart) only shows
                // text: it never takes the focus, even when the window before it closed (the weekly summary). It is read
                // without an area name, and not at all when the mod has just said the new week.
                var mr = r as MenuRegion;
                if (mr != null && mr.Menu != null && mr.Menu.title == "Captions Screen" && !items.Exists(it => it.IsInteractive))
                {
                    string title = AllText(items, 12);
                    if (ModConfig.AutoPopups.Value && !AutoReader.WeekTitleRepeats(title)) Speaker.Queue(title);
                    continue;
                }
                if (StealsFocus(r, items) || _current == null || currentGone)
                {
                    // Two windows opening together (for example the game's text prompt over the weekly summary):
                    // the one with a button that can be pressed now (the castle map's buttons stay unavailable
                    // while the game's hint over it waits), then the one drawn on top, is the one the game waits for.
                    bool usable = items.Exists(IsUsable);
                    bool targetUsable = targetItems != null && targetItems.Exists(IsUsable);
                    if (focusTarget == null || (usable && !targetUsable)
                        || (usable == targetUsable && SortOrder(r) > SortOrder(focusTarget))) { focusTarget = r; targetItems = items; }
                }
                else if (ModConfig.AutoPopups.Value && !items.Exists(it => it.IsInteractive))
                {
                    // Text-only panel that does not take focus (for example a hint): read it.
                    Speaker.Queue(TextUtil.Join(". ", r.Title, AllText(items, 12)));
                }
            }

            if (focusTarget != null)
            {
                SetCurrent(focusTarget, targetItems, true, null);
                return;
            }
            if (currentGone || _current == null)
            {
                Region back = MostRecentlyFocused();
                // After a change of place the Resource Panel is not where the player was: the room is.
                bool hudFromOtherScene = back != null && back.IsHud && FocusedBefore(back, _sceneChangedAt);
                List<NavItem> roomItems = hudFromOtherScene ? RoomItems() : null;
                if (roomItems != null) back = _regions.Find(x => x.IsRoom);
                if (back != null)
                {
                    var items = roomItems ?? Safe.Get("Build " + back.Title, () => back.Build(), new List<NavItem>());
                    SetCurrent(back, items, false, back.LastFocus);
                    _hudUntilRoom = hudFromOtherScene && back.IsHud;
                    // Back in the room because the dialogue choices closed, or while a scene plays (the conversation goes
                    // on): the room's name and count are not news, so nothing is said. Arrows still read the room.
                    bool quietRoom = back.IsRoom && (goneConversation || Situation.State != GameState.Normal);
                    if (currentGone && items.Count > 0 && !quietRoom && !_hudUntilRoom) AnnounceRegion(true);
                }
                else _current = null;
                return;
            }
            // The Resource Panel only held the focus while the new place loaded: the room is there now.
            if (_hudUntilRoom && _current != null && _current.IsHud)
            {
                var roomItems = RoomItems();
                if (roomItems != null)
                {
                    var room = _regions.Find(x => x.IsRoom);
                    SetCurrent(room, roomItems, false, room.LastFocus);
                    if (Situation.State == GameState.Normal) AnnounceRegion(false);
                    return;
                }
            }
            // Same region: rebuild the list, keep focus on the same object.
            RebuildCurrent();
            FocusWaitingWindow(now);
        }

        /// <summary>A button that can be pressed now (AC makes menu buttons unavailable while a scene runs).</summary>
        private static bool IsUsable(NavItem it)
        {
            if (it == null || !it.IsInteractive) return false;
            var s = it as SelectableItem;
            return s == null || (s.Sel != null && s.Sel.IsInteractable());
        }

        /// <summary>
        /// The current window has buttons but none can be pressed (or the current area is the room while a scene runs),
        /// while a window that appeared in the last seconds has one (the game's hint "This is a map of your castle..."
        /// opened with the castle map, after it): the game waits for that one, so the focus goes there.
        /// </summary>
        private static Region _lastWaitingWindow;

        private static void FocusWaitingWindow(float now)
        {
            if (_current == null) return;
            if (_current.IsRoom)
            {
                // The room cannot be used while a scene runs; a window that came with it may wait for Enter
                // (the map's "General Sent!" prompt after Confirm).
                bool scene = Safe.Get("FocusWaitingWindow.state", () => KickStarter.stateHandler != null && KickStarter.stateHandler.gameState == GameState.Cutscene, false);
                if (!scene) return;
            }
            else if (_items.Count == 0 || !_items.Exists(i => i.IsInteractive) || _items.Exists(IsUsable)) return;
            for (int i = _regions.Count - 1; i >= 0; i--)
            {
                var r = _regions[i];
                if (r == _current || r.IsRoom || now - r.AppearedAt > 10f) continue;
                var items = Safe.Get("Build " + r.Title, () => r.Build(), new List<NavItem>());
                if (r == _lastWaitingWindow || !items.Exists(IsUsable) || !StealsFocus(r, items)) continue;
                _lastWaitingWindow = r; // once per window: Tab can still go back to the other one
                Log.Info("Trail: focus moves to the window that waits: " + r.Title);
                SetCurrent(r, items, true, null);
                return;
            }
        }

        private static int SortOrder(Region r)
        {
            return Safe.Get("SortOrder", () =>
            {
                Transform root = r.Root;
                Canvas c = root != null ? root.GetComponentInParent<Canvas>() : null;
                if (c != null && c.rootCanvas != null) c = c.rootCanvas;
                return c != null ? c.sortingOrder : 0;
            }, 0);
        }

        private static bool StealsFocus(Region r, List<NavItem> items)
        {
            if (!items.Exists(i => i.IsInteractive)) return false;
            if (r is CanvasRegion) return true;
            var mr = r as MenuRegion;
            if (mr == null) return false;
            if (mr.IsBlocking) return true;
            switch (mr.Menu.appearType)
            {
                case AppearType.Manual:
                case AppearType.OnInputKey:
                case AppearType.OnInteraction:
                case AppearType.DuringConversation:
                case AppearType.OnViewDocument:
                case AppearType.OnContainer:
                    return true;
                default:
                    return _current == null || _current.IsRoom;
            }
        }

        /// <summary>The room's items when the room is there and has something to read, else null.</summary>
        private static List<NavItem> RoomItems()
        {
            var room = _regions.Find(x => x.IsRoom);
            if (room == null) return null;
            var items = Safe.Get("Build " + room.Title, () => room.Build(), new List<NavItem>());
            return items.Count > 0 ? items : null;
        }

        /// <summary>True when the region last had the focus before the given time, or never.</summary>
        private static bool FocusedBefore(Region r, float time)
        {
            float t;
            return !_focusTimes.TryGetValue(r.Key, out t) || t < time;
        }

        private static Region MostRecentlyFocused()
        {
            Region best = null;
            float bestTime = float.MinValue;
            foreach (var r in _regions)
            {
                float t;
                if (_focusTimes.TryGetValue(r.Key, out t) && t > bestTime) { bestTime = t; best = r; }
            }
            if (best != null) return best;
            foreach (var r in _regions) if (!r.IsRoom) return r;
            return _regions.Count > 0 ? _regions[_regions.Count - 1] : null;
        }

        private static void SetCurrent(Region r, List<NavItem> items, bool announce, object focusIdentity)
        {
            if (_current != null && _current != r && CurrentItem != null) { _current.LastFocus = CurrentItem.Identity; _current.LastIndex = _index; }
            _hudUntilRoom = false;
            _current = r;
            _items = items ?? new List<NavItem>();
            _focusTimes[r.Key] = Time.realtimeSinceStartup;
            _index = FindIndex(focusIdentity ?? r.LastFocus, r.LastIndex);
            if (_index < 0 || _index >= _items.Count) _index = FirstInteractive();
            if (announce) AnnounceRegion(Time.realtimeSinceStartup - _lastUserAction < 1.5f);
            var item = CurrentItem;
            if (item != null) Safe.Run("OnFocus", item.OnFocus);
        }

        private static int FirstInteractive()
        {
            for (int i = 0; i < _items.Count; i++) if (_items[i].IsInteractive) return i;
            return _items.Count > 0 ? 0 : -1;
        }

        private static int FindIndex(object identity, int fallback)
        {
            if (identity != null)
                for (int i = 0; i < _items.Count; i++)
                    if (Equals(_items[i].Identity, identity)) return i;
            if (_items.Count == 0) return -1;
            return Mathf.Clamp(fallback, 0, _items.Count - 1);
        }

        // The item last pressed with Enter, and until when buttons it makes appear take the focus.
        private static Region _pressedRegion;
        private static GameObject _pressedGo;
        private static float _pressedUntil = -1f;

        private static void RebuildCurrent()
        {
            if (_current == null) return;
            object id = CurrentItem != null ? CurrentItem.Identity : null;
            int oldIndex = _index;
            var before = new HashSet<object>();
            foreach (var it in _items) if (it != null && it.Identity != null) before.Add(it.Identity);
            _items = Safe.Get("Build " + _current.Title, () => _current.Build(), new List<NavItem>());
            _index = FindIndex(id, oldIndex);
            Safe.Run("FocusNewButtons", () => FocusNewButtons(before));
        }

        /// <summary>
        /// A press that opens a panel inside the same area (the map's agent choice, then its Confirm and Cancel) moves
        /// the focus to the first button that appeared, as a sighted player looks at the new panel. Buttons inside
        /// the pressed item itself (the Explore button inside a map location) stay where they are: its label says so.
        /// </summary>
        private static void FocusNewButtons(HashSet<object> before)
        {
            if (_pressedUntil < 0 || Time.realtimeSinceStartup > _pressedUntil || _current != _pressedRegion) return;
            for (int i = 0; i < _items.Count; i++)
            {
                var it = _items[i];
                if (!it.IsInteractive || it.Identity == null || before.Contains(it.Identity)) continue;
                if (_pressedGo != null && it.Go != null && UiUtil.IsDescendantOf(it.Go.transform, _pressedGo.transform)) continue;
                _pressedUntil = -1f;
                _pendingStateAt = -1f;
                // Not Focus(): its new screen snapshot would hide the panel's texts from the watch armed by the press.
                _index = i;
                _current.LastFocus = it.Identity; _current.LastIndex = i;
                Safe.Run("OnFocus", it.OnFocus);
                Speaker.Say(Positioned(it, i));
                return;
            }
        }

        // A note to read with the next area that opens (so the area's announcement does not cut it off).
        private static string _noteForNextArea;
        private static float _noteUntil;

        /// <summary>
        /// Text the game shows in a window that is opening (a letter): read after the window's name, so the
        /// window's announcement does not cut it off. If that window is already announced, it is read at once.
        /// </summary>
        public static void NoteForArea(string text, Transform owner)
        {
            if (!TextUtil.HasContent(text)) return;
            Transform root = _current != null ? _current.Root : null;
            if (root != null && owner != null && UiUtil.IsDescendantOf(owner, root)) { Speaker.Queue(text); return; }
            _noteForNextArea = _noteForNextArea != null && Time.realtimeSinceStartup < _noteUntil ? TextUtil.Join(". ", _noteForNextArea, text) : text;
            _noteUntil = Time.realtimeSinceStartup + 2f;
        }

        private static void AnnounceRegion(bool interrupt)
        {
            if (_current == null) return;
            var parts = new List<string>();
            parts.Add(_items.Count == 1 ? string.Format(Str.RegionAnnounceOne, _current.Title) : string.Format(Str.RegionAnnounce, _current.Title, _items.Count));
            if (_noteForNextArea != null && Time.realtimeSinceStartup < _noteUntil) parts.Add(_noteForNextArea);
            _noteForNextArea = null;
            if (ModConfig.AutoPopups.Value && _current.IsBlocking && _items.Count <= 12)
            {
                // Short popup: read its texts, then the focused item.
                var texts = new List<string>();
                foreach (var it in _items) if (!it.IsInteractive) texts.Add(it.Label());
                parts.Add(TextUtil.Join(". ", texts));
            }
            var item = CurrentItem;
            if (item != null) parts.Add(item.Label());
            string msg = TextUtil.Join(". ", parts);
            if (interrupt) Speaker.SayAuto(msg); else Speaker.Queue(msg);
        }

        private static string AllText(List<NavItem> items, int max)
        {
            var parts = new List<string>();
            for (int i = 0; i < items.Count && i < max; i++) parts.Add(items[i].Label());
            return TextUtil.Join(". ", parts);
        }

        // ---------------- Keys ----------------

        public static void HandleKeys()
        {
            if (HandleDialogueKeys()) return;
            if (ModConfig.Pressed("Next")) { UserAction(); Move(1); }
            else if (ModConfig.Pressed("Previous")) { UserAction(); Move(-1); }
            else if (ModConfig.Pressed("First")) { UserAction(); MoveTo(0, Str.FirstItem); }
            else if (ModConfig.Pressed("Last")) { UserAction(); MoveTo(_items.Count - 1, Str.LastItem); }
            else if (ModConfig.Pressed("Activate")) { UserAction(); Activate(); }
            else if (ModConfig.Pressed("Examine")) { UserAction(); Examine(); }
            else if (ModConfig.Pressed("Increase")) { UserAction(); Horizontal(1); }
            else if (ModConfig.Pressed("Decrease")) { UserAction(); Horizontal(-1); }
            else if (ModConfig.Pressed("NextRegion")) { UserAction(); CycleRegion(1); }
            else if (ModConfig.Pressed("PreviousRegion")) { UserAction(); CycleRegion(-1); }
            else if (ModConfig.Pressed("Repeat")) { UserAction(); SayCurrent(true); }
            else if (ModConfig.Pressed("ReadAll")) { UserAction(); ReadAll(); }
            else if (ModConfig.Pressed("Details")) { UserAction(); Details(); }
            else if (ModConfig.Pressed("Info")) { UserAction(); Info(); }
            else if (ModConfig.Pressed("Status")) { Speaker.Say(GameData.StatusSummary()); }
            else if (ModConfig.Pressed("Tasks")) { UserAction(); Tasks(); }
            else if (ModConfig.Pressed("Inventory")) { UserAction(); GoToInventory(); }
            else if (ModConfig.Pressed("Archives")) { UserAction(); OpenArchives(); }
            else if (ModConfig.Pressed("Map")) { UserAction(); OpenPanel("Map", "Map", Str.PanelMap); }
            else if (ModConfig.Pressed("Allies")) { UserAction(); OpenPanel("Allies", "Lord Panel", Str.PanelAllies); }
            else if (ModConfig.Pressed("Agents")) { UserAction(); OpenPanel("Agents", "Agent Panel", Str.PanelAgents); }
            else if (ModConfig.Pressed("Options")) { UserAction(); OpenPanel("Options", "Preferences", Str.PanelOptions); }
            else if (ModConfig.Pressed("NextWeek")) { UserAction(); NextWeek(); }
            else if (ModConfig.Pressed("CastleMap")) { UserAction(); WalkToExit(); }
            else if (ModConfig.Pressed("Petitioner")) { UserAction(); FocusInRoom(IsFirstPetitioner, Str.NoPetitionerHere); }
            else if (ModConfig.Pressed("Throne")) { UserAction(); FocusInRoom(IsThrone, Str.NoThroneHere); }
            else if (ModConfig.Pressed("Door")) { UserAction(); UseDoor(Str.NoDoorHere); }
            else if (ModConfig.Pressed("MapEntry")) { UserAction(); MapEntry(); }
            else if (ModConfig.Pressed("Gold")) { Speaker.Say(GameData.ResourceLine(GameData.VarGold) ?? Str.StatusUnavailable); }
            else if (ModConfig.Pressed("Agents2")) { Speaker.Say(GameData.AgentsLine() ?? Str.StatusUnavailable); }
            else if (ModConfig.Pressed("Supplies") || ModConfig.Pressed("Supplies2")) { Speaker.Say(GameData.ResourceLine(GameData.VarSupplies) ?? Str.StatusUnavailable); }
            else if (ModConfig.Pressed("Army")) { Speaker.Say(GameData.ResourceLine(GameData.VarArmy) ?? Str.StatusUnavailable); }
            else if (ModConfig.Pressed("Happiness")) { Speaker.Say(GameData.ResourceLine(GameData.VarHappiness) ?? Str.StatusUnavailable); }
            else if (ModConfig.Pressed("Week")) { Speaker.Say(GameData.WeekLine() ?? Str.StatusUnavailable); }
            else if (ModConfig.Pressed("Help")) { Help(); }
        }

        /// <summary>
        /// Going back over dialogue: Alt+arrows anywhere; plain arrows, Home, End and R while a scene plays and the
        /// room is the current area (the room cannot be used then, so its list would only get in the way).
        /// </summary>
        private static bool HandleDialogueKeys()
        {
            if (ModConfig.Pressed("LinePrevious")) { UserAction(); DialogueLog.MoveLine(-1); return true; }
            if (ModConfig.Pressed("LineNext")) { UserAction(); DialogueLog.MoveLine(1); return true; }
            if (ModConfig.Pressed("WordPrevious")) { UserAction(); DialogueLog.MoveWord(-1); return true; }
            if (ModConfig.Pressed("WordNext")) { UserAction(); DialogueLog.MoveWord(1); return true; }
            if (!ModConfig.ReviewDuringScenes.Value || Situation.State != GameState.Cutscene) return false;
            if (_current != null && !_current.IsRoom) return false;
            if (ModConfig.Pressed("Previous")) { UserAction(); DialogueLog.MoveLine(-1); return true; }
            if (ModConfig.Pressed("Next")) { UserAction(); DialogueLog.MoveLine(1); return true; }
            if (ModConfig.Pressed("Decrease")) { UserAction(); DialogueLog.MoveWord(-1); return true; }
            if (ModConfig.Pressed("Increase")) { UserAction(); DialogueLog.MoveWord(1); return true; }
            if (ModConfig.Pressed("First")) { UserAction(); DialogueLog.FirstOrLast(false); return true; }
            if (ModConfig.Pressed("Last")) { UserAction(); DialogueLog.FirstOrLast(true); return true; }
            if (ModConfig.Pressed("Repeat")) { UserAction(); DialogueLog.Repeat(); return true; }
            return false;
        }

        private static void UserAction()
        {
            _lastUserAction = Time.realtimeSinceStartup;
            Refresh(true);
        }

        private static string Positioned(NavItem item, int index)
        {
            string label = item.Label();
            if (ModConfig.SayPositions) label += ", " + string.Format(Str.ItemPosition, index + 1, _items.Count);
            return label;
        }

        private static void SayCurrent(bool interrupt)
        {
            var item = CurrentItem;
            if (item == null) { Speaker.Say(_current == null ? Str.NothingHere : TextUtil.Join(", ", _current.Title, Str.NoItems)); return; }
            Speaker.Say(Positioned(item, _index));
        }

        private static void Move(int delta)
        {
            if (_items.Count == 0) { SayCurrent(true); return; }
            int target = _index + delta;
            if (target < 0) { Speaker.Say(Str.FirstItem + ". " + Positioned(_items[0], 0)); _index = 0; return; }
            if (target >= _items.Count) { Speaker.Say(Str.LastItem + ". " + Positioned(_items[_items.Count - 1], _items.Count - 1)); _index = _items.Count - 1; return; }
            Focus(target);
        }

        private static void MoveTo(int target, string edge)
        {
            if (_items.Count == 0) { SayCurrent(true); return; }
            Focus(Mathf.Clamp(target, 0, _items.Count - 1));
        }

        private static void Focus(int index)
        {
            _index = index;
            var item = CurrentItem;
            if (item == null) return;
            if (_current != null) { _current.LastFocus = item.Identity; _current.LastIndex = index; }
            Safe.Run("OnFocus", item.OnFocus);
            Speaker.Say(Positioned(item, index));
            if (ModConfig.AutoTooltips.Value && ModConfig.HoverOnFocus.Value && item.Go != null && !(item is TextItem) && !(item is HotspotItem))
                TextWatcher.Arm(item.Go.transform, false);
        }

        private static void Activate()
        {
            // During a cutscene line, Enter skips the line through AC's own "SkipSpeech" input, as a click would.
            if (SpeechIsSkippable() && (_current == null || _current.IsRoom || !(_current.IsBlocking)))
            {
                AutoReader.LastSkipTime = Time.realtimeSinceStartup;
                Log.Info("Trail: Enter skips the line");
                Safe.Run("SkipSpeech", () => KickStarter.playerInput.SimulateInputButton("SkipSpeech"));
                return;
            }
            var item = CurrentItem;
            if (item == null) { SayCurrent(true); return; }
            string before = Safe.Get("Label", () => item.Label(), null);
            // The snapshot of the screen is taken before the press: some buttons change texts at once in their
            // click handler (an Archives entry writes its text into QuestDescription), which a later snapshot misses.
            bool watch = ModConfig.AutoMessages.Value && !(item is HotspotItem);
            // If the press starts a short scene (a fade), the window's new texts are read when it ends.
            Transform follow = _current != null && !_current.IsRoom && Situation.State == GameState.Normal ? _current.Root : null;
            if (watch) TextWatcher.Arm(item.Go != null ? item.Go.transform : null, false, follow);
            bool ok = Safe.Get("Activate", () => item.Activate(), false);
            if (ok && IsThrone(item)) _throneUsedAt = Time.realtimeSinceStartup;
            Log.Info("Trail: Enter on '" + before + "' in " + (_current != null ? _current.Title : "-") + (ok ? "" : " did nothing"));
            if (!ok)
            {
                if (watch) TextWatcher.Cancel();
                if (!item.IsInteractive) { Speaker.Say(Str.TextOnly); return; }
                // While a scene plays (someone walks, a pause) nothing can be used: say what the game is doing.
                if (Situation.State == GameState.Cutscene)
                {
                    string now = Safe.Get("Situation.SceneNow", Situation.SceneNow, null);
                    if (TextUtil.HasContent(now)) { Speaker.Say(now); return; }
                }
                var sel = item as SelectableItem;
                Speaker.Say(sel != null && sel.Sel != null && !sel.Sel.IsInteractable() ? Str.Unavailable : Str.NotNow);
                return;
            }
            if (item is HotspotItem) return;
            // Archives entry: QuestEntry_GUI.SelectEntry has just written the entry's text into "QuestDescription".
            // Read it every time, also when the same entry is pressed again (the text then does not change).
            string entry = Safe.Get("QuestDescription", () => Describers.ArchiveEntryText(item.Go), null);
            if (entry != null)
            {
                TextWatcher.Cancel();
                Speaker.Say(entry);
                return;
            }
            _pressedRegion = _current;
            _pressedGo = item.Go;
            _pressedUntil = Time.realtimeSinceStartup + 1.5f;
            // Verify the effect a moment later: if the item's own state changed (toggle, value), say it.
            _pendingStateItem = item.Identity;
            _pendingStateLabel = before;
            _pendingStateAt = Time.realtimeSinceStartup + 0.12f;
        }

        private static bool SpeechIsSkippable()
        {
            return Safe.Get("SpeechIsSkippable", () =>
                KickStarter.stateHandler != null && KickStarter.dialog != null && KickStarter.playerInput != null &&
                ((KickStarter.stateHandler.gameState == GameState.Cutscene && KickStarter.dialog.IsAnySpeechPlaying(true))
                 // A line held on screen during normal play (displayForever) also waits for a click.
                 || (KickStarter.stateHandler.gameState == GameState.Normal && Situation.HeldLine() != null)), false);
        }

        private static void Examine()
        {
            var item = CurrentItem;
            if (item == null) { SayCurrent(true); return; }
            if (!Safe.Get("Examine", () => item.Examine(), false)) Speaker.Say(Str.NotNow);
        }

        private static void Horizontal(int direction)
        {
            var item = CurrentItem;
            if (item == null) { SayCurrent(true); return; }
            if (item.CanAdjust)
            {
                if (Safe.Get("Adjust", () => item.Adjust(direction), false))
                {
                    _pendingStateItem = item.Identity;
                    _pendingStateLabel = null; // always announce the new value
                    _pendingStateAt = Time.realtimeSinceStartup + 0.05f;
                }
                else Speaker.Say(Str.Unavailable);
                return;
            }
            // Otherwise move to the neighbour on the same row (grids such as the map).
            int best = -1;
            float bestDx = float.MaxValue;
            float tol = Mathf.Max(6f, Screen.height * 0.03f);
            for (int i = 0; i < _items.Count; i++)
            {
                if (i == _index) continue;
                Vector2 d = _items[i].ScreenPos - item.ScreenPos;
                if (Mathf.Abs(d.y) > tol) continue;
                float dx = d.x * direction;
                if (dx > 0.5f && dx < bestDx) { bestDx = dx; best = i; }
            }
            if (best >= 0) Focus(best);
            else Speaker.Say(direction > 0 ? Str.LastItem : Str.FirstItem);
        }

        /// <summary>Called every frame: announces the verified result of an activation or value change.</summary>
        public static void UpdatePending()
        {
            UpdatePendingExit();
            if (_pendingStateAt < 0 || Time.realtimeSinceStartup < _pendingStateAt) return;
            _pendingStateAt = -1f;
            Safe.Run("PendingState", () =>
            {
                RebuildCurrent();
                var item = CurrentItem;
                if (item == null || !Equals(item.Identity, _pendingStateItem)) return;
                string now = item.Label();
                // Only a change of the item's own state counts. A button the game locks while the scene it started
                // plays (the crown in the inventory) only gains "unavailable", which is not a result of the press.
                if (_pendingStateLabel == null || WithoutUnavailable(now) != WithoutUnavailable(_pendingStateLabel)) Speaker.Say(now);
            });
        }

        private static string WithoutUnavailable(string label)
        {
            string suffix = ", " + Str.Unavailable;
            return label != null && label.EndsWith(suffix) ? label.Substring(0, label.Length - suffix.Length) : label;
        }

        private static void CycleRegion(int direction)
        {
            var usable = new List<Region>();
            foreach (var r in _regions)
            {
                var items = r == _current ? _items : Safe.Get("Build", () => r.Build(), new List<NavItem>());
                if (items.Count > 0) usable.Add(r);
            }
            if (usable.Count == 0) { Speaker.Say(Str.NothingHere); return; }
            int idx = _current == null ? -1 : usable.IndexOf(_current);
            if (usable.Count == 1 && idx == 0) { Speaker.Say(Str.NoOtherRegion + ". " + _current.Title); return; }
            int next = idx < 0 ? 0 : (idx + direction + usable.Count) % usable.Count;
            var target = usable[next];
            SetCurrent(target, Safe.Get("Build", () => target.Build(), new List<NavItem>()), false, target.LastFocus);
            AnnounceRegion(true);
            Log.Info("Trail: area = " + target.Title);
        }

        /// <summary>The "what to do" key: first what the game waits for on this screen, then the week's tasks.</summary>
        private static void Tasks()
        {
            string now = Safe.Get("Situation.Describe", Situation.Describe, null);
            string todo = Situation.State == GameState.Normal ? GameData.TodoSummary() : null;
            string text = TextUtil.Join(". ", now, todo);
            if (!TextUtil.HasContent(text)) text = Str.TodoNothing;
            Log.Info("Trail: Q = " + text);
            Speaker.Say(text);
        }

        /// <summary>Titles of the areas, other than the current one, that hold something to press; null if none.</summary>
        public static string OtherAreasWithButtons()
        {
            var names = new List<string>();
            foreach (var r in _regions)
            {
                if (r == _current) continue;
                var items = Safe.Get("Build", () => r.Build(), new List<NavItem>());
                foreach (var it in items)
                {
                    if (!it.IsInteractive) continue;
                    var sel = it as SelectableItem;
                    if (sel != null && (sel.Sel == null || !sel.Sel.IsInteractable())) continue;
                    names.Add(r.Title);
                    break;
                }
            }
            return names.Count == 0 ? null : TextUtil.Join(", ", names);
        }

        /// <summary>Moves to the first item of the king's inventory (the "Inventory Box" of the Resource Panel).</summary>
        private static void GoToInventory()
        {
            foreach (var r in _regions)
            {
                var mr = r as MenuRegion;
                if (mr == null || mr.Menu == null || mr.Menu.title != "Resource Panel") continue;
                var items = r == _current ? _items : Safe.Get("Build", () => r.Build(), new List<NavItem>());
                foreach (var it in items)
                {
                    var s = it as SelectableItem;
                    if (s == null || s.AcRef == null || !(s.AcRef.Element is MenuInventoryBox)) continue;
                    if (!TextUtil.HasContent(s.AcRef.Label())) continue;
                    SetCurrent(r, items, false, it.Identity);
                    Speaker.Say(TextUtil.Join(", ", r.Title, Positioned(CurrentItem, _index)));
                    return;
                }
                Speaker.Say(Str.InventoryEmpty);
                return;
            }
            Speaker.Say(Str.InventoryNotShown);
        }

        /// <summary>
        /// Opens the Archives ("Quest Log" menu) the way the Archives toggle of the Resource Panel does: by running the
        /// toggle's own actionListOnClick (ResourcePanel_Archives_OnClick), which closes the other panels and turns the
        /// Quest Log on. The game only unhides that toggle in ThroneRoomIntro; in a game where that scene was skipped
        /// the list is still run, as the menu only shows what the game recorded.
        /// </summary>
        private static void OpenArchives()
        {
            Safe.Run("OpenArchives", () =>
            {
                Menu log = PlayerMenus.GetMenuWithName("Quest Log");
                if (log != null && log.IsOn()) { Speaker.Say(Str.ArchivesAlreadyOpen); return; }
                Menu panel = PlayerMenus.GetMenuWithName("Resource Panel");
                var toggle = PlayerMenus.GetElementWithName("Resource Panel", "Archives") as MenuToggle;
                if (log == null || panel == null || !panel.IsOn() || toggle == null || toggle.actionListOnClick == null
                    || KickStarter.stateHandler == null || KickStarter.stateHandler.gameState != GameState.Normal)
                {
                    Speaker.Say(Str.ArchivesNotNow);
                    return;
                }
                bool shown = toggle.IsVisible;
                Log.Info("Trail: A opens the Archives" + (shown ? "" : " (button hidden)"));
                if (!shown) { _noteForNextArea = Str.ArchivesButtonMissing; _noteUntil = Time.realtimeSinceStartup + 3f; }
                AdvGame.RunActionListAsset(toggle.actionListOnClick);
            });
        }

        /// <summary>
        /// Opens a Resource Panel window (Map, Allies, Agents, Options) the way its toggle does: by running the toggle's
        /// own actionListOnClick (ResourcePanel_Map_OnClick and the others), which closes the other panels and turns the
        /// window's menu on. Only while the game shows that toggle: it unhides them when they are unlocked.
        /// </summary>
        private static void OpenPanel(string toggleName, string menuName, string what)
        {
            Safe.Run("OpenPanel", () =>
            {
                Menu menu = PlayerMenus.GetMenuWithName(menuName);
                if (menu != null && menu.IsOn()) { Speaker.Say(string.Format(Str.PanelAlreadyOpen, what)); return; }
                Menu panel = PlayerMenus.GetMenuWithName("Resource Panel");
                var toggle = PlayerMenus.GetElementWithName("Resource Panel", toggleName) as MenuToggle;
                if (menu == null || panel == null || !panel.IsOn() || toggle == null || toggle.actionListOnClick == null
                    || KickStarter.stateHandler == null || KickStarter.stateHandler.gameState != GameState.Normal)
                {
                    Speaker.Say(string.Format(Str.PanelNotNow, what));
                    return;
                }
                if (!toggle.IsVisible) { Speaker.Say(string.Format(Str.PanelNotYet, what)); return; }
                Log.Info("Trail: key opens " + menuName);
                AdvGame.RunActionListAsset(toggle.actionListOnClick);
            });
        }

        private static float _nextWeekAskedAt = -10f;

        /// <summary>
        /// Presses the Resource Panel's "Next Turn" button (TurnAdvanceBtn shows it when no petitioner waits; it runs
        /// NextTurnButton, which may refuse with a line of the king). Ending a week cannot be undone, so the key must be
        /// pressed twice within 3 seconds.
        /// </summary>
        private static void NextWeek()
        {
            Safe.Run("NextWeek", () =>
            {
                Menu panel = PlayerMenus.GetMenuWithName("Resource Panel");
                var next = PlayerMenus.GetElementWithName("Resource Panel", "Next Turn");
                var inactive = PlayerMenus.GetElementWithName("Resource Panel", "Next Turn Inactive");
                bool normal = KickStarter.stateHandler != null && KickStarter.stateHandler.gameState == GameState.Normal;
                if (panel == null || !panel.IsOn() || !normal) { Speaker.Say(Str.NextWeekNotNow); return; }
                if ((next == null || !next.IsVisible) && inactive != null && inactive.IsVisible) { Speaker.Say(Str.NextTurnInactive); return; }
                if (next == null || !next.IsVisible) { Speaker.Say(Str.NextWeekNotNow); return; }
                float now = Time.realtimeSinceStartup;
                if (now - _nextWeekAskedAt > 3f)
                {
                    _nextWeekAskedAt = now;
                    Speaker.Say(Str.NextWeekConfirm);
                    return;
                }
                _nextWeekAskedAt = -10f;
                NavItem button = FindInMenuRegion("Resource Panel", it => it is SelectableItem && ((SelectableItem)it).AcRef != null && ((SelectableItem)it).AcRef.Element == next);
                Log.Info("Trail: N presses Next Turn");
                if (button == null)
                {
                    // Not in the area list: run the button's own action list (NextTurnButton), as its click does.
                    var mb = next as MenuButton;
                    if (mb != null && mb.actionList != null) AdvGame.RunActionListAsset(mb.actionList);
                    else Speaker.Say(Str.NextWeekNotNow);
                    return;
                }
                if (!button.Activate()) Speaker.Say(Str.NextWeekNotNow);
            });
        }

        private static NavItem FindInMenuRegion(string menuTitle, System.Predicate<NavItem> match)
        {
            foreach (var r in _regions)
            {
                var mr = r as MenuRegion;
                if (mr == null || mr.Menu == null || mr.Menu.title != menuTitle) continue;
                var items = r == _current ? _items : Safe.Get("Build", () => r.Build(), new List<NavItem>());
                foreach (var it in items) if (match(it)) return it;
            }
            return null;
        }

        /// <summary>Walks the king to the nearest room exit, as Enter on an exit does; the exit opens the castle map.</summary>
        private static void WalkToExit()
        {
            Safe.Run("WalkToExit", () =>
            {
                Menu castle = PlayerMenus.GetMenuWithName("Castle Map");
                if (castle != null && castle.IsOn()) { Speaker.Say(Str.CastleMapAlreadyOpen); return; }
                // The king cannot walk while he sits ("Throne: Use" locks movement) or while he stands up: C stands
                // him up with the throne, as Enter on it does, and walks once he is up.
                var state = KickStarter.stateHandler != null ? KickStarter.stateHandler.gameState : GameState.Normal;
                bool sitting = GameData.IsTrue(GameData.VarIsSitting);
                if (state == GameState.Normal && sitting)
                {
                    NavItem throne = FindInRoom(IsThrone);
                    if (throne != null && Safe.Get("Throne.Activate", () => throne.Activate(), false))
                    {
                        _throneUsedAt = Time.realtimeSinceStartup;
                        _pendingExitUntil = Time.realtimeSinceStartup + 8f;
                        Log.Info("Trail: C stands up, then walks to an exit");
                        Speaker.Say(Str.StandingThenExit);
                        return;
                    }
                }
                if (state == GameState.Cutscene && Time.realtimeSinceStartup - _throneUsedAt < 4f)
                {
                    _pendingExitUntil = Time.realtimeSinceStartup + 8f;
                    Speaker.Say(Str.ExitAfterStanding);
                    return;
                }
                var exits = ExitItem.FindExits();
                // The Gardens have no exit trigger: their door (GardenDoors) opens the castle map.
                if (exits.Count == 0) { UseDoor(Str.NoExitHere); return; }
                Vector3 from = KickStarter.player != null ? KickStarter.player.transform.position : Vector3.zero;
                AC_Trigger best = null;
                float bestD = float.MaxValue;
                foreach (var t in exits)
                {
                    float d = (t.transform.position - from).sqrMagnitude;
                    if (d < bestD) { bestD = d; best = t; }
                }
                Log.Info("Trail: C walks to exit " + best.gameObject.name);
                new ExitItem(best).Activate();
            });
        }

        private static float _throneUsedAt = -100f;
        private static float _pendingExitUntil = -1f;

        /// <summary>C pressed while the king sits or stands up: walk to the exit once he can.</summary>
        private static void UpdatePendingExit()
        {
            if (_pendingExitUntil < 0) return;
            if (Time.realtimeSinceStartup > _pendingExitUntil) { _pendingExitUntil = -1f; return; }
            bool ready = Safe.Get("PendingExit.ready", () => KickStarter.stateHandler != null && KickStarter.stateHandler.gameState == GameState.Normal
                && !GameData.IsTrue(GameData.VarIsSitting) && (KickStarter.playerInput == null || !KickStarter.playerInput.AllDirectionsLocked()), false);
            if (!ready) return;
            _pendingExitUntil = -1f;
            WalkToExit();
        }

        private static NavItem FindInRoom(System.Predicate<NavItem> match)
        {
            foreach (var r in _regions)
            {
                if (!r.IsRoom) continue;
                var items = r == _current ? _items : Safe.Get("Build", () => r.Build(), new List<NavItem>());
                foreach (var it in items) if (Safe.Get("FindInRoom.match", () => match(it), false)) return it;
            }
            return null;
        }

        private static bool IsDoor(NavItem it)
        {
            var h = it as HotspotItem;
            return h != null && h.Hs != null && h.Hs.gameObject.name.IndexOf("Door", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// Uses the nearest door of the room list (hotspots DoorsHotspot, TopDoors, BottomDoors: the Castle Wall's
        /// doors between its bottom and top, the Gardens' door to the castle map), as Enter on it does.
        /// </summary>
        private static void UseDoor(string none)
        {
            if (KickStarter.stateHandler == null || KickStarter.stateHandler.gameState != GameState.Normal) { Speaker.Say(Str.CannotWalkNow); return; }
            foreach (var r in _regions)
            {
                if (!r.IsRoom) continue;
                var items = r == _current ? _items : Safe.Get("Build", () => r.Build(), new List<NavItem>());
                Vector3 from = KickStarter.player != null ? KickStarter.player.transform.position : Vector3.zero;
                NavItem best = null;
                float bestD = float.MaxValue;
                foreach (var it in items)
                {
                    if (!IsDoor(it)) continue;
                    float d = (it.Go.transform.position - from).sqrMagnitude;
                    if (d < bestD) { bestD = d; best = it; }
                }
                if (best == null) break;
                Log.Info("Trail: key uses door " + best.Go.name);
                SetCurrent(r, items, false, best.Identity);
                Activate();
                return;
            }
            Speaker.Say(none);
        }

        private static bool IsFirstPetitioner(NavItem it)
        {
            var h = it as HotspotItem;
            return h != null && h.Hs != null && GameData.PetitionerPlace(h.Hs, h.Hs.GetComponentInParent<AC.Char>()) == 1;
        }

        private static bool IsThrone(NavItem it)
        {
            var h = it as HotspotItem;
            return h != null && h.Hs != null && h.Hs.gameObject.name == "ThroneHotspot";
        }

        /// <summary>Moves the focus to a person or object of the room list (P: the first petitioner, K: the throne).</summary>
        private static void FocusInRoom(System.Predicate<NavItem> match, string none)
        {
            foreach (var r in _regions)
            {
                if (!r.IsRoom) continue;
                var items = r == _current ? _items : Safe.Get("Build", () => r.Build(), new List<NavItem>());
                foreach (var it in items)
                {
                    if (!Safe.Get("FocusInRoom.match", () => match(it), false)) continue;
                    SetCurrent(r, items, false, it.Identity);
                    Speaker.Say(Positioned(CurrentItem, _index));
                    return;
                }
            }
            Speaker.Say(none);
        }

        private static void ReadAll()
        {
            bool dialogue = Safe.Get("ReadAll.state", () => KickStarter.stateHandler != null &&
                (KickStarter.stateHandler.gameState == GameState.Cutscene || KickStarter.stateHandler.gameState == GameState.DialogOptions), false);
            if (dialogue && (_current == null || _current.IsRoom || !(_current is MenuRegion) || ((MenuRegion)_current).Menu.appearType != AppearType.DuringConversation))
            {
                Speaker.Say(AutoReader.LastLine ?? Str.NoDialogue);
                return;
            }
            if (_current == null || _items.Count == 0) { Speaker.Say(AutoReader.LastLine ?? Str.NothingHere); return; }
            var parts = new List<string> { _current.Title };
            if (dialogue && AutoReader.LastLine != null) parts.Add(AutoReader.LastLine);
            foreach (var it in _items) parts.Add(it.Label());
            Speaker.Say(TextUtil.Join(". ", parts));
        }

        private static void Details()
        {
            var item = CurrentItem;
            if (item == null) { SayCurrent(true); return; }
            string d = Safe.Get("Details", () => item.Details(), null);
            if (TextUtil.HasContent(d)) { Speaker.Say(d); return; }
            if (item.Go == null) { Speaker.Say(Str.NoTooltip); return; }
            // Hover again (exit, then enter) and read what the game shows.
            UiActions.Unhover();
            TextWatcher.Arm(item.Go.transform, true);
            UiActions.Hover(item.Go);
        }

        /// <summary>E: the Archives entry of the focused map place.</summary>
        private static void MapEntry()
        {
            var item = CurrentItem;
            string text = item != null ? Safe.Get("MapEntryText", () => Describers.MapEntryText(item.Go), null) : null;
            Speaker.Say(text ?? Str.MapEntryNotHere);
        }

        private static void Info()
        {
            var item = CurrentItem;
            var sel = item as SelectableItem;
            if (sel != null && sel.Sel != null && (sel.Sel.GetComponent<LordButtonIcons>() != null || sel.Sel.GetComponent<AgentButtonIcons>() != null))
            {
                Speaker.Say(item.Label());
                return;
            }
            Speaker.Say(Game.CharacterInfo.Describe());
        }

        private static void Help()
        {
            var parts = new List<string>();
            if (_current != null)
            {
                parts.Add(_current.Title);
                if (_current.Help != null) parts.Add(_current.Help);
            }
            bool inDialogue = Safe.Get("Help.state", () => KickStarter.stateHandler != null && KickStarter.stateHandler.gameState == GameState.Cutscene, false);
            if (inDialogue) parts.Add(Str.HelpDialogue);
            parts.Add(Str.HelpCommon);
            Speaker.Say(TextUtil.Join(". ", parts));
        }

        // ---------------- Unity navigation hand-over ----------------

        /// <summary>
        /// While the mod handles arrows and Enter, Unity's EventSystem must not also move or submit (that would
        /// act twice). Only the EventSystem's keyboard navigation events are turned off; the mouse still works.
        /// </summary>
        public static void UpdateEventSystem()
        {
            var es = EventSystem.current;
            if (es == null) return;
            bool want = !ModConfig.TakeOverUiNavigation.Value;
            if (ModConfig.TakeOverUiNavigation.Value && es.sendNavigationEvents)
            {
                es.sendNavigationEvents = false;
                if (!_navigationTakenOver) Log.Info("Unity UI keyboard navigation events handed over to the mod (EventSystem '" + es.name + "').");
                _navigationTakenOver = true;
            }
            else if (want && !es.sendNavigationEvents && _navigationTakenOver)
            {
                es.sendNavigationEvents = true;
                _navigationTakenOver = false;
            }
        }

        public static void RestoreEventSystem()
        {
            var es = EventSystem.current;
            if (es != null && _navigationTakenOver) es.sendNavigationEvents = true;
            _navigationTakenOver = false;
        }

        /// <summary>True while the player types in a text field; the mod then ignores its keys.</summary>
        public static bool IsTyping()
        {
            var es = EventSystem.current;
            if (es == null || es.currentSelectedGameObject == null) return false;
            var input = es.currentSelectedGameObject.GetComponent<InputField>();
            if (input != null && input.isFocused) return true;
            var tmp = es.currentSelectedGameObject.GetComponent<TMPro.TMP_InputField>();
            return tmp != null && tmp.isFocused;
        }
    }
}
