# Game notes

Notes from the decompiled game (Assembly-CSharp.dll, Assembly-CSharp-firstpass.dll in lib/game). Decompiled source is
not kept in this repository. Every name below was checked in the decompiled code unless it is marked UNVERIFIED.

## Environment

- Unity 2018.2.18, legacy Mono (CLR 2.0, .NET 3.5 profile), 32-bit. BepInEx 5.4.22 x86. The mod targets net35.
- The game is built on Adventure Creator (namespace `AC`, in Assembly-CSharp) plus about 9000 lines of its own code.
- Interface: Unity UI (`UnityEngine.UI.Text`, `Button`, `Toggle`, `Slider`, `Dropdown`, `InputField`). The game's own
  code uses no TextMeshPro; the mod still reads `TMP_Text` in case a prefab uses it.
- Languages: Adventure Creator translations. Game code translates with `TranslationManager.instance.TranslateToAll(text, id)`
  and `GUITranslate`. The mod reads text from the screen (already translated) or through AC with
  `Options.GetLanguage()`, so game text is spoken in the current language. The mod's own words are in
  `src/YesYourGraceAccess/Core/Strings.cs` (English) and `src/YesYourGraceAccess/Lang/<code>.txt` (translations,
  embedded in the DLL; `Core/Loc.cs` picks the table).
- Language numbers (`Options.GetLanguage()`, the order of the SpeechManager's languages, checked in resources.assets):
  0 English, 1 Chinese, 2 French, 3 German, 4 Russian, 5 Polish, 6 Japanese, 7 Spanish, 8 Italian, 9 Portuguese
  (Brazil). Each SpeechManager line holds `text` (English) and `translationText` in that order (1 to 9).
- The translations' game terms (Archives, Map, Allies, Agents, Options, Supplies, Army, Throne Room, Bed Chamber,
  Gardens, Council Chamber, Castle Wall, Dungeon, Explore, Invite, Confirm, Continue, General, Witch, Hunter, Pigeon,
  Phial, Letter) were taken from those `translationText` entries. Character names differ only in Chinese, Russian
  and Japanese. No game translation was found for Gold, Happiness, Week or Next Turn: the mod's own words are used.
  `Options.GetLanguage()` returns 0 while the options are not loaded yet, so the first messages can be English.
- Menu titles (Resource Panel, Castle Map, Tutorial Box...) are internal and have no translation; the mod names them
  with its own words (`Str.AreaName`). Menu element labels do: AC's `MenuElement.TranslateLabel` uses the element's
  `lineID`. The castle map buttons themselves have an empty label and lineID -1 (MenuButton 8880 in resources.assets);
  their names are lines 10734 to 10739 (owners CastleWall, Gardens, CouncilChamber, ThroneRoom, BedChamber, Dungeon),
  found by owner and text. Older lines with the same text can be incomplete (418 "Dungeon" and 414 "Gardens" have
  the English text as Russian), so the owner's line comes first.
- The week title at the start of a week is the Captions Screen: the Throne Room's OnStart runs the Captions list with
  "Grevno, Week [var:0]" (var 0 is turnCount). Other scenes use the same list for other captions.
- The player character (object "King Eryk") has an empty `speechLabel` and `displayLineID` -1, so `Char.GetName` gives
  the English object name in every language. The game's translation of the text "King Eryk" is SpeechManager line 11
  ("From: LordManager": Roi Eryk, König Eryk, Король Эрик, Król Eryk, エリク王, Rey Eryk, Re Eryk, Rei Eryk, 埃里克国王);
  the mod looks up untranslated speaker names among `KickStarter.speechManager.lines` by text, lowest line ID first.
- A new scene builds its own Resource Panel, which the mod first saw as a newly opened window. It is a panel that stays
  on screen (`Region.IsHud`) and never takes the focus as a newcomer.

## How the mod finds screens

- Adventure Creator menus: `PlayerMenus.GetMenus(true)`; a menu is open when `Menu.IsOn()`. For Unity UI menus
  (`menuSource` `UnityUiPrefab` / `UnityUiInScene`) the mod scans `Menu.RuntimeCanvas` for Selectables. `Menu.canvas`
  is only the prefab: `Menu.LocateLocalCanvas` instantiates it and stores the copy in `runtimeCanvas`. The menu's
  `rectTransform` is only its boundary (in 'Conversation' it is `RectTransormBoundary`, a sibling of the options), so the
  whole runtime canvas is scanned
  and texts and links each to its AC element (`MenuButton.uiButton`, `MenuToggle.uiToggle`, `MenuSlider.uiSlider`,
  `MenuCycle.uiButton`/`uiDropdown`, `MenuInput.uiInput`, `MenuInteraction.uiButton`, `MenuLabel.uiText`,
  `UISlot.uiButton` in dialogue lists, save lists, inventory and profiles). Adventure Creator menus drawn without Unity UI
  are clicked with `PlayerMenus.SimulateClick(menuName, element, slot)`.
- A new window takes the focus when it blocks the game (`Menu.IsBlocking()`, `pauseWhenEnabled`) or opens on demand
  (`appearType` Manual, OnInputKey, OnInteraction, DuringConversation, OnViewDocument, OnContainer). Menus with
  `appearType` WhenSpeechPlays (subtitles), OnHotspot, MouseOver and WhileLoading are not navigation areas.
- Any other active root canvas is an area too ("fallback"). The log says
  `[YYGAccess] Panel without a dedicated handler: <name>` once per such panel.
- Rooms: every active `AC.Hotspot` with `IsOn()` and a use or look interaction, whose collider is inside the camera
  view (`Camera.main`): what a mouse can click. Petitioners are found in `QueueManager.queueCharacterInstance`
  (slot 0 is the front of the line) and spoken as "petitioner, first in line". The person of the last speech line is
  spoken as "talking with you" during choices and cutscenes. Enter calls `PlayerInteraction.UseHotspot`,
  Shift+Enter `PlayerInteraction.ExamineHotspot`: the same path as a mouse click on the hotspot.
- Clicking: Buttons and Toggles get Unity's submit event (it runs their onClick / toggles them; AC wires its
  Unity UI buttons through these listeners). Other clickable objects get pointer down, up and click events. Sliders and
  dropdowns are changed through their value. When an item gets the focus it receives pointer enter (hover), so tooltips
  and hover texts appear exactly as with a mouse.
- Results: after a key press the mod compares all visible texts before and after, and reads what changed (tooltips,
  messages, results).

## Global variables (AC GlobalVariables, read with `GetVariable(id, false)`)

| ID | Meaning | Where it is used |
| --- | --- | --- |
| 0 | Week (turn) | ResourcePanelLabels, WeeklyIncomePanel |
| 1, 2, 3, 4 | Gold, supplies, army, happiness ("content") | ResourcePanelLabels, WeeklyIncomeManager |
| 5 | Petitioners waiting in the queue | QueueManager |
| 8, 9, 10, 11 | Amounts of the last gold, supplies, army, happiness notification | NotificationPanel |
| 13 | Weeks an agent is away | AgentManager |
| 17 | Letter number shown by Letter_GUI | Letter_GUI.UpdateLetter |
| 83 | Agent type for the popup | AgentManager |
| 84 | Map / feedback message text | MapButtons, LocationManager |
| 94 to 101 | Agents hired and available (96 witches hired, 98 hunters hired) | AgentManager |
| 212 to 217 | Evidence found (tooth, letter, phial; agent and clue) | EvidenceTableGUI |
| 293 | Army goal | WeeklyIncomePanel |
| 294 | Supplies saved | ResourceSaveButtons |

## Screens

Main menu, options, saving and loading, confirmations, pause, credits
- Adventure Creator menus (titles checked in the game data and in the log at start: `[YYGAccess] AC menus: ...`).
- `MainMenuGUI` has the buttons that open web pages (WishlistNow, SocialMedia, Sequel).
- `GameOptions`: resolution `Dropdown`, fullscreen and vSync `Toggle`s. `AudioSlider` subclasses (`MusicSlider`,
  `SoundSlider`, `VoiceSlider`) hold `Slider`s. Left/Right changes them through the Slider value (onValueChanged fires).
- Save slots: AC `MenuSavesList` with `UISlot.uiButton`; the slot label comes from `GetLabel(slot, language)`.

Throne room: petitioners, dialogue, choices
- Speech: `EventManager.OnStartSpeech_Alt(Speech)`; text `Speech.FullText` / `displayText`, speaker
  `Speech.GetSpeaker()` and `Char.GetName(language)`; `isBackground` for background lines.
- Choices: `EventManager.OnStartConversation(Conversation)`; options are an AC `MenuDialogList` in a menu with
  appearType DuringConversation (menu 'Conversation', canvas DialogueOptions, element `MenuDialogList` 'DialogueList').
  Timed choices: `Conversation.isTimed`, `timer` (seconds), `GetTimeRemaining()` (fraction left). The countdown bar is
  the `MenuTimer` 'DialogueTimer' `uiSlider` (not interactable); the mod reads it as seconds left, only while
  `KickStarter.playerInput.activeConversation.isTimed`, and hides it otherwise.
  The countdown is `Invoke("RunDefault", timer)` at the end of `Conversation.Interact(ActionConversation)`;
  `RunDefault` runs `options[defaultOption]`. All 23 timed conversations in the data have a valid default option
  (5 s; 8 s for ConfrontIvoConv, GateFamilyConv and the ritual rhymes and incantations; 10 s for GateSpeechConv and
  RitualDecisionConv): WeddingScene TalysChokingConv, Throne Room DragonslayerReturnsConv2, BearIncidentConv,
  Torlando7EndPoemConv2, CastleWallIntro ConfrontIvoConv, the siege (level12) and the ritual (level13). The mod's
  postfix cancels that Invoke (config WaitForTimedChoices), so the player picks any answer, the default included.
  Global variable 24 `promptTimer` exists but no action list or code reads it.
- Skipping a line: AC reads a mouse click or the "SkipSpeech" input; the mod calls
  `KickStarter.playerInput.SimulateInputButton("SkipSpeech")` on Enter.
- Queue: `QueueManager.queueCount` and variable 5.
- Choice costs: whether costs show as icons on the choice buttons is UNVERIFIED (data). If an icon uses one of the
  known resource sprites, its word is spoken.

Resources and the top panel
- `ResourcePanelLabels`: `turnText`, `monthText`, `goldText`, `suppliesText`, `armyText`, `contentText`, `generalsText`,
  `witchesText`, `huntersText`, `pigeonsText`. Each number is spoken with its word.
- `TurnAdvanceBtn` (menu "Resource Panel", elements "Next Turn" and "Next Turn Inactive"): ends the week.
- `ResourcePanelClose`: MenuToggles "Archives", "Map", "Allies", "Agents", "Options" in menu "Resource Panel".

Notifications
- `NotificationPanel.ShowNotification` queues, `ShowNotificationNow(type, isPositive)` shows one (private
  `notificationText`). The mod has a Harmony postfix on `ShowNotificationNow` and speaks the text with its resource word.

End of week: weekly report
- `WeeklyIncomePanel`: rows under `transferParentPanel` (child 0 title, children 1 to 4 gold, supplies, army,
  happiness values, inactive when 0); totals `goldTotalLabel` and others; `remainingTime`; `armyToggle`,
  `armyCostLabel` (supplies cost of the army), `armyGoalLabel`, `supplyCostLabel` (supplies saved); upgrades
  (`UpgradeDetails`: `goldCost`/`suppliesCost`/`armyCost`/`contentCost`, `valueText`, `upgradeToggle`);
  agent payments (`AgentPaymentGUI`: `agentToggle`, `agentName`, `agentCost`, `agentIcon`).
  Confirm with the game's button (`ConfirmWeeklyIncome`). `ResourceSaveButtons.SaveSupplyAdd`/`SaveSuppliesMinus`
  are buttons.
- `MonthlyIncome_GUI` (menu "Monthly Income") uses English labels hard-coded in the game.

Inventory items in hand
- Settings: interactionMethod ContextSensitive, inventoryInteractions Multiple, inventoryDisableLeft on. A click on an
  item (MenuInventoryBox.HandleDefaultClick) with nothing in hand calls RuntimeInventory.Use: the item's
  useActionList if it has one (the crown: Crown_Use), otherwise SelectItem. A click on the item in hand calls
  Combine with itself, which puts it back (SetNull). The mod speaks EventManager.OnInventorySelect/OnInventoryDeselect.
- Using it: PlayerInteraction.UseInventoryOnHotspot runs the hotspot's inventory interaction (Gardens:
  "Crack: Needles").

Agents: generals, hunters, witches, pigeons
- Hiring: only three `AgentHire` actions exist in the data (sharedassets0). A second General: `General2Hire` (choice "I
  will hire you." / "Maybe next time."; which agent name it hires is UNVERIFIED). Hunter Velek: `HunterFoxDead`. Witch Alena: `HedgehogPeasant`, queued
  unconditionally in week 17 (`InitQueue17-24`, after letter 16); both answers of its conversation end with Alena
  hired, no choice needed. She is paid per use in the weekly summary. `AgentManager` also lists the witches Sanya
  and Luba and the hunters Goran and Miro, but no action hires them.
- `AgentManager`: `agentName`, `agentDescription`, `isHired`, `isAvailable`, `backIn`, `type`. `AgentPanel.ViewAgent(Toggle)`
  shows the agent; the toggles carry `AgentButtonIcons` and are named like the agent. Spoken: name, hired, available or
  "away, back in N weeks".

Lords, alliances, invitations
- `LordManager` (26 lords): `lordName`, `lordLocation`, `lordDescription`, `hasHeardOf`, `isMet`, `isDead`, `isAllied`,
  `isInvited`, `isAway`, `isUpset`, `hasNews`, `lordSpecial`. Toggles carry `LordButtonIcons`; `ViewLord(Toggle)` shows
  the description. The mod never calls `LordsPanel.HideLords`, because it changes `hasHeardOf`.
- `InviteButton.InviteLord` writes its result to `infoText` (read as a message).

Kingdom map and exploring
- `MapButtons`: `allLocations` (65), `levyLocation` (40), `ShowLocationPanel(Toggle)`, `InviteLord`, `AgentToExplore`,
  `ExploreLocation`. `LocationManager`: `locationName`, `timeToExplore`, `isExplored`, `mapText`. Spoken: name, explored or not,
  lords living there. Closing: `CastleMap.CloseCastleMap` (menu "Castle Map"). The map tutorial uses menu "Tutorial Box".

Archives (quests), letters, tasks
- `QuestManager`/`QuestLogManager`: entries `QuestEntry_GUI`; unread entries use `newQuestColor` (spoken "new");
  `SelectEntry` fills the "QuestDescription" text (GameObject name UNVERIFIED). Sections `QuestLogSections`.
- Letters: Harmony postfix on private `Letter_GUI.UpdateLetter` (text from variable 17), read when shown.
- `TasksPanel`/`TasksManager`: notes the player types in an `InputField`. While typing, mod keys are off.

Evidence table
- `EvidenceTableGUI`: items phial, tooth, letter (shown when the inventory holds items 3, 4, 5). Each has an agent
  image and a clue image showing `lockedClue` or `unlockedClue`. `UpdatePhialInfo(bool)` and the others write the hint
  into `phialInfo`/`toothInfo`/`letterInfo` (they are called from the buttons' events; whether by hover or click is
  UNVERIFIED, both are sent). Spoken: item, expert or suspects, found or not, then the hint text.

Pages, comics, cutscenes
- `ChildObjectBrowser.NextChild(int)` shows one child at a time (pages). Comic panels are images without text: only
  their texts, if any, can be read (UNVERIFIED whether they have captions).
- Cutscene lines arrive through `OnStartSpeech_Alt` like any dialogue.

Dungeon, family, battles, endings
- `DungeonManager` places prisoners; scenes are AC scenes with hotspots and dialogue. Family scenes, battles, sieges
  and endings are AC scenes and cutscenes: read through dialogue, choices, hotspots and the fallback.
  `TranslationManager.weddingTime`, `battleTime`, `siegeTime` give the time left, spoken with Alt+W.

Achievements: `SteamAchievements` only runs on Steam; the GOG version shows none.

## Icons

Sprites are mapped to words from the game's own sprite fields: `NotificationPanel` (gold, supplies, army, content,
pigeon, general, witch, hunter, quest sprites), `UpgradeDetails` (`goldIcon`, `suppliesIcon`, `armyIcon`, `contentIcon`),
`AgentPaymentGUI` (`goldIcon`, `generalIcon`, `witchIcon`, `hunterIcon`), `EvidenceTableGUI` (`lockedClue`, `unlockedClue`).

## Checked in the game (log and dump of 10 December 2026, GOG, English)

- AC settings: movementMethod=PointAndClick, inputMethod=MouseAndKeyboard, interactionMethod=ContextSensitive,
  hotspotDetection=MouseOver. Speech: allowSpeechSkipping=True, canSkipWithMouseClicks=True, displayForever=True.
- Menus (title, source, appear type): Pause (AdventureCreator, Manual, key Menu), Options (AdventureCreator), Profiles
  (AdventureCreator); Unity UI, Manual: Game Options, Save, Load, Resource Panel, Castle Map, Map, Monthly Income, Letter,
  Quest Log, Captions Screen, Cinematic Mode, Lord Panel, Text Prompt, Main Menu, Confirm New Game, Debug Menu,
  Preferences, Battle GUI, End Slides, Notification Panel, Tasks Panel, Splash Screens, Tutorial Box, Tutorial Controls,
  Weekly Income, Game Over Screen, Credits, Evidence Table, Siege Progress, Intro Message; Conversation
  (DuringConversation), Subtitles (WhenSpeechPlays, canvas DialogueBox), Hotspot (OnHotspot, canvas HotSpotBox).
- All AC input names listed in docs/KEYS.md exist in the Input Manager.
- The throne room has hotspots for petitioners, the advisor (Audry) and objects; many are outside the camera view.

## How the game is played (decoded from the game data)

Source: the game's data folder (scenes `level0`-`level19`, `sharedassets*.assets`, `resources.assets`,
`globalgamemanagers`), decoded with UnityPy and the game's own script types. Action lists below are named as in the data.
Scene numbers: 0 MainMenu, 1 ThroneRoom, 2 TurnAdvance, 3 Gardens, 4 Dungeon, 5 BedChamber, 6 CastleWallDay,
7 CouncilChamber, 8 CastleWallIntro, 9 WeddingScene, 10 SetUpNewGame, 11 Mountains, 12 CastleWallSiege, 13 TheRitual,
14 RoyalTrial, 15 SiegeEnd, 16 GUIScene, 17 MapGUI, 18 CharactersScene, 19 ThroneRoomEnding.

### Keys stored in the Input Manager (globalgamemanagers)

Horizontal: Right/Left and D/A. Vertical: Up/Down and W/S. Fire1: Left Ctrl, mouse 0. Fire2: Left Alt, mouse 1.
Fire3: Left Shift, mouse 2. Jump: Space. Submit: Return, Enter, Space. Cancel: Escape. Menu: Escape (opens the
Pause menu). The AC inputs SkipSpeech, EndCutscene and the others exist but have no key; speech is skipped with a
mouse click (or the mod's Enter, which simulates SkipSpeech). With point-and-click movement the axes do not move the king.

### The week in the Throne Room

1. Each week starts in the Throne Room. `SceneSettings.cutsceneOnStart` is `_Cutscenes/OnStart`, which runs the week's
   special events (`TurnSpecialChecker`, by `turnCount`, var 0), shows the caption "Grevno, Week [var:0]" and turns the
   Resource Panel on. `QueueWaiting` builds the queue of petitioners (`QueueManager.QueueUp`): returning agents,
   invited lords, pending quests.
2. Petitioners stand in a line; `QueueManager.queueCharacterInstance[0]` is the front. Petitioner hotspots run
   `InitMainCharacter` (sharedassets0): in the Throne Room, only while `isSitting` (var 49) is true, the petitioner walks
   to the throne and `GetCharInfo` ("Come Forward") starts their dialogue; otherwise they only say "Your Grace."
   Week 0 (prologue): `_Cutscenes/Main/Prologue` queues the advisor Audry herself (`QueueUp`, `dontInstantiate`), and
   `InitMainCharacter` lets Audry come forward whether the king sits or not. Petitioner hotspots have
   `playerAction` DoNothing: the king does not walk to them.
   The crown is put on from the inventory: using the "Crown of Davern" item runs `Crown_Use`, which asks with the
   conversation `CrownUse` ("Wear it." / "Leave it."); "Wear it." sets `isWearingCrown` (52) and removes the item.
3. A dialogue ends with `WalkAway`: `queueCount` (var 5) goes down by one; at 0 the `NoQueueTriggerHolder` list runs
   (special petitioners or a letter).
4. `TurnAdvanceBtn` shows the Resource Panel button "Next Turn" when `queueCount` is 0 and "Next Turn Inactive"
   (no action) otherwise. This is the "glowing flower" of the tutorial.
5. "Next Turn" runs `NextTurnButton`. It first closes the Tutorial Box if open, then refuses to end the week, with a
   spoken line of the king, while: a letter was sent and not read (vars 18, 16: "I should see what the pigeon has
   brought."); `aureleaActive` 75 (Bedchamber); `lorsuliaActive` 76 (Castle Wall); `asaliaActive` 77 (Gardens);
   `cedaniActive` 78 (Gardens, or Council Chamber if `cedaniInCouncil` 102); `advisorActive` 86 (Council Chamber).
   From week 8 it also reminds once of an agent still available. Otherwise it switches to the week's scene: usually
   `TurnAdvance`, some weeks BedChamber, WeddingScene, CouncilChamber, CastleWallDay or RoyalTrial.
6. `TurnAdvance` shows the "Weekly Income" menu; "Save and Continue" runs `NextTurn` (game over check, then the next
   scene, normally ThroneRoom), "Save and Quit" saves and quits.

### Sitting, crown and leaving a room

- Hotspot "Throne" (`_Logic/_Hotspots/ThroneHotspot`, interaction "Throne: Use") toggles `isSitting` (49): sitting
  locks all movement directions (ActionPlayerLock) and switches the camera to the whole room; standing frees them.
  The tutorial says "Click on the Throne to step down."
- Rooms are left by walking into an AC trigger at the edge of the room, or by a "Door" hotspot. Both turn on the
  "Castle Map" menu. Throne Room: `Trigger2D Left` / `Trigger2D Right`, only with the crown on (`isWearingCrown` 52;
  otherwise the king walks back and says "I had better wear the crown."). Council Chamber: `LeaveLeft`, `LeaveRight`.
  Castle Wall: `LeaveLeftBottom`, `LeaveRightBottom`, `LeaveRightTop`, plus Door hotspots `TopDoors`, `BottomDoors`.
  Gardens and Bedchamber: hotspot "Door" (`DoorsHotspot`). Dungeon: its two triggers only say an empty line
  (UNVERIFIED how the Dungeon is left; check with a dump there).
- The Crown hotspot ("CrownHotspot: Use") puts the crown in the inventory; the Crown item's use puts it on.
  Verified details: the crown is inventory item id 0 (InventoryManager: label "Crown", alt label "Crown of Davern").
  "CrownHotspot: Use" checks `isSitting` first: while sitting the king only says "I'd better put this on..."; standing,
  he walks to it and item 0 is added. `Crown_Use` removes item 0 and sets `isWearingCrown`; when he sits it also runs
  another list first (constant ID 26778252, not decoded). After that the Tutorial Box says "You can leave any room by
  walking to the edge of the screen or by selecting the doors."
- Standing up from the throne for the first time (local variable 21 of the Throne Room) makes the king say "I had better
  put on the crown." and the Tutorial Box say "You can find your inventory in the lower left corner. Select an item to
  interact with it."
- Week 0, Audry (`AdvisorInit` -> `AdvisorIntro` while `turnCount` is 0): the first talk sets var 51 and shows a
  tutorial; every later talk in week 0 only gives the line "Your Grace." and ends. While such a line is held on screen
  the game is in a cutscene and the resource panel buttons, the inventory included, cannot be clicked.
- Point-and-click floor clicks move the king only when not all directions are locked (`PlayerMovement`,
  `PlayerInput.AllDirectionsLocked`).

### Castle Map menu

Buttons `CastleWall`, `Gardens`, `CouncilChamber`, `ThroneRoom`, `BedChamber`, `Dungeon` (run
`CastleMap_<Room>_OnClick`: switch scene, or close the map if already there) and `CloseCastleMap`. Rooms appear as the
story unlocks them. When the map opens (`CastleMapOpen`), graphics are shown next to each room:
`<Room>Loc` = the king is here (`CheckEryksLocation`), `<Room>Icon` = blue icon, important matter
(`CheckMainDialogues`: the "active" variables above, an unread letter or waiting petitioners show on the Throne Room),
`<Room>Opt` = green icon, optional conversation (`CheckOptionalDialogues`: `aureleaOptional` 233, `lorsuliaOptional`
234, `asaliaOptional` 235, `cedaniOptional` 236, `advisorOptional` 237, `dungeonOptional` 238, `showTip` 21 on the
Throne Room). `NextTurnButton` clears the optional variables (`ClearOptionalIcons`) at the end of the week.

### Other marks a sighted player sees

- Advisor tip: `showTip` (21) makes `QueueWaiting` show `AdvisorTipGraphic.tipGraphic` over Audry.
- Letter: when `wasLetterSent` (18) and not `wasLetterRead` (16), `QueueWaiting` puts a "Pigeon" (hotspot
  "Pigeon", `PigeonInteraction`) in the Throne Room.
- Tutorial Box: `Tutorial` (sharedassets0) sets `tutorialText` (223) and turns on the "Tutorial Box" menu. Texts include
  "Click on the petitioner to call them forward.", "Click on the glowing flower to advance to the next week once you're
  ready. Sometimes you will need to see your family members before you can advance.", "You can find your inventory in
  the lower left corner. Select an item to interact with it.", "Blue Icons indicate important matters to attend to.
  Green Icons show optional conversations.", "You can leave any room by walking to the edge of the screen or by
  selecting the doors.", "Click on the Throne to step down.", "Click and drag on the map to scroll."
- Resource Panel elements: Next Turn, Next Turn Inactive, Shift Left / Shift Right (scroll the inventory), Inventory Box,
  tabs Archives, Map, Agents, Allies, Options, label Current Week, Witch Image, Hunter Image, and "Resource Cover"
  (a button without an action that blocks clicks during the introduction).
- The "Hotspot" named "Flower" in the Throne Room is an investigation item (a flower found in some weeks), not the
  week button.

### Inventory

`MenuInventoryBox` slots are wired with `liveState: false`, so a click (or the mod's Enter, which invokes the same
button) always counts as a single click: the item is selected, then using a hotspot uses the item on it
(`PlayerInteraction.UseInventoryOnHotspot`; `inventoryDisableLeft` deselects afterwards).

### What the mod does with this

- Room list: people and objects on screen plus the exits above ("Exit to the left, walk there to open the castle map").
  Enter on an exit walks the king there with AC pathfinding, like a floor click; refused while all directions are locked.
- Labels: the Throne says whether the king sits; the first petitioner says to sit first when he stands; Audry says she
  has advice when the tip graphic shows; Aurelea, Lorsulia, Asalia, Cedani and Audry say "important matter" or
  "optional conversation" from the same variables as the castle map icons; castle map rooms say "you are here",
  "important matter", "optional conversation".
- Q: what to do now, from the rules above.
- Sitting down, standing up and putting the crown on are spoken when `isSitting` (49) or `isWearingCrown` (52) change.

## UNVERIFIED (stored in game data, not code) and how to check

| Item | How to check |
| --- | --- |
| How the Dungeon is left | Dump (Ctrl+Shift+D) in the Dungeon: lines "Exits" and "Hotspots" |
| GameObject names "QuestDescription", "WeeklyIncomeCode", "MapButtonsCode", "NotificationPanelCode" | Dump, section "Active canvases"; the mod finds the components by type, not by these names |
| Choice cost icons, comic captions, tutorial texts | Dump while the screen is open |

## Archives and speaker names (verified)

- The "Archives" toggle of the Resource Panel is unhidden by `_Cutscenes/Main/ThroneRoomIntro` (week 1, with "Agents"
  and the "Tasks Panel"); it opens the "Quest Log" menu (title "ARCHIVES", sections HEARINGS and DETAILS).
- The custom action `UpdateArchives` (fields `questName`, `addEntry`, `updateEntry`, `completeEntry`,
  `dontShowNotification`) calls `NotificationPanel.ShowNotification` with QuestNew / QuestUpdate / QuestComplete
  (texts "New Entry", "Entry Updated", "Entry Completed"). The mod remembers `questName` in a prefix and adds it.
- Petitioner characters often have internal names (`Ransom`, `LostBelovedSon`, `WallGeneral`) that AC returns as the
  speaker; the hotspot on the character carries the shown name (`Lord Etton`, `Peasant`, `General`).
- Week 1 in the Gardens (`level3`): hide and seek. Local variables `lorsuliaIntroDone` (2), `asaliaIntroDone` (3),
  `cedaniIntroDone` (4) and `daughtersFoundCount` (5). Each `_Cutscenes/GardensIntro/<Name>Intro` adds 1 to variable 5;
  `_Cutscenes/OnVarChange` runs `GardensIntro/AdvisorIntro` when it reaches 3 and global 72 `isGardenIntroFinished`
  is false. AdvisorIntro sets 72 and switches to the Throne Room, where `TurnSpecialChecker` (turnCount 1) sets
  `ThroneRoomIntro` as OnStart's parameter. Until 72 is set, `GardenDoors` only says "I'm staying here, while I can."
- `WallIntro` (`level8`) runs `TurnAdvance`, so the Gardens are already turnCount 1. The Next Turn button works there;
  using it skips AdvisorIntro and ThroneRoomIntro for good (the 0.2.3 log: the Archives, Agents and Tasks Panel never
  appeared). Menu element visibility is part of the save.
- Gardens camera `NavCam1`: GameCamera2D following the player, `lockHorizontal` 0, `limitHorizontal` 1,
  `constrainHorizontal` -0.696..0.696. `CedaniSprite` is at x -2.8 and the player starts at x 2.79, so Cedani is outside
  the first screen.
- `ResourcePanel_Archives_OnClick` (the Archives toggle's `actionListOnClick`) turns off Map, Evidence Table, Agent
  Panel, Lord Panel, Preferences and Tutorial Box, then toggles the "Quest Log" menu.
- Map (`MapCanvas`): each location is a Toggle with `MapButtons` (name in `LabelSelected/Text`). Its onValueChanged
  runs `SetActive` on its child `LocationPanel` and `MapButtons.ShowLocationPanel`, which writes `CharacterName`
  ("???" for an unexplored place) and shows `ExploreButton` (image only; `OpenExplorePanel` runs `ShowExplorePanel`,
  unhiding the "Explore Panel" element) or `InviteButton`. The Explore Panel's General/Witch/Hunter buttons run
  `ExploreGeneral` etc. (set global 83, `AgentToExplore`, unhide "Explore Confirm Panel"); Confirm runs `ExploreButton`
  (`MapButtons.ExploreLocation`, which adds 1 to global 93 `radovianPostsExplored` for a Radovian post). The panels are
  disabled Buttons around the real buttons.
- `NextTurnButton` #27-#36: week 5 refuses while global 95 `generalsAvailable` > 0 ("There's a General ready for
  orders."); weeks 6 and 7 while a General is available and global 93 is not 3.

## Map places and Archives entries (verified in MapButtons.ShowLocationPanel)

- A map place with a hearing has a `LevyCharacter` component; its `levyCharacter` object is named like the quest.
  ShowLocationPanel finds the quest by `QuestManager.questTitle[j] == levyCharacter.name` and writes "Hearing:"
  (mapText[16]) and the translated title into the location panel.
- The Archives text is `QuestEntry_GUI.SelectEntry`'s: `questDescription[i]` for language 0, else
  `descriptionTranslationN[i]` (N = Options.GetLanguage(), 1 to 9), for i below `questCount`.
- The mod's E key reads that text without calling SelectEntry, so the entry is not marked read (`isRead`).
