namespace YesYourGraceAccess.Core
{
    /// <summary>
    /// Every message the mod itself speaks, in one place so it can be translated later.
    /// Game content (dialogue, menu texts, names) is never put here: it is always read from the game
    /// in the language the game is set to.
    /// </summary>
    internal static class Str
    {
        // Startup and general
        public const string Loaded = "Yes, Your Grace Access version {0} loaded";
        public const string SpeechFailedLog = "Speech could not be started: {0}. The mod will only write to the log.";
        public const string NothingSpoken = "Nothing has been spoken yet";
        public const string HistoryStart = "Start of history";
        public const string HistoryEnd = "End of history";
        public const string HistoryItem = "{0} of {1}: {2}";
        public const string DumpSaved = "Dump saved";
        public const string DumpFailed = "Dump failed, see the log";
        public const string VerboseOn = "Verbose logging on";
        public const string VerboseOff = "Verbose logging off";
        public const string ModPaused = "Accessibility keys off. Press Ctrl+Shift+F12 to turn them on again.";
        public const string ModResumed = "Accessibility keys on";

        // Navigation
        public const string NoItems = "No items";
        public const string NothingHere = "Nothing to read here";
        public const string ItemPosition = "{0} of {1}";
        public const string RegionAnnounce = "{0}, {1} items";
        public const string RegionAnnounceOne = "{0}, 1 item";
        public const string Unavailable = "unavailable";
        public const string Checked = "checked";
        public const string NotChecked = "not checked";
        public const string ButtonRole = "button";
        public const string InventoryItemRole = "inventory item";
        public const string InventoryEmpty = "The inventory is empty";
        public const string InventoryNotShown = "The inventory is not on screen now";
        public const string InventoryAdded = "{0} added to your inventory";
        public const string InventoryRemoved = "{0} left your inventory";
        public const string ToggleRole = "check box";
        public const string SliderRole = "slider";
        public const string ListRole = "list";
        public const string EditRole = "edit";
        public const string EditEmpty = "empty";
        public const string Editing = "Editing. Type, then press Enter or Escape to finish.";
        public const string FirstItem = "Top";
        public const string LastItem = "Bottom";
        public const string NotNow = "Not possible right now";
        public const string CannotChange = "This item cannot be changed with left and right";
        public const string UseLeftRight = "Use left and right arrows to change";
        public const string NoTooltip = "No details";
        public const string NoOtherRegion = "No other area";
        public const string RoomRegion = "Room";
        public const string NoHotspots = "Nobody and nothing to interact with here";
        public const string Walking = "Using {0}";
        public const string TalkingTo = "Talking to {0}";
        public const string UsingItemOn = "Using {0} on {1}";
        public const string ItemInHand = "{0} in hand. Go to a person or object in the room and press Enter to use it there. Enter on {0} again puts it back";
        public const string ItemPutBack = "{0} put back";
        public const string InHand = "in hand";
        public const string EnterUsesItem = "Enter uses {0}";
        public const string Examining = "Looking at {0}";
        public const string ExamineNotAvailable = "Nothing to look at";
        public const string NewItems = "{0} new";
        public const string Selected = "selected";
        public const string NewEntry = "new";

        // Dialogue
        public const string Narrator = "Narrator";
        public const string Choices = "Choices";
        public const string ChoiceCount = "{0} choices";
        public const string TimerLeft = "Time to choose: {0} seconds left";
        public const string TimedChoiceStopped = "Timed choice of {0} seconds, timer stopped by the mod: take your time.";
        public const string TimedChoiceDefault = "If time ran out, the game would pick: {0}";
        public const string TimedChoicesWait = "Timed choices wait for you";
        public const string TimedChoicesGameTimer = "Timed choices use the game's timer, from the next timed choice";
        public const string NoDialogue = "No dialogue yet";
        public const string SpeakerSays = "{0}: {1}";

        // Resources and status (the game shows these values only as icons)
        public const string Gold = "Gold";
        public const string Supplies = "Supplies";
        public const string Army = "Army";
        public const string Happiness = "Happiness";
        public const string Generals = "Generals";
        public const string Witches = "Witches";
        public const string Hunters = "Hunters";
        public const string Pigeons = "Pigeons";
        public const string General = "General";
        public const string Witch = "Witch";
        public const string Hunter = "Hunter";
        public const string Pigeon = "Pigeon";
        public const string Quest = "Entry";
        public const string Week = "Week {0}";
        public const string Petitioners = "{0} petitioners waiting";
        public const string OnePetitioner = "1 petitioner waiting";
        public const string NoPetitioners = "No petitioners waiting";
        public const string NextTurnReady = "The week can end: the Next Turn button is on the resource panel";
        public const string Place = "Place: {0}";
        public const string AvailableOfHired = "{0} available";
        public const string ResourceChange = "{0} {1}";
        public const string StatusUnavailable = "Status is not available yet";
        public const string ValueWithWord = "{0} {1}";
        public const string Total = "total";
        public const string ArmyGoal = "Army goal";
        public const string UpkeepCost = "Upkeep cost in supplies";
        public const string SuppliesSaved = "Supplies saved";
        public const string SaveSuppliesAdd = "Save {0} supplies";
        public const string SaveSuppliesMinus = "Take back {0} saved supplies";
        public const string SuppliesSavedOf = "saved {0} of {1}";

        // Lords, agents, map
        public const string Allied = "allied";
        public const string Upset = "upset";
        public const string Dead = "dead";
        public const string Invited = "invited";
        public const string Away = "away";
        public const string HasNews = "has news";
        public const string Special = "special: {0}";
        public const string NotMet = "not met yet";
        public const string Hired = "hired";
        public const string NotHired = "not hired";
        public const string AwayWeeks = "away, back in {0} weeks";
        public const string Explored = "explored";
        public const string NotExplored = "not explored";
        public const string LordHere = "home of {0}";
        public const string Paid = "paid";
        public const string NotPaid = "not paid";
        public const string Bought = "bought";
        public const string Cost = "cost {0}";

        // Information key
        public const string EvidencePhial = "Phial";
        public const string EvidenceTooth = "Tooth";
        public const string EvidenceLetter = "Letter";
        public const string EvidenceExpert = "expert";
        public const string EvidenceSuspects = "suspects";
        public const string EvidenceFound = "clue found";
        public const string EvidenceNotFound = "not found yet";

        public const string NoCharacter = "No character to describe";
        public const string Talking = "Talking to {0}";
        public const string PetitionerFirst = "petitioner, first in line";
        public const string PetitionerInLine = "petitioner, number {0} in line";
        public const string TalkingWithYou = "talking with you";
        public const string SitToCall = "sit on the throne to call them forward";
        public const string ThroneSitting = "you are sitting on it, use it to stand up";
        public const string ThroneStanding = "use it to sit down and receive petitioners";
        public const string HasAdvice = "has advice for you";
        public const string ImportantMatter = "important matter";
        public const string OptionalTalk = "optional conversation";
        public const string YouAreHere = "you are here";

        // Room exits (AC triggers at the edges of a room; walking into one opens the castle map)
        public const string NowSitting = "You sit on the throne";
        public const string NowStanding = "You stand up from the throne";
        public const string NowWearingCrown = "You are wearing the crown";
        public const string NowNoCrown = "You took off the crown";
        public const string ExitLeft = "Exit to the left";
        public const string ExitRight = "Exit to the right";
        public const string ExitTop = "top";
        public const string ExitBottom = "bottom";
        public const string ExitOpensMap = "walk there to open the castle map";
        public const string WalkingToExit = "Walking to the {0}";
        public const string CannotWalkSitting = "You are sitting on the throne. Use the Throne to stand up first.";
        public const string CannotWalkNow = "The king cannot walk right now.";

        // Resource panel
        public const string NextTurnInactive = "Next Turn, not available while petitioners are waiting";
        public const string ShiftLeft = "Previous inventory items";
        public const string ShiftRight = "Next inventory items";

        // What to do now (Q). Facts come from the game's own checks: NextTurnButton, CheckMainDialogues,
        // CheckOptionalDialogues, InitMainCharacter, Trigger2D Left/Right (see docs/GAME_NOTES.md).
        public const string TodoPetitioners = "{0} in the Throne Room";
        public const string TodoFirstInLine = "first in line: {0}";
        public const string TodoSit = "Sit on the throne to call them forward";
        public const string TodoLetter = "A pigeon has brought a letter to the Throne Room";
        public const string TodoMustSee = "Before the week can end, see: {0}";
        public const string TodoOptional = "Optional conversations: {0}";
        public const string TodoAdvice = "Audry has advice for you in the Throne Room";
        public const string TodoNextTurn = "Nothing else is required that the mod knows of: the Next Turn button on the resource panel ends the week";
        public const string TodoHideAndSeek = "Hide and seek: your daughters Lorsulia, Asalia and Cedani hide in the Gardens, {0} of 3 found. Use each of them in the room list. Do not end the week before all three are found: then Audry takes you to the Throne Room, where the Archives and Agents buttons are added to the resource panel";
        public const string TodoNoCrown = "You are not wearing the crown, and you need it to leave the room. It lies in the room: while standing, press Enter on the crown in the room list to pick it up";
        public const string TodoCrownInInventory = "You are not wearing the crown, and you need it to leave the room. It is in your inventory: press V to go there, press Enter on the crown, then choose to wear it";
        public const string CloseCastleMap = "Close the castle map";
        public const string ContinueButton = "Continue";

        // Dialogue review
        public const string NoDialogueYet = "No dialogue yet";
        public const string FirstLine = "First line";
        public const string LastLine = "Last line";
        public const string FirstWord = "First word";
        public const string LastWord = "Last word";
        public const string ArchivesWhere = "Press A to read it in the Archives";
        public const string ArchivesNotNow = "The Archives can be opened when the resource panel is on screen and nothing is playing";
        public const string ArchivesAlreadyOpen = "Archives already open";
        public const string PanelMap = "Map";
        public const string PanelAllies = "Allies";
        public const string PanelAgents = "Agents";
        public const string PanelOptions = "Options";
        public const string PanelAlreadyOpen = "{0} already open";
        public const string PanelNotNow = "{0} can be opened when the resource panel is on screen and nothing is playing";
        public const string PanelNotYet = "{0}: the game has not added this button to the resource panel yet";
        public const string NextWeekConfirm = "End the week? Press N again to confirm";
        public const string NextWeekNotNow = "The week cannot be ended now: the Next Turn button is not on screen. Press Q to hear what to do";
        public const string CastleMapAlreadyOpen = "Castle map already open";
        public const string NoExitHere = "No exit to the castle map in this room";
        public const string StandingThenExit = "Standing up, then walking to the exit";
        public const string ExitAfterStanding = "Walking to the exit once the king is up";
        public const string NoPetitionerHere = "No petitioner in this room";
        public const string NoThroneHere = "No throne in this room";
        public const string NoDoorHere = "No door in this room";
        public const string SectionRole = "section";
        public const string EntryEmpty = "No text for this entry";
        public const string SectionOpen = "open";
        public const string SectionClosed = "closed";
        public const string CloseArchives = "Close the Archives";
        public const string MapUnknown = "not explored yet";
        public const string MapNoEntry = "This place has no Archives entry";
        public const string MapEntryNotHere = "Go to a place on the map first";
        public const string MapExploreNext = "the Explore button follows";
        public const string MapInviteNext = "the Invite button follows";
        public const string MapExploreButton = "Explore: send an agent here";
        public const string MapInviteButton = "Invite this lord";
        public const string TodoSendGeneral = "A General is free: the week only ends after you send him. Open the Map on the resource panel, select a Radovian post, then the Explore button, then General, then Confirm";
        public const string TextOnly = "Text, nothing to press";
        public const string ArchivesButtonMissing = "The Archives button is not on the resource panel in this game: the game adds it in the Throne Room scene that follows the hide and seek in the Gardens, which was skipped. Opening the Archives anyway";

        // What the game waits for (Q)
        public const string SitPaused = "The game is paused; its menu is open";
        public const string SitChoose = "The game waits for you to choose an answer in the Conversation area";
        public const string SitHeldLine = "The game waits for you to press Enter after this line: {0}";
        public const string SitSpeaking = "Someone is speaking; the game continues by itself";
        public const string SitBusy = "A scene is playing and the game continues by itself. Right now: {0}";
        public const string SitCutscene = "A scene is playing; wait a moment";
        public const string SitNoClicks = "The game has turned off clicking on people and objects for now";
        public const string SitTip = "Tip on screen: {0}";
        public const string SitAreas = "Other areas with buttons: {0}. Tab moves between areas";
        public const string PressEnterToContinue = "Press Enter to continue";
        public const string StepSpeech = "a line";
        public const string StepPause = "a short pause";
        public const string StepWalk = "someone is walking";
        public const string StepAnimation = "an animation";
        public const string StepCamera = "a camera move or fade";
        public const string StepConversation = "a conversation";
        public const string StepScene = "changing place";
        public const string StepMenu = "a screen opening or closing";
        public const string StepOther = "a step called {0}";
        public const string TodoSitting = "You are sitting on the throne";
        public const string TodoStanding = "You are standing";
        public const string TodoNothing = "Nothing to do right now";
        public const string PersonAt = "{0} in the {1}";
        public const string NameAurelea = "Aurelea";
        public const string NameLorsulia = "Lorsulia";
        public const string NameAsalia = "Asalia";
        public const string NameCedani = "Cedani";
        public const string NameAdvisor = "Audry";
        public const string PlaceBedChamber = "Bedchamber";
        public const string PlaceCastleWall = "Castle Wall";
        public const string PlaceGardens = "Gardens";
        public const string PlaceCouncil = "Council Chamber";
        public const string PlaceDungeon = "Dungeon";
        public const string PlaceThroneRoom = "Throne Room";
        public const string DungeonVisit = "someone in the Dungeon";

        // Help
        public const string HelpCommon =
            "Up and down arrows: move. Home and End: first and last. Enter: activate. Left and right: change a value. " +
            "Tab and Shift Tab: next or previous area. R: repeat. Control R: read everything here. T: details. " +
            "I: character information. S: status. Q: what to do now. V: inventory. A: Archives. M: map. L: allies. G: agents. O: options. " +
            "N twice: end the week. C: walk to an exit for the castle map. P: first petitioner. K: throne. D: door. E on a map place: its Archives entry. Alt G, Alt S or Alt U, Alt A, Alt H, Alt E, Alt W: gold, supplies, army, happiness, agents, week. " +
            "Control Shift up and down: speech history. Escape is handled by the game.";
        public const string HelpRoom =
            "You are in the room. Up and down choose a person, object or exit, Enter goes to it and interacts, Shift Enter looks at it. " +
            "In the Throne Room the king sits on the throne to call petitioners; use the Throne to stand up and walk to an exit.";
        public const string HelpDialogue =
            "Dialogue lines are read automatically. Enter skips to the next line when the game allows it. Space is the game's fast forward key.";
        public const string HelpChoices =
            "Choose an answer with up and down and press Enter.";
    }
}
