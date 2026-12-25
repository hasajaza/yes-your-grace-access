# Keys

All mod keys can be changed in `BepInEx\config\com.hasajaza.yesyourgraceaccess.cfg` (section "Keys").
Write a key as `Ctrl+Shift+Alt+Name`, using Unity key names (for example `R`, `Return`, `UpArrow`, `F1`).
The mod never uses numpad keys. Keys are for a US QWERTY layout.

## Mod keys

| Key | What it does |
| --- | --- |
| Up / Down | Previous / next item in the current area |
| Home / End | First / last item |
| Enter | Activate the item (click it). On a room exit, the king walks there (this opens the castle map). During spoken dialogue in a scene, skips to the next line, like a mouse click |
| Shift+Enter | Examine (look at) a person or object in a room |
| Left / Right | Change a slider, list or option; otherwise move to the item on the same row |
| Alt+Up / Alt+Down | Previous / next dialogue line (the lines of the current conversation; works on every screen, also while choosing an answer) |
| Alt+Left / Alt+Right | Previous / next word of that dialogue line |
| While a scene or conversation plays | The room cannot be used then, so with the room as current area Up / Down go over the dialogue lines, Left / Right over the words, Home / End to the first / last line of the conversation, and R repeats the line. Enter still continues. Config: ReviewDialogueDuringScenes |
| Tab / Shift+Tab | Next / previous area (open windows, panels, the room) |
| R | Repeat the current item |
| Ctrl+R | Read everything: the last dialogue line, or all text of the current area |
| T | Details or tooltip of the current item |
| I | Information about the character you are talking to, or the lord or agent in focus |
| S | Status: week, gold, supplies, army, happiness, petitioners |
| Q | What to do now. First what the game is waiting for on this screen, on any screen: a line that needs Enter, an answer to choose, a scene that is still playing (and what it is doing), a tip shown by the game, and the other areas that have buttons. Then, during normal play, the week's tasks: petitioners waiting, whether to sit on the throne, unread letter, family members who must be seen before the week can end, optional conversations, advice, the crown, whether Next Turn can end the week |
| V | Go to the king's inventory (the items he carries, such as the crown) on the resource panel. Items that enter or leave the inventory are announced. Enter on an item either uses it (the crown) or takes it in hand; then Enter on a person or object in the room uses it there. Enter on the item in hand puts it back |
| A | Open the Archives (the game's record of hearings and family matters), as the Archives button on the resource panel does. Works also when that button is missing |
| M | Open the Map (locations; send agents to explore), as the Map button on the resource panel does |
| L | Open the Allies (lords; invitations), as the Allies button does |
| G | Open the Agents panel, as the Agents button does |
| O | Open the game's Options, as the Options button does |
| N, twice within 3 seconds | End the week: presses the Next Turn button. The first press only asks. While petitioners wait, it says so |
| C | Walk the king to the nearest room exit, which opens the castle map (to go to another room). If he sits on the throne, C stands him up first and then walks; C pressed while he stands up walks once he is up. In the Gardens, which have a door and no exit, it uses the door |
| D | Use the nearest door of the room, as Enter on it does: the Castle Wall's doors between its bottom and top, the Gardens' door to the castle map |
| E | On a place of the map: read its Archives entry (the hearing it belongs to), without opening the Archives |
| P | Go to the first petitioner in the room list (then Enter calls them, when the king sits on the throne) |
| K | Go to the throne in the room list (then Enter sits down or stands up) |
| Alt+G / Alt+U / Alt+A / Alt+H | Gold / supplies / army / happiness |
| Alt+S | Supplies too (same as Alt+U) |
| Alt+E | Agents available now: generals, witches, hunters (once hired) and pigeons |
| Alt+W | Week and time left before the next big event |
| F1 | Help for the current screen |
| Ctrl+Shift+Up / Ctrl+Shift+Down | Browse the history of the last 100 spoken messages |
| Ctrl+Shift+R | Repeat the last spoken message |
| Ctrl+Shift+D | Save a debug dump (`BepInEx\YesYourGraceAccess_dump_<date-time>.txt`) |
| Ctrl+Shift+L | Verbose logging on / off |
| Ctrl+Shift+T | Timed dialogue choices: stop their timer (the default) or keep the game's timer. Config: WaitForTimedChoices |
| Ctrl+Shift+F12 | Turn all accessibility keys off / on (to give every key back to the game) |

While you type in a text field (the king's task notes), the mod ignores its keys, except Ctrl+Shift+F12.

## The game's own keys

Found in the decompiled game code (Assembly-CSharp) and the game data. They keep working.

| Key | What it does | Source |
| --- | --- | --- |
| Space (hold) | Fast-forward: the game runs 5 times faster while held | `InactivityTimer.Update`: `Input.GetKey("space")` sets `Time.timeScale = 5` |
| Escape | Pause menu (AC input "Menu" = Escape in the game's Input Manager) | game data, `globalgamemanagers` |
| Left mouse button | Everything else: click buttons, people, rooms, skip dialogue | Adventure Creator and Unity UI |

The game's Input Manager (read from the game data) binds: Horizontal = Left/Right and A/D, Vertical = Up/Down and W/S,
Fire1 = Left Ctrl, Fire2 = Left Alt, Fire3 = Left Shift, Jump = Space, Submit = Return/Enter/Space, Cancel and Menu =
Escape. Movement is point-and-click, so the axes do not move the king. The Adventure Creator inputs `SkipSpeech`,
`EndCutscene`, `EndConversation`, `FlashHotspots`, `DialogueOption1` to `9` and the others exist but have no key.
At start the mod writes the menus and inputs to `BepInEx\LogOutput.log` (lines starting `[YYGAccess] Input buttons
defined` and `[YYGAccess] AC menus`).

## Conflicts

- Space is the game's fast-forward, so the mod does not use it.
- Enter and the arrow keys are also Unity's own interface navigation keys. While the mod is active it turns Unity's
  keyboard navigation off (`EventSystem.sendNavigationEvents`), so one key press is never handled twice. Set
  `TakeOverUiNavigation = false` in the config to keep Unity's navigation instead.
- If a mod key also triggers one of the game's named inputs, the log says so once:
  `[YYGAccess] Key conflict: the mod key ...`. Change that mod key in the config file.

## Language

The mod's messages follow the game's language (English, Chinese, French, German, Russian, Polish, Japanese, Spanish,
Italian, Portuguese). To choose another one, set `MessageLanguage` in section `[Speech]` of the config file to `en`,
`zh`, `fr`, `de`, `ru`, `pl`, `ja`, `es`, `it` or `pt`; `auto` follows the game. Key names stay the same in every
language.
