using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.UI;

namespace YesYourGraceAccess.Game
{
    /// <summary>
    /// Game-specific descriptions for UI objects whose meaning is shown by icons, colours or images.
    /// Each rule is tied to a verified game component (see docs/GAME_NOTES.md). Anything not matched here
    /// is described generically from its texts.
    /// </summary>
    internal static class Describers
    {
        /// <summary>
        /// Description of an Adventure Creator menu element whose meaning is only shown by graphics, or null.
        /// Castle Map: each room button has sibling graphics named &lt;room&gt;Loc (you are here), &lt;room&gt;Icon (blue,
        /// important matter) and &lt;room&gt;Opt (green, optional conversation), shown by CheckEryksLocation,
        /// CheckMainDialogues and CheckOptionalDialogues when the map opens.
        /// </summary>
        public static string DescribeAc(AC.Menu menu, AC.MenuElement e)
        {
            if (menu == null || e == null) return null;
            if (menu.title == "Castle Map" && e.title == "CloseCastleMap") return Str.CloseCastleMap;
            if (menu.title == "Quest Log" && e.title == "Close Quest Log") return Str.CloseArchives;
            // "Text Prompt": a button over the whole screen that closes the game's message (TextPrompt action).
            if (menu.title == "Text Prompt" && e.title == "Whole Screen Button")
            {
                string text = null;
                foreach (var other in menu.elements)
                    if (other is AC.MenuLabel && other.title == "Text")
                    {
                        // What the screen shows: the label's own text may hold tokens such as "[var:84]" (the map's
                        // "General sent" message), which the game replaces only in the displayed text.
                        var shown = ((AC.MenuLabel)other).uiText;
                        text = shown != null && TextUtil.HasContent(shown.text) ? TextUtil.Clean(shown.text)
                            : Safe.Get("TextPrompt.Text", () => TextUtil.Clean(AC.AdvGame.ConvertTokens(other.GetLabel(0, GameData.Language))), null);
                    }
                return TextUtil.Join(". ", text, Str.ContinueButton);
            }
            if (menu.title == "Castle Map" && e is AC.MenuButton && e.title != "CloseCastleMap")
            {
                // The buttons have no label (label "", lineID -1); their names are SpeechManager lines 10734 to 10739,
                // owned by the element ("CastleWall": "Castle Wall", Rempart, Festungsmauer...).
                string english = TextUtil.Humanize(e.title);
                string name = GameData.TranslatedText(english, e.title);
                var parts = new List<string> { TextUtil.HasContent(name) ? name : english };
                if (ElementVisible(menu.title, e.title + "Loc")) parts.Add(Str.YouAreHere);
                if (ElementVisible(menu.title, e.title + "Icon")) parts.Add(Str.ImportantMatter);
                if (ElementVisible(menu.title, e.title + "Opt")) parts.Add(Str.OptionalTalk);
                return TextUtil.Join(", ", parts);
            }
            if (menu.title == "Resource Panel")
            {
                // TurnAdvanceBtn shows "Next Turn Inactive" instead of "Next Turn" while petitioners wait; it does nothing.
                if (e.title == "Next Turn Inactive") return Str.NextTurnInactive;
                if (e.title == "Shift Left") return Str.ShiftLeft;
                if (e.title == "Shift Right") return Str.ShiftRight;
            }
            return null;
        }

        /// <summary>Elements that only block mouse clicks and do nothing ("Resource Cover" has no action list).</summary>
        public static bool IsNoise(AC.Menu menu, AC.MenuElement e)
        {
            return menu != null && e != null && menu.title == "Resource Panel" && e.title == "Resource Cover";
        }

        private static Text FindText(Transform root, string path)
        {
            Transform t = root.Find(path);
            return t != null ? t.GetComponent<Text>() : null;
        }

        private static bool ElementVisible(string menuTitle, string elementTitle)
        {
            return Safe.Get("ElementVisible", () =>
            {
                var el = AC.PlayerMenus.GetElementWithName(menuTitle, elementTitle);
                return el != null && el.IsVisible;
            }, false);
        }

        /// <summary>Full description of a selectable, or null for the generic description.</summary>
        public static string DescribeSelectable(Selectable s, string genericTexts)
        {
            if (s == null) return null;
            GameObject go = s.gameObject;

            // Lords panel: LordButtonIcons sits on the lord's Toggle (LordButtonIcons.ViewLord(Toggle) uses button.GetComponent<LordButtonIcons>()).
            var lord = go.GetComponent<LordButtonIcons>();
            if (lord != null)
            {
                int i = GameData.LordIndex(go.name);
                string name = lord.characterName != null && TextUtil.HasContent(lord.characterName.text) ? lord.characterName.text : (i >= 0 ? GameData.LordDisplayName(i) : TextUtil.Humanize(go.name));
                return TextUtil.Join(", ", name, i >= 0 ? GameData.LordState(i) : null);
            }

            // Weekly summary, resources saved: the Add and Minus buttons (ResourceSaveButtons.SaveSupplyAdd /
            // SaveSuppliesMinus) move supplySaveCost supplies to or from the store (global variable 294, goal
            // suppliesGoal); the amount is otherwise only drawn as crates.
            var save = go.GetComponent<ResourceSaveButtons>();
            if (save != null && save.panelRef != null)
            {
                var p = save.panelRef;
                bool add = go.name.IndexOf("Minus", System.StringComparison.OrdinalIgnoreCase) < 0;
                string what = string.Format(add ? Str.SaveSuppliesAdd : Str.SaveSuppliesMinus, p.supplySaveCost);
                int saved;
                GameData.TryGetInt(GameData.VarSuppliesSaved, out saved);
                return TextUtil.Join(", ", what, string.Format(Str.SuppliesSavedOf, saved, p.suppliesGoal));
            }

            // Agents panel: AgentButtonIcons on the agent's Toggle, named like the agent (AgentPanel.ViewAgent compares button.name).
            var agent = go.GetComponent<AgentButtonIcons>();
            if (agent != null)
            {
                int i = GameData.AgentIndex(go.name);
                if (i >= 0) return GameData.AgentState(i);
            }

            // Map: each location is a Toggle with MapButtons; LabelSelected/Text holds its name. Selecting it runs
            // MapButtons.ShowLocationPanel, which opens its child LocationPanel (CharacterName, CharacterAlliance) with
            // an ExploreButton (magnifying glass, OpenExplorePanel) or an InviteButton (OpenInvitePanel).
            var mapLoc = go.GetComponent<MapButtons>();
            if (mapLoc != null && s is Toggle)
            {
                Transform label = go.transform.Find("LabelSelected/Text");
                Text labelText = label != null ? label.GetComponent<Text>() : null;
                string name = labelText != null && TextUtil.HasContent(labelText.text) ? TextUtil.Clean(labelText.text) : TextUtil.Humanize(go.name);
                var parts = new List<string> { name };
                Transform panel = go.transform.Find("LocationPanel");
                if (panel != null && panel.gameObject.activeInHierarchy)
                {
                    Text who = FindText(panel, "LocationData/CharacterName");
                    Text side = FindText(panel, "LocationData/CharacterAlliance");
                    string whoText = who != null ? TextUtil.Clean(who.text) : null;
                    parts.Add(whoText == "???" ? Str.MapUnknown : whoText);
                    if (side != null) parts.Add(TextUtil.Clean(side.text));
                    Transform explore = panel.Find("ExploreButton"), invite = panel.Find("InviteButton");
                    if (explore != null && explore.gameObject.activeInHierarchy) parts.Add(Str.MapExploreNext);
                    else if (invite != null && invite.gameObject.activeInHierarchy) parts.Add(Str.MapInviteNext);
                }
                return TextUtil.Join(", ", parts);
            }
            if (go.name == "ExploreButton" && go.GetComponentInParent<MapButtons>() != null) return Str.MapExploreButton;
            if (go.name == "InviteButton" && go.GetComponentInParent<MapButtons>() != null) return Str.MapInviteButton;

            // Weekly report: agent payment rows (WeeklyIncomePanel.UpdateAgentPayments).
            var pay = go.GetComponent<AgentPaymentGUI>();
            if (pay != null)
            {
                string name = pay.agentName != null ? pay.agentName.text : null;
                string cost = pay.agentCost != null ? pay.agentCost.text : null;
                string costWord = pay.agentIcon != null && pay.agentIcon.sprite == pay.goldIcon ? Str.Gold : IconWords.WordFor(pay.agentIcon != null ? pay.agentIcon.sprite : null);
                var t = s as Toggle;
                string state = t == null ? null : (t.isOn ? Str.Paid : Str.NotPaid);
                return TextUtil.Join(", ", name, TextUtil.Join(" ", costWord, cost), state);
            }

            // Weekly report: upgrades (UpgradeDetails); exactly one cost field is set, and it decides the icon.
            var up = go.GetComponent<UpgradeDetails>();
            if (up != null)
            {
                string costText = null;
                if (up.goldCost != 0) costText = Str.Gold + " " + up.goldCost;
                else if (up.suppliesCost != 0) costText = Str.Supplies + " " + up.suppliesCost;
                else if (up.armyCost != 0) costText = Str.Army + " " + up.armyCost;
                else if (up.contentCost != 0) costText = Str.Happiness + " " + up.contentCost;
                string texts = TextsExcept(go.transform, up.valueText);
                var t = up.upgradeToggle != null ? up.upgradeToggle : s as Toggle;
                string state = t != null && t.isOn ? Str.Bought : null;
                return TextUtil.Join(", ", texts, costText != null ? string.Format(Str.Cost, costText) : null, state);
            }

            // Map locations: MapButtons.ShowLocationPanel(Toggle) is called with the location toggle, named like the location.
            var map = MapButtonsInstance();
            if (map != null && IsMapLocation(map, go))
            {
                string state = GameData.LocationState(go.name);
                string texts = TextUtil.HasContent(genericTexts) ? genericTexts : TextUtil.Humanize(go.name);
                return TextUtil.Join(", ", texts, state);
            }

            // Evidence table (EvidenceTableGUI): each item has an "agent" button and a "clue" button whose Image shows
            // the lockedClue or unlockedClue sprite. Hovering calls Update<Item>Info, which the TextWatcher reads.
            var ev = go.GetComponentInParent<EvidenceTableGUI>();
            if (ev != null)
            {
                Image img = go.GetComponent<Image>();
                string kind = null;
                if (img != null && (img == ev.phialAgentImage || img == ev.toothAgentImage || img == ev.letterAgentImage)) kind = Str.EvidenceExpert;
                else if (img != null && (img == ev.phialClueImage || img == ev.toothClueImage || img == ev.letterClueImage)) kind = Str.EvidenceSuspects;
                if (kind != null)
                {
                    string item = img == ev.phialAgentImage || img == ev.phialClueImage ? Str.EvidencePhial
                        : img == ev.toothAgentImage || img == ev.toothClueImage ? Str.EvidenceTooth : Str.EvidenceLetter;
                    string state = img.sprite == ev.unlockedClue ? Str.EvidenceFound : img.sprite == ev.lockedClue ? Str.EvidenceNotFound : null;
                    return TextUtil.Join(", ", item + ": " + kind, state);
                }
            }

            // Archive entries: QuestEntry_GUI on the entry button; unread entries use QuestLogManager.newQuestColor.
            var quest = go.GetComponentInParent<QuestEntry_GUI>();
            if (quest != null && QuestLogManager.instance != null)
            {
                var text = go.GetComponentInChildren<Text>();
                bool isNew = text != null && UiUtil.ColorsClose(text.color, QuestLogManager.instance.newQuestColor) && !UiUtil.ColorsClose(QuestLogManager.instance.newQuestColor, QuestLogManager.instance.oldQuestColor);
                return TextUtil.Join(", ", genericTexts, isNew ? Str.NewEntry : null);
            }

            return null;
        }

        /// <summary>
        /// For an Archives entry button (QuestEntry_GUI, made by QuestLogManager.AddEntry): the text the game shows under
        /// DETAILS ("QuestDescription", filled by QuestEntry_GUI.SelectEntry), with the entry's name first. Else null.
        /// </summary>
        public static string ArchiveEntryText(GameObject go)
        {
            if (go == null) return null;
            var quest = go.GetComponentInChildren<QuestEntry_GUI>() ?? go.GetComponentInParent<QuestEntry_GUI>();
            if (quest == null) return null;
            var root = go.transform.root;
            Text details = null;
            foreach (var t in root.GetComponentsInChildren<Text>(false))
                if (t.gameObject.name == "QuestDescription") { details = t; break; }
            string title = null;
            var titleText = go.GetComponentInChildren<Text>();
            if (titleText != null) title = TextUtil.Clean(titleText.text);
            string body = details != null ? TextUtil.Clean(details.text) : null;
            return TextUtil.Join(". ", title, TextUtil.HasContent(body) ? body : Str.EntryEmpty);
        }

        /// <summary>
        /// Map: the Archives entry of a hearing's place. A place with a hearing has a LevyCharacter whose levyCharacter
        /// object is named like the quest (MapButtons.ShowLocationPanel matches it with QuestManager.questTitle to write
        /// "Hearing: &lt;title&gt;"). The text is the one QuestEntry_GUI.SelectEntry shows in the Archives, in the game's
        /// language. Read only: the entry is not marked as read. Null when go is not a map place; Str.MapNoEntry when
        /// the place has no entry.
        /// </summary>
        public static string MapEntryText(GameObject go)
        {
            if (go == null) return null;
            var levy = go.GetComponentInParent<LevyCharacter>();
            if (levy == null)
            {
                // A map place (or its Explore or Invite button) without a hearing.
                bool onMap = go.GetComponentInParent<MapButtons>() != null;
                return onMap ? Str.MapNoEntry : null;
            }
            var qm = QuestManager.instance;
            if (qm == null || levy.levyCharacter == null) return Str.MapNoEntry;
            string key = levy.levyCharacter.name;
            for (int i = 0; i < qm.questCount && i < qm.questTitle.Length; i++)
            {
                if (qm.questTitle[i] != key) continue;
                string title = TranslationManager.instance != null ? TranslationManager.instance.TranslateToAll(qm.questTitle[i], qm.questTitleID[i]) : qm.questTitle[i];
                string body = QuestDescription(qm, i, GameData.Language);
                return TextUtil.Join(". ", TextUtil.Clean(title), TextUtil.HasContent(body) ? TextUtil.Clean(body) : Str.EntryEmpty);
            }
            return Str.MapNoEntry;
        }

        // As QuestEntry_GUI.SelectEntry: language 0 is questDescription, 1 to 9 the descriptionTranslation arrays.
        private static string QuestDescription(QuestManager qm, int i, int language)
        {
            string[] arr;
            switch (language)
            {
                case 1: arr = qm.descriptionTranslation1; break;
                case 2: arr = qm.descriptionTranslation2; break;
                case 3: arr = qm.descriptionTranslation3; break;
                case 4: arr = qm.descriptionTranslation4; break;
                case 5: arr = qm.descriptionTranslation5; break;
                case 6: arr = qm.descriptionTranslation6; break;
                case 7: arr = qm.descriptionTranslation7; break;
                case 8: arr = qm.descriptionTranslation8; break;
                case 9: arr = qm.descriptionTranslation9; break;
                default: arr = qm.questDescription; break;
            }
            return arr != null && i < arr.Length ? arr[i] : null;
        }

        /// <summary>Label for a static text, adding the word for an icon the game shows instead of a word.</summary>
        public static string DescribeText(Component text)
        {
            string raw = UiUtil.GetText(text);
            var t = text as Text;
            if (t != null)
            {
                string word = KnownTextWord(t);
                if (word != null) return TextUtil.Join(" ", word, raw);
                string row = TransferRow(t);
                if (row != null) return row;
            }
            string icon = IconWords.WordNear(text);
            if (icon != null && IsNumberLike(raw)) return TextUtil.Join(" ", icon, raw);
            return raw;
        }

        /// <summary>True if this text is already part of another item's description and should not be listed alone.</summary>
        public static bool IsConsumed(Component text)
        {
            var t = text as Text;
            if (t == null) return false;
            // The game's message (Text Prompt "Text" label) is read with its Continue button (Whole Screen Button).
            var promptText = Safe.Get("TextPrompt.uiText", () => AC.PlayerMenus.GetElementWithName("Text Prompt", "Text") as AC.MenuLabel, null);
            if (promptText != null && promptText.uiText == t) return true;
            // Transfer row values are read with their row title.
            var panel = WeeklyPanel();
            if (panel != null && panel.transferParentPanel != null)
            {
                Transform row = t.transform.parent;
                if (row != null && row.parent == panel.transferParentPanel.transform && t.transform.GetSiblingIndex() >= 1 && t.transform.GetSiblingIndex() <= 4) return true;
            }
            return false;
        }

        private static string KnownTextWord(Text t)
        {
            var labels = GameData.FindResourceLabels();
            if (labels != null)
            {
                if (t == labels.goldText) return Str.Gold;
                if (t == labels.suppliesText) return Str.Supplies;
                if (t == labels.armyText) return Str.Army;
                if (t == labels.contentText) return Str.Happiness;
                if (t == labels.generalsText) return Str.Generals;
                if (t == labels.witchesText) return Str.Witches;
                if (t == labels.huntersText) return Str.Hunters;
                if (t == labels.pigeonsText) return Str.Pigeons;
            }
            var panel = WeeklyPanel();
            if (panel != null)
            {
                if (t == panel.goldTotalLabel) return Str.Gold + " " + Str.Total;
                if (t == panel.suppliesTotalLabel) return Str.Supplies + " " + Str.Total;
                if (t == panel.armyTotalLabel) return Str.Army + " " + Str.Total;
                if (t == panel.contentTotalLabel) return Str.Happiness + " " + Str.Total;
                if (t == panel.armyGoalLabel) return Str.ArmyGoal;
                if (t == panel.armyCostLabel) return Str.UpkeepCost;
                if (t == panel.supplyCostLabel) return Str.SuppliesSaved;
            }
            return null;
        }

        /// <summary>
        /// A transfer row made by WeeklyIncomePanel.AddTransferInstance: child 0 title, children 1-4 gold, supplies,
        /// army and happiness values (a value object is inactive when its value is 0).
        /// </summary>
        private static string TransferRow(Text t)
        {
            var panel = WeeklyPanel();
            if (panel == null || panel.transferParentPanel == null) return null;
            Transform row = t.transform.parent;
            if (row == null || row.parent != panel.transferParentPanel.transform || t.transform.GetSiblingIndex() != 0) return null;
            string[] words = { Str.Gold, Str.Supplies, Str.Army, Str.Happiness };
            var parts = new List<string>();
            parts.Add(t.text);
            for (int i = 1; i <= 4 && i < row.childCount; i++)
            {
                Transform c = row.GetChild(i);
                if (!c.gameObject.activeInHierarchy) continue;
                var v = c.GetComponent<Text>();
                if (v != null && TextUtil.HasContent(v.text)) parts.Add(words[i - 1] + " " + v.text);
            }
            return TextUtil.Join(", ", parts);
        }

        private static string TextsExcept(Transform root, Component except)
        {
            var parts = new List<string>();
            foreach (var c in UiUtil.VisibleTexts(root))
                if (c != except) parts.Add(UiUtil.GetText(c));
            return TextUtil.Join(", ", parts);
        }

        private static bool IsNumberLike(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            string c = s.Trim();
            if (c.Length == 0) return false;
            int digits = 0;
            foreach (char ch in c) if (char.IsDigit(ch)) digits++;
            return digits > 0 && digits >= c.Length / 2;
        }

        private static WeeklyIncomePanel _weekly;
        private static float _weeklyAt = -100f;
        public static WeeklyIncomePanel WeeklyPanel()
        {
            if (_weekly != null) return _weekly;
            if (Time.realtimeSinceStartup - _weeklyAt < 2f) return null;
            _weeklyAt = Time.realtimeSinceStartup;
            _weekly = Safe.Get("FindWeeklyIncomePanel", () => Object.FindObjectOfType<WeeklyIncomePanel>(), null);
            return _weekly;
        }

        private static MapButtons _map;
        private static float _mapAt = -100f;
        public static MapButtons MapButtonsInstance()
        {
            if (_map != null) return _map;
            if (Time.realtimeSinceStartup - _mapAt < 2f) return null;
            _mapAt = Time.realtimeSinceStartup;
            _map = Safe.Get("FindMapButtons", () => Object.FindObjectOfType<MapButtons>(), null);
            return _map;
        }

        private static bool IsMapLocation(MapButtons map, GameObject go)
        {
            if (map.allLocations != null)
                foreach (var g in map.allLocations) if (g == go) return true;
            if (map.levyLocation != null)
                foreach (var g in map.levyLocation) if (g == go) return true;
            return false;
        }
    }
}
