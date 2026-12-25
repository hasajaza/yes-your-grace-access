using System.Collections.Generic;
using AC;
using UnityEngine;
using UnityEngine.UI;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.Game;
using YesYourGraceAccess.UI;

namespace YesYourGraceAccess.Nav
{
    /// <summary>One thing in a list that can be read and maybe used.</summary>
    internal abstract class NavItem
    {
        public Vector2 ScreenPos;
        /// <summary>Stable identity used to keep focus when the list is rebuilt.</summary>
        public abstract object Identity { get; }
        public virtual GameObject Go { get { return null; } }
        public abstract string Label();
        public virtual bool IsInteractive { get { return false; } }
        /// <summary>Returns false if nothing happened (for example the item is unavailable).</summary>
        public virtual bool Activate() { return false; }
        public virtual bool Examine() { return false; }
        public virtual bool Adjust(int direction) { return false; }
        public virtual bool CanAdjust { get { return false; } }
        /// <summary>Extra details for the T key, or null to use the hover/text-change reader.</summary>
        public virtual string Details() { return null; }
        public virtual void OnFocus() { }
    }

    /// <summary>A Unity UI Selectable (Button, Toggle, Slider, Dropdown, InputField...).</summary>
    internal sealed class SelectableItem : NavItem
    {
        public readonly Selectable Sel;
        public readonly AcElementRef AcRef;
        /// <summary>The name shown beside the control on the same row (the options screen's "Resolution", "Music").</summary>
        public string Caption;

        public SelectableItem(Selectable s, AcElementRef acRef)
        {
            Sel = s;
            AcRef = acRef;
            ScreenPos = UiUtil.ScreenCenter(s);
        }

        public override object Identity { get { return Sel; } }
        public override GameObject Go { get { return Sel != null ? Sel.gameObject : null; } }
        public override bool IsInteractive { get { return true; } }
        public override bool CanAdjust { get { return Sel is Slider || Sel is Dropdown || Sel is TMPro.TMP_Dropdown || Sel is Scrollbar; } }

        public override string Label()
        {
            if (Sel == null) return Str.NothingHere;
            string texts = ChildTexts();
            string custom = (AcRef != null ? Describers.DescribeAc(AcRef.Menu, AcRef.Element) : null) ?? Describers.DescribeSelectable(Sel, texts);
            // A control named by the text beside it: the name, then its value (a dropdown's own text is its value).
            string label = custom ?? (Caption != null ? Caption : texts);
            if (!TextUtil.HasContent(label) && AcRef != null) label = AcRef.Label();
            if (!TextUtil.HasContent(label)) label = TextUtil.Humanize(Sel.gameObject.name);
            if (!TextUtil.HasContent(label)) label = IconWords.WordFor(Sel.image != null ? Sel.image.sprite : null);

            string role = null, state = null;
            var toggle = Sel as Toggle;
            var slider = Sel as Slider;
            var dropdown = Sel as Dropdown;
            var tmpDropdown = Sel as TMPro.TMP_Dropdown;
            var input = Sel as InputField;
            if (toggle != null)
            {
                role = Str.ToggleRole;
                // Toggles used as radio buttons (in a ToggleGroup) say "selected" instead of checked.
                if (toggle.group != null) state = toggle.isOn ? Str.Selected : null;
                else state = toggle.isOn ? Str.Checked : Str.NotChecked;
                if (custom != null) role = null; // the custom description already says what matters
                // Archives section headings (CloseQuestLogSection) show or hide the entries under them.
                if (toggle.GetComponent<CloseQuestLogSection>() != null) { role = Str.SectionRole; state = toggle.isOn ? Str.SectionOpen : Str.SectionClosed; }
            }
            else if (slider != null)
            {
                role = Str.SliderRole;
                float range = slider.maxValue - slider.minValue;
                state = slider.wholeNumbers || range > 20f ? Mathf.RoundToInt(slider.value).ToString()
                    : Mathf.RoundToInt(range <= 0 ? 0 : (slider.value - slider.minValue) / range * 100f) + "%";
            }
            else if (dropdown != null)
            {
                role = Str.ListRole;
                if (dropdown.options != null && dropdown.value >= 0 && dropdown.value < dropdown.options.Count) state = dropdown.options[dropdown.value].text;
            }
            else if (tmpDropdown != null)
            {
                role = Str.ListRole;
                if (tmpDropdown.options != null && tmpDropdown.value >= 0 && tmpDropdown.value < tmpDropdown.options.Count) state = tmpDropdown.options[tmpDropdown.value].text;
            }
            else if (input != null)
            {
                role = Str.EditRole;
                state = TextUtil.HasContent(input.text) ? input.text : Str.EditEmpty;
            }
            else if (AcRef != null && AcRef.Element is MenuInventoryBox)
            {
                role = Str.InventoryItemRole;
                // The item picked up to use on something (RuntimeInventory.SelectedItem).
                var inv = KickStarter.runtimeInventory;
                var held = inv != null ? inv.SelectedItem : null;
                if (held != null && ((MenuInventoryBox)AcRef.Element).GetItem(AcRef.Slot) == held) state = Str.InHand;
            }
            else role = Str.ButtonRole;

            var parts = new List<string> { label };
            if (state != null && (dropdown == null || !label.Contains(state))) parts.Add(state);
            if (ModConfig.SayRoles && role != null) parts.Add(role);
            if (!Sel.IsInteractable()) parts.Add(Str.Unavailable);
            return TextUtil.Join(", ", parts);
        }

        /// <summary>True for a control that a text beside it names: a slider, check box, list or edit box without its own name.</summary>
        public bool TakesCaption()
        {
            if (Sel == null) return false;
            // Controls the mod already names (map places, agents, inventory items) keep their own description.
            if (AcRef != null && (AcRef.Element is MenuInventoryBox || Describers.DescribeAc(AcRef.Menu, AcRef.Element) != null)) return false;
            if (Describers.DescribeSelectable(Sel, ChildTexts()) != null) return false;
            if (Sel is Dropdown || Sel is TMPro.TMP_Dropdown || Sel is InputField) return true;
            if (Sel is Slider || Sel is Toggle) return !TextUtil.HasContent(ChildTexts());
            return false;
        }

        private string ChildTexts()
        {
            var texts = UiUtil.VisibleTexts(Sel.transform);
            // Inputs show their own text through the state; dropdowns show the caption.
            var input = Sel as InputField;
            if (input != null) texts.RemoveAll(c => c == input.textComponent || c == input.placeholder);
            texts.Sort((a, b) => UiUtil.CompareVisual(UiUtil.ScreenCenter(a), UiUtil.ScreenCenter(b)));
            var parts = new List<string>();
            foreach (var c in texts) parts.Add(Describers.DescribeText(c));
            return TextUtil.Join(", ", parts);
        }

        public override bool Activate()
        {
            if (Sel == null || !Sel.IsInteractable()) return false;
            if (Sel is Slider || Sel is Scrollbar) { Speech.Speaker.Say(Str.UseLeftRight); return true; }
            if (Sel is Dropdown || Sel is TMPro.TMP_Dropdown) { Speech.Speaker.Say(Str.UseLeftRight); return true; }
            return UiActions.Activate(Sel.gameObject);
        }

        public override bool Adjust(int direction) { return UiActions.Adjust(Sel.gameObject, direction); }

        public override void OnFocus()
        {
            if (Sel == null) return;
            UiActions.ScrollIntoView(Sel.gameObject);
            if (ModConfig.TakeOverUiNavigation.Value) UiActions.Select(Sel.gameObject);
            if (ModConfig.HoverOnFocus.Value) UiActions.Hover(Sel.gameObject);
        }
    }

    /// <summary>An object that reacts to pointer clicks but is not a Selectable (EventTrigger or custom handler).</summary>
    internal sealed class ClickableItem : NavItem
    {
        private readonly GameObject _go;
        public ClickableItem(GameObject go) { _go = go; ScreenPos = UiUtil.ScreenCenter(go.transform); }
        public override object Identity { get { return _go; } }
        public override GameObject Go { get { return _go; } }
        public override bool IsInteractive { get { return true; } }
        public override string Label()
        {
            if (_go == null) return Str.NothingHere;
            var parts = new List<string>();
            foreach (var c in UiUtil.VisibleTexts(_go.transform)) parts.Add(Describers.DescribeText(c));
            string label = TextUtil.Join(", ", parts);
            if (!TextUtil.HasContent(label))
            {
                var img = _go.GetComponent<Image>();
                label = IconWords.WordFor(img != null ? img.sprite : null) ?? TextUtil.Humanize(_go.name);
            }
            return ModConfig.SayRoles ? label + ", " + Str.ButtonRole : label;
        }
        public override bool Activate() { return UiActions.Activate(_go); }
        public override void OnFocus() { if (ModConfig.HoverOnFocus.Value && _go != null) UiActions.Hover(_go); }
    }

    /// <summary>Read-only text.</summary>
    internal sealed class TextItem : NavItem
    {
        private readonly Component _text;
        public TextItem(Component text) { _text = text; ScreenPos = UiUtil.ScreenCenter(text); }
        public override object Identity { get { return _text; } }
        public override GameObject Go { get { return _text != null ? _text.gameObject : null; } }
        public override string Label() { return _text == null ? Str.NothingHere : Describers.DescribeText(_text); }
        public override void OnFocus() { if (_text != null) UiActions.ScrollIntoView(_text.gameObject); }
    }

    /// <summary>Link from a UI object to the Adventure Creator menu element that owns it, for labels when the UI has no text.</summary>
    internal sealed class AcElementRef
    {
        public Menu Menu;
        public MenuElement Element;
        public int Slot;
        public string Label()
        {
            return Safe.Get("AcElementRef.Label", () =>
            {
                string l = AdvGame.ConvertTokens(Element.GetLabel(Slot, GameData.Language));
                if (!TextUtil.HasContent(l)) l = TextUtil.Humanize(Element.title);
                return l;
            }, null);
        }
    }

    /// <summary>An element slot of an Adventure Creator menu drawn by AC itself (no Unity UI objects).</summary>
    internal sealed class AcImguiItem : NavItem
    {
        private readonly Menu _menu;
        private readonly MenuElement _element;
        private readonly int _slot;

        public AcImguiItem(Menu menu, MenuElement element, int slot, int order)
        {
            _menu = menu; _element = element; _slot = slot;
            ScreenPos = new Vector2(0, -order);
        }

        public override object Identity { get { return _element.GetHashCode() * 31 + _slot; } }
        public override bool IsInteractive { get { return !(_element is MenuLabel) && !(_element is MenuGraphic) && _element.isClickable; } }
        public override string Label()
        {
            string l = Safe.Get("AcImguiItem.Label", () => AdvGame.ConvertTokens(_element.GetLabel(_slot, GameData.Language)), null);
            if (!TextUtil.HasContent(l)) l = TextUtil.Humanize(_element.title);
            var toggle = _element as MenuToggle;
            if (toggle != null) l = TextUtil.Join(", ", l, toggle.isOn ? Str.Checked : Str.NotChecked);
            var slider = _element as MenuSlider;
            if (slider != null) l = TextUtil.Join(", ", l, Mathf.RoundToInt(slider.amount * 100f) + "%");
            if (ModConfig.SayRoles && IsInteractive && toggle == null && slider == null) l += ", " + Str.ButtonRole;
            return l;
        }
        public override bool Activate()
        {
            if (!IsInteractive) return false;
            // PlayerMenus.SimulateClick is AC's public way to click a menu element; it runs the same CheckClick as a mouse click.
            return Safe.Get("AcImguiItem.Activate", () => { PlayerMenus.SimulateClick(_menu.title, _element, _slot); return true; }, false);
        }
    }

    /// <summary>A person or object in the room (an AC Hotspot).</summary>
    internal sealed class HotspotItem : NavItem
    {
        public readonly Hotspot Hs;
        public HotspotItem(Hotspot hs)
        {
            Hs = hs;
            var cam = Camera.main;
            if (cam != null)
            {
                Vector3 p = cam.WorldToScreenPoint(Safe.Get("Hotspot.GetIconPosition", () => hs.GetIconPosition(), hs.transform.position));
                ScreenPos = new Vector2(p.x, 0);
            }
        }
        public override object Identity { get { return Hs; } }
        public override GameObject Go { get { return Hs != null ? Hs.gameObject : null; } }
        public override bool IsInteractive { get { return true; } }
        public string Name { get { return Hs == null ? "" : TextUtil.Clean(Safe.Get("Hotspot.GetName", () => Hs.GetName(GameData.Language), Hs.name)); } }
        public override string Label()
        {
            string label = TextUtil.Join(", ", Name, Safe.Get("Hotspot.Role", () => GameData.HotspotRole(Hs), null));
            var held = KickStarter.runtimeInventory != null ? KickStarter.runtimeInventory.SelectedItem : null;
            if (held != null) label = TextUtil.Join(", ", label, string.Format(Str.EnterUsesItem, TextUtil.Clean(held.GetLabel(GameData.Language))));
            return label;
        }
        public override bool Activate()
        {
            if (Hs == null || !Hs.IsOn()) return false;
            if (KickStarter.stateHandler == null || !KickStarter.stateHandler.IsInGameplay() || KickStarter.playerInteraction == null) return false;
            // Same choice AC makes for a left click on a hotspot (PlayerInteraction.HandleInteraction, context sensitive):
            // a selected inventory item is used on it; otherwise its Use interaction; otherwise Examine if left click examines.
            var inv = KickStarter.runtimeInventory;
            if (inv != null && inv.SelectedItem != null)
            {
                Speech.Speaker.Say(string.Format(Str.UsingItemOn, TextUtil.Clean(inv.SelectedItem.GetLabel(GameData.Language)), Name));
                AutoReader.ItemUsedAt = Time.realtimeSinceStartup;
                KickStarter.playerInteraction.UseInventoryOnHotspot(Hs, inv.SelectedItem.id);
                if (KickStarter.settingsManager != null && KickStarter.settingsManager.inventoryDisableLeft) inv.SetNull();
                return true;
            }
            if (Hs.HasContextUse())
            {
                // Only what the click does: people are talked to, objects used (AC walks the king only if the
                // hotspot's button asks for it).
                Speech.Speaker.Say(string.Format(Hs.GetComponentInParent<AC.Char>() != null ? Str.TalkingTo : Str.Walking, Name));
                KickStarter.playerInteraction.UseHotspot(Hs);
                return true;
            }
            if (Hs.HasContextLook() && KickStarter.cursorManager != null && KickStarter.cursorManager.leftClickExamine) return Examine();
            return false;
        }
        public override bool Examine()
        {
            if (Hs == null || !Hs.provideLookInteraction) { Speech.Speaker.Say(Str.ExamineNotAvailable); return true; }
            if (KickStarter.stateHandler == null || !KickStarter.stateHandler.IsInGameplay() || KickStarter.playerInteraction == null) return false;
            Speech.Speaker.Say(string.Format(Str.Examining, Name));
            KickStarter.playerInteraction.ExamineHotspot(Hs);
            return true;
        }
        public override string Details()
        {
            return Safe.Get("Hotspot.GetFullLabel", () => TextUtil.Clean(Hs.GetFullLabel(GameData.Language)), null);
        }
    }
}

namespace YesYourGraceAccess.Nav
{
    /// <summary>
    /// The countdown bar of timed choices: AC's MenuTimer element shows it in a non-interactive Slider (uiSlider).
    /// It is read as the seconds left, and only while a timed conversation runs.
    /// </summary>
    internal sealed class TimerItem : NavItem
    {
        private readonly Slider _slider;
        public TimerItem(Slider slider) { _slider = slider; ScreenPos = UiUtil.ScreenCenter(slider); }
        public override object Identity { get { return _slider; } }
        public override GameObject Go { get { return _slider != null ? _slider.gameObject : null; } }

        private static Conversation Active { get { return KickStarter.playerInput != null ? KickStarter.playerInput.activeConversation : null; } }

        public bool IsRunning { get { var c = Active; return c != null && c.isTimed; } }

        public override string Label()
        {
            var c = Active;
            if (c == null || !c.isTimed) return Str.NothingHere;
            // GetTimeRemaining() is the fraction of the time left (AC/Conversation.cs); timer is the full time in seconds.
            // When the mod stopped the timer, it says so and names the game's default answer.
            return TimedChoices.Describe(c, true);
        }

        public static bool IsTimerSlider(Slider s)
        {
            if (s == null || KickStarter.playerMenus == null) return false;
            foreach (var m in PlayerMenus.GetMenus(true))
            {
                if (m == null || m.elements == null) continue;
                foreach (var e in m.elements)
                {
                    var t = e as MenuTimer;
                    if (t != null && t.uiSlider == s) return true;
                }
            }
            return false;
        }
    }
}

namespace YesYourGraceAccess.Nav
{
    /// <summary>
    /// A room exit: an AC trigger at the edge of a room whose actions turn on the "Castle Map" menu
    /// (ThroneRoom Trigger2D Left/Right, CouncilChamber LeaveLeft/LeaveRight, CastleWall LeaveLeftBottom/LeaveRightBottom/LeaveRightTop).
    /// A sighted player clicks the floor there and the king walks into it; the mod sends the king to the same point
    /// with AC's own pathfinding (Char.MoveToPoint with pathfinding, as PlayerMovement does for a floor click).
    /// </summary>
    internal sealed class ExitItem : NavItem
    {
        private readonly AC_Trigger _trigger;

        public ExitItem(AC_Trigger t)
        {
            _trigger = t;
            var cam = Camera.main;
            if (cam != null)
            {
                Vector3 p = cam.WorldToScreenPoint(Target);
                ScreenPos = new Vector2(p.x, 0);
            }
        }

        public override object Identity { get { return _trigger; } }
        public override GameObject Go { get { return _trigger != null ? _trigger.gameObject : null; } }
        public override bool IsInteractive { get { return true; } }

        private Vector3 Target
        {
            get
            {
                if (_trigger == null) return Vector3.zero;
                var c2 = _trigger.GetComponent<Collider2D>();
                if (c2 != null) return c2.bounds.center;
                var c3 = _trigger.GetComponent<Collider>();
                if (c3 != null) return c3.bounds.center;
                return _trigger.transform.position;
            }
        }

        private string Direction
        {
            get
            {
                string n = _trigger != null ? _trigger.gameObject.name : "";
                string side = n.Contains("Left") ? Str.ExitLeft : n.Contains("Right") ? Str.ExitRight : TextUtil.Humanize(n);
                if (n.Contains("Top")) side += ", " + Str.ExitTop;
                else if (n.Contains("Bottom")) side += ", " + Str.ExitBottom;
                return side;
            }
        }

        public override string Label() { return TextUtil.Join(", ", Direction, Str.ExitOpensMap); }

        public override bool Activate()
        {
            if (_trigger == null || KickStarter.player == null || KickStarter.stateHandler == null) return false;
            if (KickStarter.stateHandler.gameState != GameState.Normal) { Speech.Speaker.Say(Str.CannotWalkNow); return true; }
            // PlayerMovement only moves the king on a floor click when not all directions are locked
            // ("Throne: Use" locks them while he sits).
            if (KickStarter.playerInput != null && KickStarter.playerInput.AllDirectionsLocked())
            {
                Speech.Speaker.Say(GameData.IsTrue(GameData.VarIsSitting) ? Str.CannotWalkSitting : Str.CannotWalkNow);
                return true;
            }
            Speech.Speaker.Say(string.Format(Str.WalkingToExit, Loc.Current() == 0 ? Direction.ToLowerInvariant() : Direction));
            KickStarter.player.MoveToPoint(Target, false, true);
            return true;
        }

        /// <summary>Triggers in the scene that open the castle map.</summary>
        public static List<AC_Trigger> FindExits()
        {
            var list = new List<AC_Trigger>();
            foreach (var t in Object.FindObjectsOfType<AC_Trigger>())
            {
                if (t == null || !t.gameObject.activeInHierarchy || t.actions == null) continue;
                var c2 = t.GetComponent<Collider2D>();
                if (c2 != null && !c2.enabled) continue;
                foreach (var a in t.actions)
                {
                    var ms = a as ActionMenuState;
                    if (ms != null && ms.changeType == ActionMenuState.MenuChangeType.TurnOnMenu && ms.menuToChange == "Castle Map")
                    {
                        list.Add(t);
                        break;
                    }
                }
            }
            return list;
        }
    }
}
