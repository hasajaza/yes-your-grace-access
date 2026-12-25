using System;
using System.Collections.Generic;
using AC;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.Game;
using YesYourGraceAccess.UI;

namespace YesYourGraceAccess.Nav
{
    /// <summary>An area of the screen: an AC menu, another canvas, or the room with its people and objects.</summary>
    internal abstract class Region
    {
        public float AppearedAt;
        public object LastFocus;
        public int LastIndex;
        public abstract object Key { get; }
        public abstract string Title { get; }
        public abstract bool Alive();
        public abstract List<NavItem> Build();
        /// <summary>Root of the region's UI, used to read texts that change after an action.</summary>
        public virtual Transform Root { get { return null; } }
        /// <summary>Menus that stop the game (pause menus, popups) take focus when they open.</summary>
        public virtual bool IsBlocking { get { return false; } }
        public virtual bool IsRoom { get { return false; } }
        /// <summary>A panel that stays on screen during play (the Resource Panel), not a window that opens.</summary>
        public virtual bool IsHud { get { return false; } }
        public virtual string Help { get { return null; } }
    }

    internal static class UiScanner
    {
        public static List<NavItem> Scan(Transform root, Dictionary<GameObject, AcElementRef> acMap)
        {
            var items = new List<NavItem>();
            if (root == null || !root.gameObject.activeInHierarchy) return items;
            var owners = new List<Transform>();

            foreach (var s in root.GetComponentsInChildren<Selectable>(false))
            {
                if (s == null || !UiUtil.IsVisible(s)) continue;
                if (s is Scrollbar) continue;
                if (s is Slider && TimerItem.IsTimerSlider((Slider)s))
                {
                    var timer = new TimerItem((Slider)s);
                    if (timer.IsRunning) items.Add(timer);
                    owners.Add(s.transform);
                    continue;
                }
                if (s.GetComponentInParent<InputField>() != null && !(s is InputField)) continue;
                if (IsInsideDropdownList(s.transform)) continue;
                // A panel background that is a disabled Button around real buttons (the map's ExplorePanel and
                // ExploreConfirmPanel, made Buttons so AC can show and hide them) is not something to press:
                // its texts and buttons are listed on their own.
                if (s is UnityEngine.UI.Button && !s.IsInteractable() && HoldsOtherSelectables(s)) continue;
                AcElementRef r = null;
                if (acMap != null) acMap.TryGetValue(s.gameObject, out r);
                if (r != null && Describers.IsNoise(r.Menu, r.Element)) { owners.Add(s.transform); continue; }
                items.Add(new SelectableItem(s, r));
                owners.Add(s.transform);
            }

            foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(false))
            {
                if (mb == null || mb is Selectable || !mb.isActiveAndEnabled) continue;
                bool clickable = mb is IPointerClickHandler;
                var trigger = mb as EventTrigger;
                if (trigger != null) clickable = HasClickTrigger(trigger);
                if (!clickable) continue;
                if (mb is ScrollRect) continue;
                if (IsOwned(mb.transform, owners)) continue;
                bool dup = false;
                foreach (var o in owners) if (o == mb.transform) { dup = true; break; }
                if (dup) continue;
                var graphic = mb.GetComponent<Graphic>();
                if (graphic != null && !UiUtil.IsVisible(graphic) && UiUtil.VisibleTexts(mb.transform).Count == 0) continue;
                items.Add(new ClickableItem(mb.gameObject));
                owners.Add(mb.transform);
            }

            foreach (var t in UiUtil.VisibleTexts(root))
            {
                if (IsOwned(t.transform, owners)) continue;
                if (Describers.IsConsumed(t)) continue;
                items.Add(new TextItem(t));
            }

            items.Sort((a, b) => UiUtil.CompareVisual(a.ScreenPos, b.ScreenPos));
            MergeRowCaptions(items);
            KeepScrollListsTogether(items, root);
            KeepChildrenAfterParent(items);
            return items;
        }

        /// <summary>
        /// A text just left of a slider, check box or list on the same row is its name (the options screen: the text
        /// "Resolution", then the list): one item "Resolution, 1920 x 1080, list" instead of two.
        /// </summary>
        private static void MergeRowCaptions(List<NavItem> items)
        {
            for (int i = items.Count - 1; i >= 1; i--)
            {
                var sel = items[i] as SelectableItem;
                var text = items[i - 1] as TextItem;
                if (sel == null || text == null || sel.Caption != null) continue;
                Vector2 a = text.ScreenPos, b = sel.ScreenPos;
                if (a.x >= b.x || b.x - a.x > Screen.width * 0.35f || UiUtil.CompareVisual(a, b) >= 0 || !UiUtil.SameRow(a, b)) continue;
                if (!Safe.Get("TakesCaption", () => sel.TakesCaption(), false)) continue;
                string caption = Safe.Get("Caption", () => text.Label(), null);
                if (!TextUtil.HasContent(caption)) continue;
                sel.Caption = caption;
                items.RemoveAt(i - 1);
                i--;
            }
        }

        /// <summary>
        /// Row by row, two lists side by side would be read mixed (the weekly summary's Treasury and Upgrades columns:
        /// a row of one, a row of the other). A scrolling list (ScrollRect) and what belongs to it (the object that
        /// holds it, with its heading) is read as one block, at the place of its first item; the rest keeps the
        /// visual order.
        /// </summary>
        private static void KeepScrollListsTogether(List<NavItem> items, Transform root)
        {
            var blocks = new List<Transform>();
            foreach (var it in items)
            {
                var go = it.Go;
                var sr = go != null ? go.GetComponentInParent<ScrollRect>() : null;
                if (sr == null || !UiUtil.IsDescendantOf(sr.transform, root)) continue;
                Transform b = sr.transform.parent != null && sr.transform.parent != root && UiUtil.IsDescendantOf(sr.transform.parent, root)
                    ? sr.transform.parent : sr.transform;
                if (!blocks.Contains(b)) blocks.Add(b);
            }
            if (blocks.Count == 0) return;

            var blockOf = new Dictionary<NavItem, Transform>();
            foreach (var it in items)
            {
                if (it.Go == null) continue;
                Transform outer = null;
                foreach (var b in blocks)
                    if (UiUtil.IsDescendantOf(it.Go.transform, b) && (outer == null || UiUtil.IsDescendantOf(outer, b))) outer = b;
                if (outer != null) blockOf[it] = outer;
            }

            var result = new List<NavItem>(items.Count);
            var done = new HashSet<Transform>();
            foreach (var it in items)
            {
                Transform b;
                if (!blockOf.TryGetValue(it, out b)) { result.Add(it); continue; }
                if (done.Contains(b)) continue;
                done.Add(b);
                foreach (var other in items)
                {
                    Transform ob;
                    if (blockOf.TryGetValue(other, out ob) && ob == b) result.Add(other);
                }
            }
            items.Clear();
            items.AddRange(result);
        }

        private static bool HoldsOtherSelectables(Selectable s)
        {
            foreach (var c in s.GetComponentsInChildren<Selectable>(false))
                if (c != s && UiUtil.IsVisible(c)) return true;
            return false;
        }

        /// <summary>
        /// A button inside another one (the Explore button inside a map location's toggle) comes right after it,
        /// wherever it is drawn, so it is found next to what it belongs to.
        /// </summary>
        private static void KeepChildrenAfterParent(List<NavItem> items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                var child = items[i] as SelectableItem;
                if (child == null || child.Sel == null) continue;
                Transform p = child.Sel.transform.parent;
                Selectable parent = p != null ? p.GetComponentInParent<Selectable>() : null;
                if (parent == null) continue;
                int pi = items.FindIndex(it => it is SelectableItem && ((SelectableItem)it).Sel == parent);
                if (pi < 0 || pi == i - 1) continue;
                items.RemoveAt(i);
                if (pi > i) pi--;
                items.Insert(pi + 1, child);
                if (pi + 1 > i) i--; // the item now at i has not been looked at yet
            }
        }

        private static bool HasClickTrigger(EventTrigger t)
        {
            if (t.triggers == null) return false;
            foreach (var e in t.triggers)
                if (e != null && (e.eventID == EventTriggerType.PointerClick || e.eventID == EventTriggerType.PointerDown || e.eventID == EventTriggerType.PointerUp)) return true;
            return false;
        }

        private static bool IsOwned(Transform t, List<Transform> owners)
        {
            for (Transform p = t; p != null; p = p.parent)
                for (int i = 0; i < owners.Count; i++)
                    if (owners[i] == p) return true;
            return false;
        }

        private static bool IsInsideDropdownList(Transform t)
        {
            for (Transform p = t.parent; p != null; p = p.parent)
                if (p.name == "Dropdown List" || p.name == "Template") return true;
            return false;
        }

        /// <summary>Maps the Unity UI objects of an AC menu to their AC elements (verified field names, see GAME_NOTES).</summary>
        public static Dictionary<GameObject, AcElementRef> MapAcElements(Menu menu)
        {
            var map = new Dictionary<GameObject, AcElementRef>();
            if (menu == null || menu.elements == null) return map;
            foreach (var e in menu.elements)
            {
                if (e == null) continue;
                try
                {
                    Add(map, menu, e, 0, e is MenuButton ? ((MenuButton)e).uiButton : null);
                    Add(map, menu, e, 0, e is MenuToggle ? ((MenuToggle)e).uiToggle : null);
                    Add(map, menu, e, 0, e is MenuSlider ? ((MenuSlider)e).uiSlider : null);
                    Add(map, menu, e, 0, e is MenuInput ? ((MenuInput)e).uiInput : null);
                    Add(map, menu, e, 0, e is MenuInteraction ? ((MenuInteraction)e).uiButton : null);
                    if (e is MenuCycle) { Add(map, menu, e, 0, ((MenuCycle)e).uiButton); Add(map, menu, e, 0, ((MenuCycle)e).uiDropdown); }
                    UISlot[] slots = null;
                    if (e is MenuDialogList) slots = ((MenuDialogList)e).uiSlots;
                    else if (e is MenuSavesList) slots = ((MenuSavesList)e).uiSlots;
                    else if (e is MenuInventoryBox) slots = ((MenuInventoryBox)e).uiSlots;
                    else if (e is MenuProfilesList) slots = ((MenuProfilesList)e).uiSlots;
                    else if (e is MenuCrafting) slots = ((MenuCrafting)e).uiSlots;
                    if (slots != null)
                        for (int i = 0; i < slots.Length; i++)
                            if (slots[i] != null) Add(map, menu, e, i, slots[i].uiButton);
                }
                catch (Exception ex) { Log.Exception("MapAcElements " + e.title, ex); }
            }
            return map;
        }

        private static void Add(Dictionary<GameObject, AcElementRef> map, Menu menu, MenuElement e, int slot, Component c)
        {
            if (c == null) return;
            map[c.gameObject] = new AcElementRef { Menu = menu, Element = e, Slot = slot };
        }
    }

    /// <summary>An Adventure Creator menu (Unity UI or AC-drawn).</summary>
    internal sealed class MenuRegion : Region
    {
        public readonly Menu Menu;
        public MenuRegion(Menu menu) { Menu = menu; }
        public override object Key { get { return Menu; } }
        public override string Title { get { return Str.AreaName(TextUtil.Humanize(Menu.title)); } }

        public override bool IsHud
        {
            get { return Safe.Get("Menu.IsHud", () => Menu != null && Menu.title == "Resource Panel", false); }
        }

        /// <summary>The dialogue choices or a subtitle: shown and hidden by the conversation itself.</summary>
        public bool IsConversation
        {
            get { return Safe.Get("Menu.IsConversation", () => Menu != null && (Menu.appearType == AppearType.DuringConversation || Menu.appearType == AppearType.WhenSpeechPlays), false); }
        }

        public override bool Alive()
        {
            try
            {
                if (Menu == null || !Menu.IsOn()) return false;
                if (Menu.menuSource == MenuSource.AdventureCreator) return true;
                // Menu.canvas is the prefab; AC shows an instantiated copy, Menu.RuntimeCanvas (AC/Menu.cs LocateLocalCanvas).
                Canvas c = Menu.RuntimeCanvas;
                return c != null && c.gameObject.activeInHierarchy && c.enabled;
            }
            catch { return false; }
        }

        public override Transform Root
        {
            get
            {
                if (Menu == null || Menu.menuSource == MenuSource.AdventureCreator) return null;
                // The whole runtime canvas: the menu's RectTransform is only its boundary and may not hold the
                // buttons (for example 'Conversation': RectTransormBoundary is a sibling of OptionsBackground).
                return Menu.RuntimeCanvas != null ? Menu.RuntimeCanvas.transform : null;
            }
        }

        public override bool IsBlocking
        {
            get { return Safe.Get("Menu.IsBlocking", () => Menu.IsBlocking() || Menu.pauseWhenEnabled || Menu.appearType == AppearType.DuringConversation, false); }
        }

        public override string Help
        {
            get { return Menu != null && Menu.appearType == AppearType.DuringConversation ? Str.HelpChoices : null; }
        }

        public override List<NavItem> Build()
        {
            if (Menu.menuSource == MenuSource.AdventureCreator) return BuildImgui();
            return UiScanner.Scan(Root, UiScanner.MapAcElements(Menu));
        }

        private List<NavItem> BuildImgui()
        {
            var items = new List<NavItem>();
            int order = 0;
            foreach (var e in Menu.elements)
            {
                if (e == null || !e.IsVisible) continue;
                int n = Math.Max(1, e.GetNumSlots());
                for (int i = 0; i < n; i++) items.Add(new AcImguiItem(Menu, e, i, order++));
            }
            return items;
        }

        /// <summary>Menus that only show speech or hotspot names are read by other means and are not areas.</summary>
        public static bool IsNavigable(Menu m)
        {
            if (m == null) return false;
            switch (m.appearType)
            {
                case AppearType.WhenSpeechPlays:
                case AppearType.OnHotspot:
                case AppearType.MouseOver:
                case AppearType.WhileLoading:
                    return false;
            }
            return true;
        }
    }

    /// <summary>Fallback for any canvas that is not an AC menu, so nothing on screen is silent.</summary>
    internal sealed class CanvasRegion : Region
    {
        public readonly Canvas Canvas;
        public CanvasRegion(Canvas c) { Canvas = c; }
        public override object Key { get { return Canvas; } }
        public override string Title { get { return Str.AreaName(TextUtil.Humanize(Canvas.name)); } }
        public override Transform Root { get { return Canvas != null ? Canvas.transform : null; } }
        public override bool Alive() { return Canvas != null && Canvas.isActiveAndEnabled && Canvas.gameObject.activeInHierarchy; }
        public override List<NavItem> Build() { return UiScanner.Scan(Canvas.transform, null); }
    }

    /// <summary>The people and objects of the current room (AC hotspots), left to right.</summary>
    internal sealed class RoomRegion : Region
    {
        public static readonly object RoomKey = new object();
        public override object Key { get { return RoomKey; } }
        public override string Title { get { return Str.RoomRegion; } }
        public override bool IsRoom { get { return true; } }
        public override string Help { get { return Str.HelpRoom; } }

        public override bool Alive() { return GameData.AcReady && KickStarter.stateHandler != null; }

        public static List<Hotspot> ActiveHotspots()
        {
            var list = new List<Hotspot>();
            foreach (var h in UnityEngine.Object.FindObjectsOfType<Hotspot>())
            {
                if (h == null || !h.enabled || !h.gameObject.activeInHierarchy) continue;
                if (!Safe.Get("Hotspot.IsOn", () => h.IsOn(), false)) continue;
                if (!h.provideUseInteraction && !h.provideLookInteraction) continue;
                if (h.limitToCamera != null && KickStarter.mainCamera != null && KickStarter.mainCamera.attachedCamera != h.limitToCamera) continue;
                // Only what a sighted player can reach: inside the camera view, or inside the part of the room
                // the camera scrolls to when the king walks (the Gardens are wider than the screen).
                if (!OnScreen(h)) continue;
                list.Add(h);
            }
            return list;
        }

        private static bool OnScreen(Hotspot h)
        {
            Camera cam = Camera.main;
            if (cam == null) return true;
            Bounds b;
            var c2 = h.GetComponent<Collider2D>();
            var c3 = h.GetComponent<Collider>();
            if (c2 != null) b = c2.bounds;
            else if (c3 != null) b = c3.bounds;
            else b = new Bounds(h.transform.position, Vector3.zero);
            Vector3 min = cam.WorldToViewportPoint(b.min);
            Vector3 max = cam.WorldToViewportPoint(b.max);
            if (max.z < 0 && min.z < 0) return false;
            float x0 = Mathf.Min(min.x, max.x), x1 = Mathf.Max(min.x, max.x);
            float y0 = Mathf.Min(min.y, max.y), y1 = Mathf.Max(min.y, max.y);
            float ex, ey;
            ScrollReach(cam, out ex, out ey);
            return x1 > -ex && x0 < 1f + ex && y1 > -ey && y0 < 1f + ey;
        }

        /// <summary>
        /// How far, in screen widths and heights, the current AC 2D camera can still move when it follows the king.
        /// GameCamera2D follows its target on an axis that is not locked, clamped to constrainHorizontal or
        /// constrainVertical (world units) when limitHorizontal or limitVertical is set. Not following: 0.
        /// </summary>
        private static void ScrollReach(Camera cam, out float ex, out float ey)
        {
            ex = 0f; ey = 0f;
            var gc = KickStarter.mainCamera != null ? KickStarter.mainCamera.attachedCamera as GameCamera2D : null;
            if (gc == null || !cam.orthographic) return;
            if (!gc.targetIsPlayer && gc.target == null) return;
            float h = cam.orthographicSize * 2f, w = h * cam.aspect;
            if (!gc.lockHorizontal)
                ex = !gc.limitHorizontal ? 1000f : w > 0f ? Mathf.Abs(gc.constrainHorizontal.y - gc.constrainHorizontal.x) / w : 0f;
            if (!gc.lockVertical)
                ey = !gc.limitVertical ? 1000f : h > 0f ? Mathf.Abs(gc.constrainVertical.y - gc.constrainVertical.x) / h : 0f;
        }

        public override List<NavItem> Build()
        {
            var items = new List<NavItem>();
            foreach (var h in ActiveHotspots()) items.Add(new HotspotItem(h));
            foreach (var t in Safe.Get("ExitItem.FindExits", () => ExitItem.FindExits(), new List<AC_Trigger>())) items.Add(new ExitItem(t));
            items.Sort((a, b) => a.ScreenPos.x.CompareTo(b.ScreenPos.x));
            return items;
        }
    }
}
