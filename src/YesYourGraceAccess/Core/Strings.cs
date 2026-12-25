namespace YesYourGraceAccess.Core
{
    /// <summary>
    /// Every message the mod itself speaks, in English. Translations are in Lang/<code>.txt (Loc.Get), in the
    /// language the game is set to; a message missing from a translation is spoken in English.
    /// Game content (dialogue, menu texts, names) is never put here: it is always read from the game
    /// in the language the game is set to.
    /// </summary>
    internal static class Str
    {
        // Startup and general
        public static string Loaded { get { return Loc.Get("Loaded", "Yes, Your Grace Access version {0} loaded"); } }
        public static string SpeechFailedLog { get { return Loc.Get("SpeechFailedLog", "Speech could not be started: {0}. The mod will only write to the log."); } }
        public static string NothingSpoken { get { return Loc.Get("NothingSpoken", "Nothing has been spoken yet"); } }
        public static string HistoryStart { get { return Loc.Get("HistoryStart", "Start of history"); } }
        public static string HistoryEnd { get { return Loc.Get("HistoryEnd", "End of history"); } }
        public static string HistoryItem { get { return Loc.Get("HistoryItem", "{0} of {1}: {2}"); } }
        public static string DumpSaved { get { return Loc.Get("DumpSaved", "Dump saved"); } }
        public static string DumpFailed { get { return Loc.Get("DumpFailed", "Dump failed, see the log"); } }
        public static string VerboseOn { get { return Loc.Get("VerboseOn", "Verbose logging on"); } }
        public static string VerboseOff { get { return Loc.Get("VerboseOff", "Verbose logging off"); } }
        public static string ModPaused { get { return Loc.Get("ModPaused", "Accessibility keys off. Press Ctrl+Shift+F12 to turn them on again."); } }
        public static string ModResumed { get { return Loc.Get("ModResumed", "Accessibility keys on"); } }

        // Navigation
        public static string NoItems { get { return Loc.Get("NoItems", "No items"); } }
        public static string NothingHere { get { return Loc.Get("NothingHere", "Nothing to read here"); } }
        public static string ItemPosition { get { return Loc.Get("ItemPosition", "{0} of {1}"); } }
        public static string RegionAnnounce { get { return Loc.Get("RegionAnnounce", "{0}, {1} items"); } }
        public static string RegionAnnounceOne { get { return Loc.Get("RegionAnnounceOne", "{0}, 1 item"); } }
        public static string Unavailable { get { return Loc.Get("Unavailable", "unavailable"); } }
        public static string Checked { get { return Loc.Get("Checked", "checked"); } }
        public static string NotChecked { get { return Loc.Get("NotChecked", "not checked"); } }
        public static string ButtonRole { get { return Loc.Get("ButtonRole", "button"); } }
        public static string InventoryItemRole { get { return Loc.Get("InventoryItemRole", "inventory item"); } }
        public static string InventoryEmpty { get { return Loc.Get("InventoryEmpty", "The inventory is empty"); } }
        public static string InventoryNotShown { get { return Loc.Get("InventoryNotShown", "The inventory is not on screen now"); } }
        public static string InventoryAdded { get { return Loc.Get("InventoryAdded", "{0} added to your inventory"); } }
        public static string InventoryRemoved { get { return Loc.Get("InventoryRemoved", "{0} left your inventory"); } }
        public static string ToggleRole { get { return Loc.Get("ToggleRole", "check box"); } }
        public static string SliderRole { get { return Loc.Get("SliderRole", "slider"); } }
        public static string ListRole { get { return Loc.Get("ListRole", "list"); } }
        public static string EditRole { get { return Loc.Get("EditRole", "edit"); } }
        public static string EditEmpty { get { return Loc.Get("EditEmpty", "empty"); } }
        public static string Editing { get { return Loc.Get("Editing", "Editing. Type, then press Enter or Escape to finish."); } }
        public static string FirstItem { get { return Loc.Get("FirstItem", "Top"); } }
        public static string LastItem { get { return Loc.Get("LastItem", "Bottom"); } }
        public static string NotNow { get { return Loc.Get("NotNow", "Not possible right now"); } }
        public static string CannotChange { get { return Loc.Get("CannotChange", "This item cannot be changed with left and right"); } }
        public static string UseLeftRight { get { return Loc.Get("UseLeftRight", "Use left and right arrows to change"); } }
        public static string NoTooltip { get { return Loc.Get("NoTooltip", "No details"); } }
        public static string NoOtherRegion { get { return Loc.Get("NoOtherRegion", "No other area"); } }
        public static string RoomRegion { get { return Loc.Get("RoomRegion", "Room"); } }
        public static string NoHotspots { get { return Loc.Get("NoHotspots", "Nobody and nothing to interact with here"); } }
        public static string Walking { get { return Loc.Get("Walking", "Using {0}"); } }
        public static string TalkingTo { get { return Loc.Get("TalkingTo", "Talking to {0}"); } }
        public static string UsingItemOn { get { return Loc.Get("UsingItemOn", "Using {0} on {1}"); } }
        public static string ItemInHand { get { return Loc.Get("ItemInHand", "{0} in hand. Go to a person or object in the room and press Enter to use it there. Enter on {0} again puts it back"); } }
        public static string ItemPutBack { get { return Loc.Get("ItemPutBack", "{0} put back"); } }
        public static string InHand { get { return Loc.Get("InHand", "in hand"); } }
        public static string EnterUsesItem { get { return Loc.Get("EnterUsesItem", "Enter uses {0}"); } }
        public static string Examining { get { return Loc.Get("Examining", "Looking at {0}"); } }
        public static string ExamineNotAvailable { get { return Loc.Get("ExamineNotAvailable", "Nothing to look at"); } }
        public static string NewItems { get { return Loc.Get("NewItems", "{0} new"); } }
        public static string Selected { get { return Loc.Get("Selected", "selected"); } }
        public static string NewEntry { get { return Loc.Get("NewEntry", "new"); } }

        // Dialogue
        public static string Narrator { get { return Loc.Get("Narrator", "Narrator"); } }
        public static string Choices { get { return Loc.Get("Choices", "Choices"); } }
        public static string ChoiceCount { get { return Loc.Get("ChoiceCount", "{0} choices"); } }
        public static string TimerLeft { get { return Loc.Get("TimerLeft", "Time to choose: {0} seconds left"); } }
        public static string TimedChoiceStopped { get { return Loc.Get("TimedChoiceStopped", "Timed choice of {0} seconds, timer stopped by the mod: take your time."); } }
        public static string TimedChoiceDefault { get { return Loc.Get("TimedChoiceDefault", "If time ran out, the game would pick: {0}"); } }
        public static string TimedChoicesWait { get { return Loc.Get("TimedChoicesWait", "Timed choices wait for you"); } }
        public static string TimedChoicesGameTimer { get { return Loc.Get("TimedChoicesGameTimer", "Timed choices use the game's timer, from the next timed choice"); } }
        public static string NoDialogue { get { return Loc.Get("NoDialogue", "No dialogue yet"); } }
        public static string SpeakerSays { get { return Loc.Get("SpeakerSays", "{0}: {1}"); } }

        // Resources and status (the game shows these values only as icons)
        public static string Gold { get { return Loc.Get("Gold", "Gold"); } }
        public static string Supplies { get { return Loc.Get("Supplies", "Supplies"); } }
        public static string Army { get { return Loc.Get("Army", "Army"); } }
        public static string Happiness { get { return Loc.Get("Happiness", "Happiness"); } }
        public static string Generals { get { return Loc.Get("Generals", "Generals"); } }
        public static string Witches { get { return Loc.Get("Witches", "Witches"); } }
        public static string Hunters { get { return Loc.Get("Hunters", "Hunters"); } }
        public static string Pigeons { get { return Loc.Get("Pigeons", "Pigeons"); } }
        public static string General { get { return Loc.Get("General", "General"); } }
        public static string Witch { get { return Loc.Get("Witch", "Witch"); } }
        public static string Hunter { get { return Loc.Get("Hunter", "Hunter"); } }
        public static string Pigeon { get { return Loc.Get("Pigeon", "Pigeon"); } }
        public static string Quest { get { return Loc.Get("Quest", "Entry"); } }
        public static string Week { get { return Loc.Get("Week", "Week {0}"); } }
        public static string Petitioners { get { return Loc.Get("Petitioners", "{0} petitioners waiting"); } }
        public static string OnePetitioner { get { return Loc.Get("OnePetitioner", "1 petitioner waiting"); } }
        public static string NoPetitioners { get { return Loc.Get("NoPetitioners", "No petitioners waiting"); } }
        public static string NextTurnReady { get { return Loc.Get("NextTurnReady", "The week can end: the Next Turn button is on the resource panel"); } }
        public static string Place { get { return Loc.Get("Place", "Place: {0}"); } }
        public static string AvailableOfHired { get { return Loc.Get("AvailableOfHired", "{0} available"); } }
        public static string ResourceChange { get { return Loc.Get("ResourceChange", "{0} {1}"); } }
        public static string StatusUnavailable { get { return Loc.Get("StatusUnavailable", "Status is not available yet"); } }
        public static string ValueWithWord { get { return Loc.Get("ValueWithWord", "{0} {1}"); } }
        public static string Total { get { return Loc.Get("Total", "total"); } }
        public static string ArmyGoal { get { return Loc.Get("ArmyGoal", "Army goal"); } }
        public static string UpkeepCost { get { return Loc.Get("UpkeepCost", "Upkeep cost in supplies"); } }
        public static string SuppliesSaved { get { return Loc.Get("SuppliesSaved", "Supplies saved"); } }
        public static string SaveSuppliesAdd { get { return Loc.Get("SaveSuppliesAdd", "Save {0} supplies"); } }
        public static string SaveSuppliesMinus { get { return Loc.Get("SaveSuppliesMinus", "Take back {0} saved supplies"); } }
        public static string SuppliesSavedOf { get { return Loc.Get("SuppliesSavedOf", "saved {0} of {1}"); } }

        // Lords, agents, map
        public static string Allied { get { return Loc.Get("Allied", "allied"); } }
        public static string Upset { get { return Loc.Get("Upset", "upset"); } }
        public static string Dead { get { return Loc.Get("Dead", "dead"); } }
        public static string Invited { get { return Loc.Get("Invited", "invited"); } }
        public static string Away { get { return Loc.Get("Away", "away"); } }
        public static string HasNews { get { return Loc.Get("HasNews", "has news"); } }
        public static string Special { get { return Loc.Get("Special", "special: {0}"); } }
        public static string NotMet { get { return Loc.Get("NotMet", "not met yet"); } }
        public static string Hired { get { return Loc.Get("Hired", "hired"); } }
        public static string NotHired { get { return Loc.Get("NotHired", "not hired"); } }
        public static string AwayWeeks { get { return Loc.Get("AwayWeeks", "away, back in {0} weeks"); } }
        public static string Explored { get { return Loc.Get("Explored", "explored"); } }
        public static string NotExplored { get { return Loc.Get("NotExplored", "not explored"); } }
        public static string LordHere { get { return Loc.Get("LordHere", "home of {0}"); } }
        public static string Paid { get { return Loc.Get("Paid", "paid"); } }
        public static string NotPaid { get { return Loc.Get("NotPaid", "not paid"); } }
        public static string Bought { get { return Loc.Get("Bought", "bought"); } }
        public static string Cost { get { return Loc.Get("Cost", "cost {0}"); } }

        // Information key
        public static string EvidencePhial { get { return Loc.Get("EvidencePhial", "Phial"); } }
        public static string EvidenceTooth { get { return Loc.Get("EvidenceTooth", "Tooth"); } }
        public static string EvidenceLetter { get { return Loc.Get("EvidenceLetter", "Letter"); } }
        public static string EvidenceExpert { get { return Loc.Get("EvidenceExpert", "expert"); } }
        public static string EvidenceSuspects { get { return Loc.Get("EvidenceSuspects", "suspects"); } }
        public static string EvidenceFound { get { return Loc.Get("EvidenceFound", "clue found"); } }
        public static string EvidenceNotFound { get { return Loc.Get("EvidenceNotFound", "not found yet"); } }

        public static string NoCharacter { get { return Loc.Get("NoCharacter", "No character to describe"); } }
        public static string Talking { get { return Loc.Get("Talking", "Talking to {0}"); } }
        public static string PetitionerFirst { get { return Loc.Get("PetitionerFirst", "petitioner, first in line"); } }
        public static string PetitionerInLine { get { return Loc.Get("PetitionerInLine", "petitioner, number {0} in line"); } }
        public static string TalkingWithYou { get { return Loc.Get("TalkingWithYou", "talking with you"); } }
        public static string SitToCall { get { return Loc.Get("SitToCall", "sit on the throne to call them forward"); } }
        public static string ThroneSitting { get { return Loc.Get("ThroneSitting", "you are sitting on it, use it to stand up"); } }
        public static string ThroneStanding { get { return Loc.Get("ThroneStanding", "use it to sit down and receive petitioners"); } }
        public static string HasAdvice { get { return Loc.Get("HasAdvice", "has advice for you"); } }
        public static string ImportantMatter { get { return Loc.Get("ImportantMatter", "important matter"); } }
        public static string OptionalTalk { get { return Loc.Get("OptionalTalk", "optional conversation"); } }
        public static string YouAreHere { get { return Loc.Get("YouAreHere", "you are here"); } }

        // Room exits (AC triggers at the edges of a room; walking into one opens the castle map)
        public static string NowSitting { get { return Loc.Get("NowSitting", "You sit on the throne"); } }
        public static string NowStanding { get { return Loc.Get("NowStanding", "You stand up from the throne"); } }
        public static string NowWearingCrown { get { return Loc.Get("NowWearingCrown", "You are wearing the crown"); } }
        public static string NowNoCrown { get { return Loc.Get("NowNoCrown", "You took off the crown"); } }
        public static string ExitLeft { get { return Loc.Get("ExitLeft", "Exit to the left"); } }
        public static string ExitRight { get { return Loc.Get("ExitRight", "Exit to the right"); } }
        public static string ExitTop { get { return Loc.Get("ExitTop", "top"); } }
        public static string ExitBottom { get { return Loc.Get("ExitBottom", "bottom"); } }
        public static string ExitOpensMap { get { return Loc.Get("ExitOpensMap", "walk there to open the castle map"); } }
        public static string WalkingToExit { get { return Loc.Get("WalkingToExit", "Walking to the {0}"); } }
        public static string CannotWalkSitting { get { return Loc.Get("CannotWalkSitting", "You are sitting on the throne. Use the Throne to stand up first."); } }
        public static string CannotWalkNow { get { return Loc.Get("CannotWalkNow", "The king cannot walk right now."); } }

        // Resource panel
        public static string NextTurnInactive { get { return Loc.Get("NextTurnInactive", "Next Turn, not available while petitioners are waiting"); } }
        public static string ShiftLeft { get { return Loc.Get("ShiftLeft", "Previous inventory items"); } }
        public static string ShiftRight { get { return Loc.Get("ShiftRight", "Next inventory items"); } }

        // What to do now (Q). Facts come from the game's own checks: NextTurnButton, CheckMainDialogues,
        // CheckOptionalDialogues, InitMainCharacter, Trigger2D Left/Right (see docs/GAME_NOTES.md).
        public static string TodoPetitioners { get { return Loc.Get("TodoPetitioners", "{0} in the Throne Room"); } }
        public static string TodoFirstInLine { get { return Loc.Get("TodoFirstInLine", "first in line: {0}"); } }
        public static string TodoSit { get { return Loc.Get("TodoSit", "Sit on the throne to call them forward"); } }
        public static string TodoLetter { get { return Loc.Get("TodoLetter", "A pigeon has brought a letter to the Throne Room"); } }
        public static string TodoMustSee { get { return Loc.Get("TodoMustSee", "Before the week can end, see: {0}"); } }
        public static string TodoOptional { get { return Loc.Get("TodoOptional", "Optional conversations: {0}"); } }
        public static string TodoAdvice { get { return Loc.Get("TodoAdvice", "Audry has advice for you in the Throne Room"); } }
        public static string TodoNextTurn { get { return Loc.Get("TodoNextTurn", "Nothing else is required that the mod knows of: the Next Turn button on the resource panel ends the week"); } }
        public static string TodoHideAndSeek { get { return Loc.Get("TodoHideAndSeek", "Hide and seek: your daughters Lorsulia, Asalia and Cedani hide in the Gardens, {0} of 3 found. Use each of them in the room list. Do not end the week before all three are found: then Audry takes you to the Throne Room, where the Archives and Agents buttons are added to the resource panel"); } }
        public static string TodoNoCrown { get { return Loc.Get("TodoNoCrown", "You are not wearing the crown, and you need it to leave the room. It lies in the room: while standing, press Enter on the crown in the room list to pick it up"); } }
        public static string TodoCrownInInventory { get { return Loc.Get("TodoCrownInInventory", "You are not wearing the crown, and you need it to leave the room. It is in your inventory: press V to go there, press Enter on the crown, then choose to wear it"); } }
        public static string CloseCastleMap { get { return Loc.Get("CloseCastleMap", "Close the castle map"); } }
        public static string ContinueButton { get { return Loc.Get("ContinueButton", "Continue"); } }

        // Dialogue review
        public static string NoDialogueYet { get { return Loc.Get("NoDialogueYet", "No dialogue yet"); } }
        public static string FirstLine { get { return Loc.Get("FirstLine", "First line"); } }
        public static string LastLine { get { return Loc.Get("LastLine", "Last line"); } }
        public static string FirstWord { get { return Loc.Get("FirstWord", "First word"); } }
        public static string LastWord { get { return Loc.Get("LastWord", "Last word"); } }
        public static string ArchivesWhere { get { return Loc.Get("ArchivesWhere", "Press A to read it in the Archives"); } }
        public static string ArchivesNotNow { get { return Loc.Get("ArchivesNotNow", "The Archives can be opened when the resource panel is on screen and nothing is playing"); } }
        public static string ArchivesAlreadyOpen { get { return Loc.Get("ArchivesAlreadyOpen", "Archives already open"); } }
        public static string PanelMap { get { return Loc.Get("PanelMap", "Map"); } }
        public static string PanelAllies { get { return Loc.Get("PanelAllies", "Allies"); } }
        public static string PanelAgents { get { return Loc.Get("PanelAgents", "Agents"); } }
        public static string PanelOptions { get { return Loc.Get("PanelOptions", "Options"); } }
        public static string PanelAlreadyOpen { get { return Loc.Get("PanelAlreadyOpen", "{0} already open"); } }
        public static string PanelNotNow { get { return Loc.Get("PanelNotNow", "{0} can be opened when the resource panel is on screen and nothing is playing"); } }
        public static string PanelNotYet { get { return Loc.Get("PanelNotYet", "{0}: the game has not added this button to the resource panel yet"); } }
        public static string NextWeekConfirm { get { return Loc.Get("NextWeekConfirm", "End the week? Press N again to confirm"); } }
        public static string NextWeekNotNow { get { return Loc.Get("NextWeekNotNow", "The week cannot be ended now: the Next Turn button is not on screen. Press Q to hear what to do"); } }
        public static string CastleMapAlreadyOpen { get { return Loc.Get("CastleMapAlreadyOpen", "Castle map already open"); } }
        public static string NoExitHere { get { return Loc.Get("NoExitHere", "No exit to the castle map in this room"); } }
        public static string StandingThenExit { get { return Loc.Get("StandingThenExit", "Standing up, then walking to the exit"); } }
        public static string ExitAfterStanding { get { return Loc.Get("ExitAfterStanding", "Walking to the exit once the king is up"); } }
        public static string NoPetitionerHere { get { return Loc.Get("NoPetitionerHere", "No petitioner in this room"); } }
        public static string NoThroneHere { get { return Loc.Get("NoThroneHere", "No throne in this room"); } }
        public static string NoDoorHere { get { return Loc.Get("NoDoorHere", "No door in this room"); } }
        public static string SectionRole { get { return Loc.Get("SectionRole", "section"); } }
        public static string EntryEmpty { get { return Loc.Get("EntryEmpty", "No text for this entry"); } }
        public static string SectionOpen { get { return Loc.Get("SectionOpen", "open"); } }
        public static string SectionClosed { get { return Loc.Get("SectionClosed", "closed"); } }
        public static string CloseArchives { get { return Loc.Get("CloseArchives", "Close the Archives"); } }
        public static string MapUnknown { get { return Loc.Get("MapUnknown", "not explored yet"); } }
        public static string MapNoEntry { get { return Loc.Get("MapNoEntry", "This place has no Archives entry"); } }
        public static string MapEntryNotHere { get { return Loc.Get("MapEntryNotHere", "Go to a place on the map first"); } }
        public static string MapExploreNext { get { return Loc.Get("MapExploreNext", "the Explore button follows"); } }
        public static string MapInviteNext { get { return Loc.Get("MapInviteNext", "the Invite button follows"); } }
        public static string MapExploreButton { get { return Loc.Get("MapExploreButton", "Explore: send an agent here"); } }
        public static string MapInviteButton { get { return Loc.Get("MapInviteButton", "Invite this lord"); } }
        public static string TodoSendGeneral { get { return Loc.Get("TodoSendGeneral", "A General is free: the week only ends after you send him. Open the Map on the resource panel, select a Radovian post, then the Explore button, then General, then Confirm"); } }
        public static string TextOnly { get { return Loc.Get("TextOnly", "Text, nothing to press"); } }
        public static string ArchivesButtonMissing { get { return Loc.Get("ArchivesButtonMissing", "The Archives button is not on the resource panel in this game: the game adds it in the Throne Room scene that follows the hide and seek in the Gardens, which was skipped. Opening the Archives anyway"); } }

        // What the game waits for (Q)
        public static string SitPaused { get { return Loc.Get("SitPaused", "The game is paused; its menu is open"); } }
        public static string SitChoose { get { return Loc.Get("SitChoose", "The game waits for you to choose an answer in the Conversation area"); } }
        public static string SitHeldLine { get { return Loc.Get("SitHeldLine", "The game waits for you to press Enter after this line: {0}"); } }
        public static string SitSpeaking { get { return Loc.Get("SitSpeaking", "Someone is speaking; the game continues by itself"); } }
        public static string SitBusy { get { return Loc.Get("SitBusy", "A scene is playing and the game continues by itself. Right now: {0}"); } }
        public static string SitCutscene { get { return Loc.Get("SitCutscene", "A scene is playing; wait a moment"); } }
        public static string SitNoClicks { get { return Loc.Get("SitNoClicks", "The game has turned off clicking on people and objects for now"); } }
        public static string SitTip { get { return Loc.Get("SitTip", "Tip on screen: {0}"); } }
        public static string SitAreas { get { return Loc.Get("SitAreas", "Other areas with buttons: {0}. Tab moves between areas"); } }
        public static string PressEnterToContinue { get { return Loc.Get("PressEnterToContinue", "Press Enter to continue"); } }
        public static string StepSpeech { get { return Loc.Get("StepSpeech", "a line"); } }
        public static string StepPause { get { return Loc.Get("StepPause", "a short pause"); } }
        public static string StepWalk { get { return Loc.Get("StepWalk", "someone is walking"); } }
        public static string StepAnimation { get { return Loc.Get("StepAnimation", "an animation"); } }
        public static string StepCamera { get { return Loc.Get("StepCamera", "a camera move or fade"); } }
        public static string StepConversation { get { return Loc.Get("StepConversation", "a conversation"); } }
        public static string StepScene { get { return Loc.Get("StepScene", "changing place"); } }
        public static string StepMenu { get { return Loc.Get("StepMenu", "a screen opening or closing"); } }
        public static string StepOther { get { return Loc.Get("StepOther", "a step called {0}"); } }
        public static string TodoSitting { get { return Loc.Get("TodoSitting", "You are sitting on the throne"); } }
        public static string TodoStanding { get { return Loc.Get("TodoStanding", "You are standing"); } }
        public static string TodoNothing { get { return Loc.Get("TodoNothing", "Nothing to do right now"); } }
        public static string PersonAt { get { return Loc.Get("PersonAt", "{0} in the {1}"); } }
        public static string NameAurelea { get { return Loc.Get("NameAurelea", "Aurelea"); } }
        public static string NameLorsulia { get { return Loc.Get("NameLorsulia", "Lorsulia"); } }
        public static string NameAsalia { get { return Loc.Get("NameAsalia", "Asalia"); } }
        public static string NameCedani { get { return Loc.Get("NameCedani", "Cedani"); } }
        public static string NameAdvisor { get { return Loc.Get("NameAdvisor", "Audry"); } }
        public static string PlaceBedChamber { get { return Loc.Get("PlaceBedChamber", "Bedchamber"); } }
        public static string PlaceCastleWall { get { return Loc.Get("PlaceCastleWall", "Castle Wall"); } }
        public static string PlaceGardens { get { return Loc.Get("PlaceGardens", "Gardens"); } }
        public static string PlaceCouncil { get { return Loc.Get("PlaceCouncil", "Council Chamber"); } }
        public static string PlaceDungeon { get { return Loc.Get("PlaceDungeon", "Dungeon"); } }
        public static string PlaceThroneRoom { get { return Loc.Get("PlaceThroneRoom", "Throne Room"); } }
        public static string DungeonVisit { get { return Loc.Get("DungeonVisit", "someone in the Dungeon"); } }


        // Area names: the game's menus and panels (the game does not translate their internal titles).
        public static string AreaPause { get { return Loc.Get("AreaPause", "Pause"); } }
        public static string AreaOptions { get { return Loc.Get("AreaOptions", "Options"); } }
        public static string AreaGameOptions { get { return Loc.Get("AreaGameOptions", "Game Options"); } }
        public static string AreaSave { get { return Loc.Get("AreaSave", "Save"); } }
        public static string AreaLoad { get { return Loc.Get("AreaLoad", "Load"); } }
        public static string AreaProfiles { get { return Loc.Get("AreaProfiles", "Profiles"); } }
        public static string AreaConversation { get { return Loc.Get("AreaConversation", "Conversation"); } }
        public static string AreaSubtitles { get { return Loc.Get("AreaSubtitles", "Subtitles"); } }
        public static string AreaResourcePanel { get { return Loc.Get("AreaResourcePanel", "Resource Panel"); } }
        public static string AreaCastleMap { get { return Loc.Get("AreaCastleMap", "Castle Map"); } }
        public static string AreaHotspot { get { return Loc.Get("AreaHotspot", "Hotspot"); } }
        public static string AreaMap { get { return Loc.Get("AreaMap", "Map"); } }
        public static string AreaMonthlyIncome { get { return Loc.Get("AreaMonthlyIncome", "Monthly Income"); } }
        public static string AreaLetter { get { return Loc.Get("AreaLetter", "Letter"); } }
        public static string AreaQuestLog { get { return Loc.Get("AreaQuestLog", "Quest Log"); } }
        public static string AreaCaptionsScreen { get { return Loc.Get("AreaCaptionsScreen", "Captions Screen"); } }
        public static string AreaCinematicMode { get { return Loc.Get("AreaCinematicMode", "Cinematic Mode"); } }
        public static string AreaLordPanel { get { return Loc.Get("AreaLordPanel", "Lord Panel"); } }
        public static string AreaAgentPanel { get { return Loc.Get("AreaAgentPanel", "Agent Panel"); } }
        public static string AreaTextPrompt { get { return Loc.Get("AreaTextPrompt", "Text Prompt"); } }
        public static string AreaMainMenu { get { return Loc.Get("AreaMainMenu", "Main Menu"); } }
        public static string AreaConfirmNewGame { get { return Loc.Get("AreaConfirmNewGame", "Confirm New Game"); } }
        public static string AreaDebugMenu { get { return Loc.Get("AreaDebugMenu", "Debug Menu"); } }
        public static string AreaPreferences { get { return Loc.Get("AreaPreferences", "Preferences"); } }
        public static string AreaBattleGUI { get { return Loc.Get("AreaBattleGUI", "Battle GUI"); } }
        public static string AreaEndSlides { get { return Loc.Get("AreaEndSlides", "End Slides"); } }
        public static string AreaNotificationPanel { get { return Loc.Get("AreaNotificationPanel", "Notification Panel"); } }
        public static string AreaTasksPanel { get { return Loc.Get("AreaTasksPanel", "Tasks Panel"); } }
        public static string AreaSplashScreens { get { return Loc.Get("AreaSplashScreens", "Splash Screens"); } }
        public static string AreaTutorialBox { get { return Loc.Get("AreaTutorialBox", "Tutorial Box"); } }
        public static string AreaTutorialControls { get { return Loc.Get("AreaTutorialControls", "Tutorial Controls"); } }
        public static string AreaWeeklyIncome { get { return Loc.Get("AreaWeeklyIncome", "Weekly Income"); } }
        public static string AreaGameOverScreen { get { return Loc.Get("AreaGameOverScreen", "Game Over Screen"); } }
        public static string AreaCredits { get { return Loc.Get("AreaCredits", "Credits"); } }
        public static string AreaEvidenceTable { get { return Loc.Get("AreaEvidenceTable", "Evidence Table"); } }
        public static string AreaSiegeProgress { get { return Loc.Get("AreaSiegeProgress", "Siege Progress"); } }
        public static string AreaIntroMessage { get { return Loc.Get("AreaIntroMessage", "Intro Message"); } }

        /// <summary>The spoken name of a menu or panel, from its internal title (already humanized).</summary>
        public static string AreaName(string title)
        {
            switch (title)
            {
                case "Pause": return AreaPause;
                case "Options": return AreaOptions;
                case "Game Options": return AreaGameOptions;
                case "Save": return AreaSave;
                case "Load": return AreaLoad;
                case "Profiles": return AreaProfiles;
                case "Conversation": return AreaConversation;
                case "Subtitles": return AreaSubtitles;
                case "Resource Panel": return AreaResourcePanel;
                case "Castle Map": return AreaCastleMap;
                case "Hotspot": return AreaHotspot;
                case "Map": return AreaMap;
                case "Monthly Income": return AreaMonthlyIncome;
                case "Letter": return AreaLetter;
                case "Quest Log": return AreaQuestLog;
                case "Captions Screen": return AreaCaptionsScreen;
                case "Cinematic Mode": return AreaCinematicMode;
                case "Lord Panel": return AreaLordPanel;
                case "Agent Panel": return AreaAgentPanel;
                case "Text Prompt": return AreaTextPrompt;
                case "Main Menu": return AreaMainMenu;
                case "Confirm New Game": return AreaConfirmNewGame;
                case "Debug Menu": return AreaDebugMenu;
                case "Preferences": return AreaPreferences;
                case "Battle GUI": return AreaBattleGUI;
                case "End Slides": return AreaEndSlides;
                case "Notification Panel": return AreaNotificationPanel;
                case "Tasks Panel": return AreaTasksPanel;
                case "Splash Screens": return AreaSplashScreens;
                case "Tutorial Box": return AreaTutorialBox;
                case "Tutorial Controls": return AreaTutorialControls;
                case "Weekly Income": return AreaWeeklyIncome;
                case "Game Over Screen": return AreaGameOverScreen;
                case "Credits": return AreaCredits;
                case "Evidence Table": return AreaEvidenceTable;
                case "Siege Progress": return AreaSiegeProgress;
                case "Intro Message": return AreaIntroMessage;
                default: return title;
            }
        }

        // Help
        public static string HelpCommon { get { return Loc.Get("HelpCommon", "Up and down arrows: move. Home and End: first and last. Enter: activate. Left and right: change a value. " +
            "Tab and Shift Tab: next or previous area. R: repeat. Control R: read everything here. T: details. " +
            "I: character information. S: status. Q: what to do now. V: inventory. A: Archives. M: map. L: allies. G: agents. O: options. " +
            "N twice: end the week. C: walk to an exit for the castle map. P: first petitioner. K: throne. D: door. E on a map place: its Archives entry. Alt G, Alt S or Alt U, Alt A, Alt H, Alt E, Alt W: gold, supplies, army, happiness, agents, week. " +
            "Control Shift up and down: speech history. Escape is handled by the game."); } }
        public static string HelpRoom { get { return Loc.Get("HelpRoom", "You are in the room. Up and down choose a person, object or exit, Enter goes to it and interacts, Shift Enter looks at it. " +
            "In the Throne Room the king sits on the throne to call petitioners; use the Throne to stand up and walk to an exit."); } }
        public static string HelpDialogue { get { return Loc.Get("HelpDialogue", "Dialogue lines are read automatically. Enter skips to the next line when the game allows it. Space is the game's fast forward key."); } }
        public static string HelpChoices { get { return Loc.Get("HelpChoices", "Choose an answer with up and down and press Enter."); } }
    }
}
