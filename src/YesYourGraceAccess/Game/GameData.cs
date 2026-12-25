using System;
using System.Collections.Generic;
using AC;
using UnityEngine;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.UI;

namespace YesYourGraceAccess.Game
{
    /// <summary>
    /// Read-only access to game state. Every ID and member here is verified in docs/GAME_NOTES.md.
    /// Global variables are read with synchronise=false so reading never changes anything.
    /// </summary>
    internal static class GameData
    {
        // AC global variable IDs (verified from ResourcePanelLabels, QueueManager, WeeklyIncomePanel, NotificationPanel, MapButtons).
        public const int VarWeek = 0;
        public const int VarGold = 1;
        public const int VarSupplies = 2;
        public const int VarArmy = 3;
        public const int VarHappiness = 4;
        public const int VarQueue = 5;
        public const int VarMapMessage = 84;
        public const int VarWitchesHired = 96;
        public const int VarHuntersHired = 98;
        // Verified in the game data (action lists NextTurnButton, CheckMainDialogues, CheckOptionalDialogues,
        // InitMainCharacter, Throne: Use, Trigger2D Left/Right, QueueWaiting); see docs/GAME_NOTES.md.
        public const int VarLetterRead = 16;
        public const int VarLetterSent = 18;
        public const int VarShowTip = 21;
        public const int VarIsSitting = 49;
        public const int VarWearingCrown = 52;
        public const int VarAureleaActive = 75;
        public const int VarLorsuliaActive = 76;
        public const int VarAsaliaActive = 77;
        public const int VarCedaniActive = 78;
        public const int VarAdvisorActive = 86;
        public const int VarCedaniInCouncil = 102;
        public const int VarAureleaOptional = 233;
        public const int VarLorsuliaOptional = 234;
        public const int VarAsaliaOptional = 235;
        public const int VarCedaniOptional = 236;
        public const int VarAdvisorOptional = 237;
        public const int VarDungeonOptional = 238;
        /// <summary>Global 72 isGardenIntroFinished: set by the Gardens' AdvisorIntro once all three daughters are found.</summary>
        public const int VarGardenIntroFinished = 72;
        /// <summary>Gardens local variable 5 daughtersFoundCount (Lorsulia, Asalia, Cedani); at 3 OnVarChange runs AdvisorIntro.</summary>
        public const int LocalDaughtersFound = 5;
        /// <summary>Global 95 generalsAvailable and 93 radovianPostsExplored (MapButtons.ExploreLocation adds 1 per post).</summary>
        public const int VarGeneralsAvailable = 95;
        public const int VarPostsExplored = 93;

        public static bool IsTrue(int id)
        {
            int v;
            return TryGetInt(id, out v) && v != 0;
        }

        public static string SceneName
        {
            get { return Safe.Get("SceneName", () => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, ""); }
        }

        public static int Language
        {
            get { return Safe.Get("Options.GetLanguage", () => Options.GetLanguage(), 0); }
        }

        public static bool AcReady
        {
            get { return Safe.Get("AcReady", () => KickStarter.runtimeVariables != null, false); }
        }

        /// <summary>
        /// The speaker's name as a sighted player knows it: the name of the speaker's hotspot (what the game shows when
        /// the mouse is on the character), because many petitioners' character names are internal ("Ransom",
        /// "LostBelovedSon"). Falls back to AC's own speaker name.
        /// </summary>
        public static string SpeakerName(AC.Speech speech)
        {
            if (speech == null) return null;
            string name = Safe.Get("Speech.GetSpeaker", () => TextUtil.Clean(speech.GetSpeaker(Language)), null);
            AC.Char who = speech.speaker;
            if (who != null && !(who is Player))
            {
                Hotspot hs = Safe.Get("SpeakerHotspot", () => who.GetComponentInChildren<Hotspot>(true), null);
                string h = hs != null ? Safe.Get("SpeakerHotspot.GetName", () => TextUtil.Clean(hs.GetName(Language)), null) : null;
                if (TextUtil.HasContent(h)) return h;
            }
            // The king has no speech label, so AC gives his object name "King Eryk" in every language. The game's own
            // translation of that name is in the SpeechManager (line 11, "From: LordManager": "Roi Eryk", "König Eryk"...).
            if (who != null && string.IsNullOrEmpty(who.speechLabel)) name = TranslatedText(name) ?? name;
            return name;
        }

        private static Dictionary<string, AC.SpeechLine> _linesByText;
        private static Dictionary<string, AC.SpeechLine> _linesByOwnerText;

        /// <summary>
        /// The game's translation of an English text, found among its SpeechManager lines, or null. With an owner (the
        /// menu element or object the line belongs to), that owner's line comes first: older lines with the same text
        /// can be incomplete (line 418 "Dungeon" has no Russian).
        /// </summary>
        public static string TranslatedText(string english, string owner = null)
        {
            int lang = Language;
            if (lang <= 0 || string.IsNullOrEmpty(english)) return null;
            return Safe.Get("TranslatedText", () =>
            {
                if (_linesByText == null)
                {
                    var lines = KickStarter.speechManager != null ? KickStarter.speechManager.lines : null;
                    if (lines == null) return null;
                    _linesByText = new Dictionary<string, AC.SpeechLine>();
                    _linesByOwnerText = new Dictionary<string, AC.SpeechLine>();
                    foreach (var line in lines)
                    {
                        if (line == null || string.IsNullOrEmpty(line.text)) continue;
                        AC.SpeechLine have;
                        if (!_linesByText.TryGetValue(line.text, out have) || line.lineID < have.lineID) _linesByText[line.text] = line;
                        if (!string.IsNullOrEmpty(line.owner)) _linesByOwnerText[line.owner + "\n" + line.text] = line;
                    }
                }
                AC.SpeechLine found = null;
                if (owner != null) _linesByOwnerText.TryGetValue(owner + "\n" + english, out found);
                if (found == null) _linesByText.TryGetValue(english, out found);
                if (found == null || found.translationText == null || found.translationText.Count < lang) return null;
                string t = found.translationText[lang - 1];
                return string.IsNullOrEmpty(t) ? null : TextUtil.Clean(t);
            }, null);
        }

        /// <summary>The crown is inventory item 0 ("Crown", alt label "Crown of Davern", InventoryManager).</summary>
        public const int InvCrown = 0;

        public static bool CarryingCrown()
        {
            return Safe.Get("CarryingCrown", () => KickStarter.runtimeInventory != null && KickStarter.runtimeInventory.IsCarryingItem(InvCrown), false);
        }

        /// <summary>Supplies saved in the store (ResourceSaveButtons, WeeklyIncomePanel.UpdateResourceSaving).</summary>
        public const int VarSuppliesSaved = 294;

        public static bool TryGetInt(int id, out int value)
        {
            value = 0;
            try
            {
                if (KickStarter.runtimeVariables == null) return false;
                GVar v = GlobalVariables.GetVariable(id, false);
                if (v == null) return false;
                value = v.val;
                return true;
            }
            catch (Exception ex) { Log.Exception("GameData.TryGetInt", ex); return false; }
        }

        public static string GetString(int id)
        {
            try
            {
                if (KickStarter.runtimeVariables == null) return null;
                GVar v = GlobalVariables.GetVariable(id, false);
                return v == null ? null : v.textVal;
            }
            catch (Exception ex) { Log.Exception("GameData.GetString", ex); return null; }
        }

        public static string ResourceWord(int varId)
        {
            switch (varId)
            {
                case VarGold: return Str.Gold;
                case VarSupplies: return Str.Supplies;
                case VarArmy: return Str.Army;
                case VarHappiness: return Str.Happiness;
                default: return null;
            }
        }

        public static string ResourceLine(int varId)
        {
            int v;
            if (!TryGetInt(varId, out v)) return null;
            return string.Format(Str.ValueWithWord, ResourceWord(varId), v);
        }

        public static string WeekLine()
        {
            // The resource panel's own turn label ("Week: 2", in the game's language) and month label, if the game
            // shows them; the mod's own "Week 2" only when the turn label is not shown (it would say the week twice).
            string turn = null, month = null;
            var labels = FindResourceLabels();
            if (labels != null)
            {
                turn = labels.turnText != null && labels.turnText.gameObject.activeInHierarchy ? labels.turnText.text : null;
                month = labels.monthText != null && labels.monthText.gameObject.activeInHierarchy ? labels.monthText.text : null;
            }
            int week;
            if (!TextUtil.HasContent(turn) && TryGetInt(VarWeek, out week)) turn = string.Format(Str.Week, week);
            string result = TextUtil.Join(", ", turn, month);
            if (result.Length == 0) result = null;
            string left = TimeLeftLine();
            if (left != null) result = result == null ? left : result + ". " + left;
            return result;
        }

        /// <summary>"Time until ..." exactly as the weekly panel computes it (WeeklyIncomePanel.RefreshTransferPanel).</summary>
        /// <summary>
        /// Role of a person in the room: petitioner and place in the queue (QueueManager.queueCharacterInstance,
        /// slot 0 is the front of the line), or the person currently talking (last AC speech line).
        /// </summary>
        public static string HotspotRole(AC.Hotspot h)
        {
            if (h == null) return null;
            var parts = new List<string>();
            var who = h.GetComponentInParent<AC.Char>();
            // The throne (_Logic/_Hotspots/ThroneHotspot, interaction "Throne: Use" toggles isSitting).
            if (h.gameObject.name == "ThroneHotspot")
                parts.Add(IsTrue(VarIsSitting) ? Str.ThroneSitting : Str.ThroneStanding);
            // The advisor's tip graphic (AdvisorTipGraphic.tipGraphic, shown by QueueWaiting / AdvisorTip when showTip is set).
            if (who != null)
            {
                var tip = Safe.Get("AdvisorTipGraphic", () => who.GetComponentInChildren<AdvisorTipGraphic>(true), null);
                if (tip != null && tip.tipGraphic != null && tip.tipGraphic.activeInHierarchy) parts.Add(Str.HasAdvice);
                string family = FamilyState(who.gameObject.name);
                if (family != null) parts.Add(family);
            }
            int place = PetitionerPlace(h, who);
            if (place > 0)
            {
                parts.Add(place == 1 ? Str.PetitionerFirst : string.Format(Str.PetitionerInLine, place));
                // InitMainCharacter: in the Throne Room a petitioner only comes forward while the king sits
                // (the advisor Audry, the petitioner of week 0, comes forward either way).
                if (place == 1 && SceneName == "ThroneRoom" && !IsTrue(VarIsSitting) && (who == null || who.gameObject.name != "Audry"))
                    parts.Add(Str.SitToCall);
            }
            var talking = AutoReader.LastOtherSpeaker;
            if (who != null && talking != null && who == talking && KickStarter.stateHandler != null
                && (KickStarter.stateHandler.gameState == GameState.DialogOptions || KickStarter.stateHandler.gameState == GameState.Cutscene))
                parts.Add(Str.TalkingWithYou);
            return parts.Count == 0 ? null : string.Join(", ", parts.ToArray());
        }

        public static string TimeLeftLine()
        {
            try
            {
                int week;
                if (!TryGetInt(VarWeek, out week)) return null;
                var tm = TranslationManager.instance;
                if (tm == null) return null;
                string w = tm.TranslateToAll(tm.W, tm.WID);
                if (week >= 4 && week <= 8) return tm.TranslateToAll(tm.weddingTime, tm.weddingTimeID) + " " + (8 - week) + w;
                if (week >= 15 && week < 30) return tm.TranslateToAll(tm.battleTime, tm.battleTimeID) + " " + (29 - week) + w;
                if (week > 30) return tm.TranslateToAll(tm.siegeTime, tm.siegeTimeID) + " " + (50 - week) + w;
                return null;
            }
            catch (Exception ex) { Log.Exception("TimeLeftLine", ex); return null; }
        }

        private static ResourcePanelLabels _labels;
        public static ResourcePanelLabels FindResourceLabels()
        {
            if (_labels != null) return _labels;
            _labels = Safe.Get("FindResourceLabels", () => UnityEngine.Object.FindObjectOfType<ResourcePanelLabels>(), null);
            return _labels;
        }

        public static string AgentsLine()
        {
            try
            {
                var am = AgentManager.instance;
                if (am == null) return null;
                var parts = new System.Collections.Generic.List<string>();
                if (am.generalsHired > 0) parts.Add(Str.Generals + " " + am.generalsAvailable);
                int witches;
                if (TryGetInt(VarWitchesHired, out witches) && witches > 0) parts.Add(Str.Witches + " " + am.witchesAvailable);
                int hunters;
                if (TryGetInt(VarHuntersHired, out hunters) && hunters > 0) parts.Add(Str.Hunters + " " + am.huntersAvailable);
                parts.Add(Str.Pigeons + " " + am.pigeonsAvailable);
                return string.Format(Str.AvailableOfHired, TextUtil.Join(", ", parts));
            }
            catch (Exception ex) { Log.Exception("AgentsLine", ex); return null; }
        }

        public static string PetitionersLine()
        {
            var qm = QueueManager.instance;
            if (qm == null) return null;
            int n = qm.queueCount;
            if (n <= 0) return Str.NoPetitioners;
            return n == 1 ? Str.OnePetitioner : string.Format(Str.Petitioners, n);
        }

        public static string StatusSummary()
        {
            if (!AcReady) return Str.StatusUnavailable;
            return TextUtil.Join(". ",
                WeekLine(),
                TextUtil.Join(", ", ResourceLine(VarGold), ResourceLine(VarSupplies), ResourceLine(VarArmy), ResourceLine(VarHappiness)),
                AgentsLine(),
                PetitionersLine(),
                NextTurnLine(),
                PlaceLine());
        }

        /// <summary>
        /// Blue (important) or green (optional) mark of a family member or the advisor, from the same variables the
        /// castle map icons use (CheckMainDialogues, CheckOptionalDialogues). Matched by the character's object name.
        /// </summary>
        public static string FamilyState(string charName)
        {
            int active = -1, optional = -1;
            switch (charName)
            {
                case "Aurelea": active = VarAureleaActive; optional = VarAureleaOptional; break;
                case "Lorsulia": active = VarLorsuliaActive; optional = VarLorsuliaOptional; break;
                case "Asalia": active = VarAsaliaActive; optional = VarAsaliaOptional; break;
                case "Cedani": active = VarCedaniActive; optional = VarCedaniOptional; break;
                case "Audry": active = VarAdvisorActive; optional = VarAdvisorOptional; break;
                default: return null;
            }
            if (IsTrue(active)) return Str.ImportantMatter;
            if (IsTrue(optional)) return Str.OptionalTalk;
            return null;
        }

        /// <summary>
        /// What the player can or must do now, from the game's own rules:
        /// - NextTurnButton refuses to end the week while a letter is unread or a family member / the advisor is "active";
        /// - TurnAdvanceBtn shows Next Turn only when the petitioner queue is empty;
        /// - InitMainCharacter calls a petitioner forward only while the king sits (isSitting);
        /// - the room exits (Trigger2D Left/Right) only open the castle map while the king wears the crown (isWearingCrown);
        /// - CheckOptionalDialogues marks optional conversations on the castle map.
        /// </summary>
        public static string TodoSummary()
        {
            if (!AcReady) return Str.StatusUnavailable;
            var parts = new List<string>();
            string scene = SceneName;
            bool throneRoom = scene == "ThroneRoom";
            var qm = QueueManager.instance;
            int queue = qm != null ? qm.queueCount : 0;
            if (queue > 0)
            {
                string line = string.Format(Str.TodoPetitioners, queue == 1 ? Str.OnePetitioner : string.Format(Str.Petitioners, queue));
                string first = FirstPetitionerName();
                if (first != null) line += ", " + string.Format(Str.TodoFirstInLine, first);
                parts.Add(line);
                if (throneRoom && !IsTrue(VarIsSitting)) parts.Add(Str.TodoSit);
            }
            if (IsTrue(VarLetterSent) && !IsTrue(VarLetterRead)) parts.Add(Str.TodoLetter);

            // Week 1 in the Gardens is a game of hide and seek. Only when all three daughters are found does Audry
            // take the king to the Throne Room, where ThroneRoomIntro shows the Archives and Agents buttons.
            // The Next Turn button works before that, but ending the week skips all of it.
            int found = HideAndSeekFound();
            if (found >= 0) parts.Add(string.Format(Str.TodoHideAndSeek, found));

            // NextTurnButton (#27-#36): in week 5 the week does not end while a General is available, in weeks 6
            // and 7 while one is available and fewer than 3 Radovian posts have been explored.
            bool sendGeneral = MustSendGeneral();
            if (sendGeneral) parts.Add(Str.TodoSendGeneral);

            var must = new List<string>();
            if (IsTrue(VarAureleaActive)) must.Add(string.Format(Str.PersonAt, Str.NameAurelea, Str.PlaceBedChamber));
            if (IsTrue(VarLorsuliaActive)) must.Add(string.Format(Str.PersonAt, Str.NameLorsulia, Str.PlaceCastleWall));
            if (IsTrue(VarAsaliaActive)) must.Add(string.Format(Str.PersonAt, Str.NameAsalia, Str.PlaceGardens));
            if (IsTrue(VarCedaniActive)) must.Add(string.Format(Str.PersonAt, Str.NameCedani, IsTrue(VarCedaniInCouncil) ? Str.PlaceCouncil : Str.PlaceGardens));
            if (IsTrue(VarAdvisorActive)) must.Add(string.Format(Str.PersonAt, Str.NameAdvisor, Str.PlaceCouncil));
            if (must.Count > 0) parts.Add(string.Format(Str.TodoMustSee, string.Join(", ", must.ToArray())));

            var opt = new List<string>();
            if (IsTrue(VarAureleaOptional)) opt.Add(string.Format(Str.PersonAt, Str.NameAurelea, Str.PlaceBedChamber));
            if (IsTrue(VarLorsuliaOptional)) opt.Add(string.Format(Str.PersonAt, Str.NameLorsulia, Str.PlaceCastleWall));
            if (IsTrue(VarAsaliaOptional)) opt.Add(string.Format(Str.PersonAt, Str.NameAsalia, Str.PlaceGardens));
            if (IsTrue(VarCedaniOptional)) opt.Add(string.Format(Str.PersonAt, Str.NameCedani, IsTrue(VarCedaniInCouncil) ? Str.PlaceCouncil : Str.PlaceGardens));
            if (IsTrue(VarAdvisorOptional)) opt.Add(string.Format(Str.PersonAt, Str.NameAdvisor, Str.PlaceCouncil));
            if (IsTrue(VarDungeonOptional)) opt.Add(Str.DungeonVisit);
            if (opt.Count > 0) parts.Add(string.Format(Str.TodoOptional, string.Join(", ", opt.ToArray())));
            if (IsTrue(VarShowTip)) parts.Add(Str.TodoAdvice);

            if (queue == 0 && must.Count == 0 && found < 0 && !sendGeneral && !(IsTrue(VarLetterSent) && !IsTrue(VarLetterRead)) && NextTurnLine() != null)
                parts.Add(Str.TodoNextTurn);

            if (throneRoom) parts.Add(IsTrue(VarIsSitting) ? Str.TodoSitting : Str.TodoStanding);
            if (!IsTrue(VarWearingCrown) && (throneRoom || scene == "Dungeon"))
                parts.Add(CarryingCrown() ? Str.TodoCrownInInventory : Str.TodoNoCrown);
            if (parts.Count == 0) parts.Add(Str.TodoNothing);
            return TextUtil.Join(". ", parts);
        }

        public static bool MustSendGeneral()
        {
            int week, generals, posts;
            if (!TryGetInt(VarWeek, out week) || week < 5 || week > 7) return false;
            if (!TryGetInt(VarGeneralsAvailable, out generals) || generals <= 0) return false;
            if (week == 5) return true;
            return TryGetInt(VarPostsExplored, out posts) && posts != 3;
        }

        /// <summary>Daughters found so far in the week-1 hide and seek in the Gardens, or -1 when it is not being played.</summary>
        public static int HideAndSeekFound()
        {
            if (SceneName != "Gardens") return -1;
            int week;
            if (!TryGetInt(VarWeek, out week) || week != 1 || IsTrue(VarGardenIntroFinished)) return -1;
            return Safe.Get("daughtersFoundCount", () =>
            {
                GVar v = LocalVariables.GetVariable(LocalDaughtersFound);
                return v != null ? v.val : -1;
            }, -1);
        }

        /// <summary>
        /// Place in the petitioner queue (1 = front), or 0. QueueManager keeps the queue in queueSlot,
        /// queueCharacterInstance (the object in the room) and queueCharacter (the prefab, or for characters already
        /// in the scene such as Audry in week 0, the object from ObjectReferences.allCharacters). The instance is
        /// matched first, then the name ("Name" or "Name(Clone)").
        /// </summary>
        public static int PetitionerPlace(AC.Hotspot h, AC.Char who)
        {
            var q = QueueManager.instance;
            if (q == null || q.queueSlot == null) return 0;
            string whoName = who != null ? who.gameObject.name.Replace("(Clone)", "").Trim() : null;
            int place = 0;
            for (int i = 0; i < q.queueSlot.Length; i++)
            {
                if (!q.queueSlot[i]) continue;
                place++;
                GameObject inst = q.queueCharacterInstance != null && i < q.queueCharacterInstance.Length ? q.queueCharacterInstance[i] : null;
                GameObject prefab = q.queueCharacter != null && i < q.queueCharacter.Length ? q.queueCharacter[i] : null;
                if (inst != null && (h.transform == inst.transform || UiUtil.IsDescendantOf(h.transform, inst.transform) || (who != null && who.gameObject == inst)))
                    return place;
                string qName = inst != null ? inst.name : prefab != null ? prefab.name : null;
                if (whoName != null && qName != null && qName.Replace("(Clone)", "").Trim() == whoName) return place;
            }
            return 0;
        }

        /// <summary>QueueManager contents, for the debug dump.</summary>
        public static string QueueDebug()
        {
            var q = QueueManager.instance;
            if (q == null) return "no QueueManager";
            var parts = new List<string> { "count " + q.queueCount + ", updater " + q.queueUpdater };
            for (int i = 0; i < q.queueSlot.Length; i++)
            {
                GameObject inst = q.queueCharacterInstance[i];
                GameObject prefab = q.queueCharacter[i];
                if (!q.queueSlot[i] && inst == null && prefab == null) continue;
                parts.Add(i + ": slot " + q.queueSlot[i] + ", instance " + (inst != null ? inst.name : "none") + ", character " + (prefab != null ? prefab.name : "none"));
            }
            return string.Join("; ", parts.ToArray());
        }

        /// <summary>Name of the petitioner at the front of the queue (QueueManager slot 0 holds the front).</summary>
        public static string FirstPetitionerName()
        {
            var q = QueueManager.instance;
            if (q == null || q.queueCharacterInstance == null) return null;
            for (int i = 0; i < q.queueCharacterInstance.Length; i++)
            {
                if (q.queueSlot != null && i < q.queueSlot.Length && !q.queueSlot[i]) continue;
                GameObject inst = q.queueCharacterInstance[i];
                if (inst == null && q.queueCharacter != null && i < q.queueCharacter.Length && q.queueCharacter[i] != null)
                    inst = GameObject.Find(q.queueCharacter[i].name);
                if (inst == null) continue;
                var hs = inst.GetComponentInChildren<AC.Hotspot>();
                string name = hs != null ? Safe.Get("Hotspot.GetName", () => hs.GetName(Language), null) : null;
                return TextUtil.HasContent(name) ? TextUtil.Clean(name) : TextUtil.Humanize(inst.name);
            }
            return null;
        }

        /// <summary>The week can end when the "Next Turn" button shows (TurnAdvanceBtn: when QueueManager.queueCount is 0).</summary>
        public static string NextTurnLine()
        {
            var e = PlayerMenus.GetElementWithName("Resource Panel", "Next Turn");
            var m = PlayerMenus.GetMenuWithName("Resource Panel");
            if (e == null || m == null || !e.IsVisible || !m.IsOn()) return null;
            return Str.NextTurnReady;
        }

        public static string PlaceLine()
        {
            string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (string.IsNullOrEmpty(scene)) return null;
            // The castle's rooms by their names in the mod's language (scenes ThroneRoom, ThroneRoomEnding, CastleWallDay,
            // CastleWallIntro, CastleWallSiege, Gardens, Dungeon, BedChamber, CouncilChamber); other scenes by their name.
            string place = scene.StartsWith("ThroneRoom") ? Str.PlaceThroneRoom
                : scene.StartsWith("CastleWall") ? Str.PlaceCastleWall
                : scene.StartsWith("Gardens") ? Str.PlaceGardens
                : scene.StartsWith("Dungeon") ? Str.PlaceDungeon
                : scene.StartsWith("BedChamber") ? Str.PlaceBedChamber
                : scene.StartsWith("CouncilChamber") ? Str.PlaceCouncil
                : TextUtil.Humanize(scene);
            return string.Format(Str.Place, place);
        }

        // ---- Lords and agents ----

        public static int LordIndex(string name)
        {
            var lm = LordManager.instance;
            if (lm == null || string.IsNullOrEmpty(name)) return -1;
            string clean = name.Replace("(Clone)", "").Trim();
            for (int i = 0; i < LordManager.MAX_LORDS; i++)
                if (lm.lordName[i] == clean) return i;
            return -1;
        }

        public static string LordDisplayName(int i)
        {
            var lm = LordManager.instance;
            var tm = TranslationManager.instance;
            if (lm == null) return null;
            string n = lm.lordName[i];
            return tm != null ? tm.TranslateToAll(n, lm.lordNameID[i]) : n;
        }

        /// <summary>Everything the lords panel shows with colours and icons (LordButtonIcons.UpdateLordIcons).</summary>
        public static string LordState(int i)
        {
            var lm = LordManager.instance;
            if (lm == null || i < 0) return null;
            var parts = new System.Collections.Generic.List<string>();
            if (lm.isAllied[i]) parts.Add(Str.Allied);
            if (lm.isUpset[i]) parts.Add(Str.Upset);
            if (lm.isDead[i]) parts.Add(Str.Dead);
            if (lm.isInvited[i]) parts.Add(Str.Invited);
            if (lm.isAway[i]) parts.Add(Str.Away);
            if (lm.hasNews[i]) parts.Add(Str.HasNews);
            if (!lm.isMet[i]) parts.Add(Str.NotMet);
            parts.Add(Str.Gold + " " + lm.lordGold[i]);
            parts.Add(Str.Supplies + " " + lm.lordSupplies[i]);
            parts.Add(Str.Army + " " + lm.lordArmy[i]);
            if (!string.IsNullOrEmpty(lm.lordSpecial[i])) parts.Add(string.Format(Str.Special, lm.lordSpecial[i]));
            return TextUtil.Join(", ", parts);
        }

        public static int AgentIndex(string name)
        {
            var am = AgentManager.instance;
            if (am == null || string.IsNullOrEmpty(name)) return -1;
            for (int i = 0; i < AgentManager.MAX_AGENTS; i++)
                if (am.agentName[i] == name) return i;
            return -1;
        }

        public static string AgentTypeWord(AgentManager.AgentType t)
        {
            var tm = TranslationManager.instance;
            switch (t)
            {
                case AgentManager.AgentType.General: return tm != null ? tm.TranslateToAll(tm.typeGeneral, tm.typeGeneralID) : Str.General;
                case AgentManager.AgentType.Witch: return tm != null ? tm.TranslateToAll(tm.typeWitch, tm.typeWitchID) : Str.Witch;
                case AgentManager.AgentType.Hunter: return tm != null ? tm.TranslateToAll(tm.typeHunter, tm.typeHunterID) : Str.Hunter;
                case AgentManager.AgentType.Pigeon: return Str.Pigeon;
                default: return null;
            }
        }

        /// <summary>What the agents panel shows for one agent slot (AgentButtonIcons / AgentPanel.ViewAgent).</summary>
        public static string AgentState(int i)
        {
            var am = AgentManager.instance;
            var tm = TranslationManager.instance;
            if (am == null || i < 0) return null;
            string name = tm != null ? tm.TranslateToAll(am.agentName[i], am.agentNameID[i]) : am.agentName[i];
            var parts = new System.Collections.Generic.List<string>();
            parts.Add(name);
            parts.Add(AgentTypeWord(am.type[i]));
            if (!am.isHired[i]) parts.Add(Str.NotHired);
            else
            {
                parts.Add(Str.Hired);
                if (!am.isAvailable[i]) parts.Add(am.backIn[i] > 0 ? string.Format(Str.AwayWeeks, am.backIn[i]) : Str.Away);
                if (am.type[i] != AgentManager.AgentType.Pigeon) parts.Add(Str.Gold + " " + am.pay[i]);
            }
            return TextUtil.Join(", ", parts);
        }

        public static int LocationIndex(string name)
        {
            var lm = LocationManager.instance;
            if (lm == null || string.IsNullOrEmpty(name)) return -1;
            for (int i = 0; i < LocationManager.MAX_LOCATIONS; i++)
                if (lm.locationName[i] == name) return i;
            return -1;
        }

        /// <summary>Map location state shown by background graphics (LocationManager.UpdateLocationGraphic) and lord homes.</summary>
        public static string LocationState(string locationName)
        {
            var parts = new System.Collections.Generic.List<string>();
            int i = LocationIndex(locationName);
            var loc = LocationManager.instance;
            if (loc != null && i >= 0 && locationName != "Grevno")
                parts.Add(loc.isExplored[i] ? Str.Explored : Str.NotExplored);
            var lm = LordManager.instance;
            if (lm != null)
            {
                for (int l = 0; l < LordManager.MAX_LORDS; l++)
                {
                    if (lm.lordLocation[l] == locationName && !string.IsNullOrEmpty(locationName))
                    {
                        string state = lm.isAllied[l] ? Str.Allied : null;
                        parts.Add(TextUtil.Join(", ", string.Format(Str.LordHere, LordDisplayName(l)), state));
                    }
                }
            }
            return TextUtil.Join(", ", parts);
        }
    }
}
