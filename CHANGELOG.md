# Changelog

## 0.3.13

- The status (S) and Alt+W said the week twice ("Week 2, Week: 2"): the mod's own words, then the Resource Panel's
  label. The game's label is read alone now; the mod's words only when the label is not on screen.

## 0.3.12

From the 0.3.11 log:

- The week was still said twice after Save and Continue: the weekly summary closed and the game's week title
  ("Grevno, Week 2") took the focus as a window, so it was announced as an area. The week title now never takes the
  focus; it is read once, and not when the mod has just said the new week.

## 0.3.11

From the 0.3.10 log:

- The castle map's rooms are now really in the game's language (Rempart, Jardins, Cachots...). The buttons have no
  label of their own; their names are the game's translation lines that belong to each button.
- The week is said once: the mod says the new week when it changes, and the game's week title in the Throne Room
  no longer repeats it (and is read without an area name).

## 0.3.10

From the 0.3.9 log (French):

- Area names are now in the mod's language: Tutorial Box, Resource Panel, Castle Map, Map, Conversation, Text Prompt,
  Weekly Income and the game's other windows.
- The castle map's rooms (Castle Wall, Gardens, Dungeon...) are read with the game's own translated labels.
- The king's name in dialogue is the game's translation (Roi Eryk, König Eryk...): the game gives the king no speech
  name, so Adventure Creator used his English object name.
- After moving to another place, the focus stays on the room instead of going to the Resource Panel (the inventory).
  While the king speaks, the arrows go over the dialogue lines as in any scene. The new place's Resource Panel no
  longer takes the focus like a newly opened window; Tab still reaches it.
- The status key (S) names the room in the mod's language.
- A message that ends with a full stop followed by Continue no longer has two full stops.

## 0.3.9

From a player's comments on audiogames.net:

- The mod's own messages are now in the game's language: Chinese, French, German, Russian, Polish, Japanese,
  Spanish, Italian and Portuguese (Brazil), besides English. Game terms use the game's own translation. The setting
  MessageLanguage (section Speech) can choose another language; auto follows the game. The translations were made
  for the mod and corrections from native speakers are welcome (files src/YesYourGraceAccess/Lang/*.txt).
- Screens with a label in front of a control (the Options screen: Resolution, Full screen, VSync, Music, Sound,
  Voices) now read as one item, for example "Resolution, 1920 x 1080, list", changed with Left and Right.
- When a conversation ends, or a dialogue line or choice replaces another, the room's item count is no longer
  announced. It is still announced when you move to the room yourself.

## 0.3.8

- One download: the zip now holds the installer, the mod and BepInEx 5.4.22 (32-bit). Extract it and run
  Install-YesYourGraceAccess.bat. BepInEx is installed only when the game does not have it yet.
- Uninstall-YesYourGraceAccess.bat removes the mod, and BepInEx too when the installer had installed it.

## 0.3.7

- E on a place of the map reads its Archives entry (the hearing it belongs to), in the game's language, without
  opening the Archives. Places without a hearing say so. The entry is not marked read.

## 0.3.6

From the 0.3.5 trail log (played to the end):

- Pigeon letters: the letter's window announcement cut off the letter. The letter is now read as part of the
  announcement: window name, letter, then the focused button.
- After pressing a button that starts a short scene (End Slides' Next fades the screen, then shows the next
  slide), the window's new texts are read when the scene ends. Before, only changes within 0.6 seconds were read.

## 0.3.5

- Alt+E: agents available now (generals, witches, hunters once hired, pigeons).
- Alt+S: supplies, as Alt+U.

## 0.3.4

From the 0.3.3 trail log:

- After Confirm on the map, the "General Sent!" message could open while the focus fell back to the room, which
  cannot be used during the scene; Enter on the throne did nothing until Tab found the message. When the room is
  the current area during a scene and a window with a button opens, the focus now goes to that window.
- C on the throne: C stands the king up and then walks to the exit; C pressed while he stands up is kept until he
  can walk (it was refused, and pressed again every week).
- Weekly summary: the Add and Minus buttons of the saved supplies now say what they do and how much is saved
  ("Save 10 supplies, saved 20 of 300"); the store was only drawn as crates.
- The log no longer warns of key conflicts with the inputs Fire1 to Fire3, which the game does not use.

## 0.3.3

From the 0.3.2 trail log (the needles and the crack in the Gardens):

- Enter on an inventory item such as the needles takes it in hand, and a second Enter puts it back; nothing said
  which, so it was put back before it could be used. Now "Needles in hand" and "Needles put back" are said, the item
  says "in hand", and while an item is in hand each person or object in the room says "Enter uses" it.

## 0.3.2

From the 0.3.0 trail log:

- Archive notifications named the entry of the previous notification. The game does not show a notification for
  every archive change (and drops waiting ones when the room changes), so the names fell one behind. Each name now
  goes with the game's own notification.
- D: use the nearest door of the room (Castle Wall top and bottom, Gardens). C uses the Gardens' door, as the
  Gardens have no exit.
- When a window opens with one that waits for you (the castle map with the hint "This is a map of your castle"),
  the focus goes to the one with a button that can be pressed, instead of the castle map's unavailable buttons.

## 0.3.1

- Reading order: two lists side by side were read mixed, a row of one and a row of the other (the weekly summary's
  Treasury and Upgrades). Each scrolling list is now read as one block with its heading: the weekly summary reads
  the Upgrades, then the Treasury; the Archives read the list of entries, then the details; the Allies the list of
  lords, then the rest; the Map the locations, then the explore windows.

## 0.3.0

New shortcut keys for the things used most (they press the game's own buttons):

- M: Map. L: Allies. G: Agents. O: Options. As the buttons on the resource panel do; if the game has not added a
  button yet, the key says so.
- N, twice: end the week with the Next Turn button. The first press asks, so a stray key does not end the week.
- C: walk to the nearest room exit, which opens the castle map.
- P: go to the first petitioner in the room. K: go to the throne.

## 0.2.9

- Timed dialogue choices (5 to 10 seconds in the game, for example at the wedding, in the siege and in the ritual)
  now wait for you: the mod stops their timer, so every answer can be heard. The announcement says so and names the
  answer the game would pick when time runs out; that answer stays in the list. Ctrl+Shift+T (config
  WaitForTimedChoices) turns this off to keep the game's timer.

## 0.2.8

From the 0.2.7 trail log:

- When a press opens buttons in the same area (on the map: the agent choice after Explore, then Cancel and Confirm
  after General), the focus moves to the first new button. Before, it stayed at the old place in the list, and
  Confirm had to be found by going up.
- Messages and labels that hold game values now say the value: the map's message after sending an agent was read as
  "[var:84]".

## 0.2.7

From the 0.2.6 trail log:

- Week 5, sending the General: on the Map, a location now says its name, whether it is explored, and that the Explore
  button follows. The Explore button (a magnifying glass without text) is named and comes right after its location.
  The agent choice and the confirmation are listed as their texts and buttons instead of one unavailable button.
- Q in weeks 5 to 7 says when the week cannot end before a free General is sent to a Radovian post, and how.
- The game's messages (Text Prompt) are no longer listed twice; their text is read with the Continue button.
- Enter while a scene plays (someone walking) says what the game is doing instead of "not now".
- Enter on plain text says it is text, instead of "not now".

## 0.2.6

From the 0.2.5 trail log:

- Archives: Enter on an entry reads its name and text (shown under DETAILS), also when the same entry is pressed again.
  The text was missed because the game writes it at the moment of the press, and the mod took its "before" picture of
  the screen just after. The picture is now taken before every press, for all buttons.
- The crown in the inventory (and any button that starts a scene) no longer says "unavailable" after the first press:
  the game locks the panel while the scene plays, which is not the result of the press.

## 0.2.5

From the 0.2.4 trail log ("the Archives cannot be reached"):

- Cause: in the Gardens in week 1 the game plays hide and seek. Cedani hides at the far left, outside the first screen,
  and the room list only held what was on screen, so she could not be found. The week was ended with Next Turn (the
  game allows it), which skipped the Throne Room scene that adds the Archives and Agents buttons to the resource panel.
- The room list now also holds people and objects in the part of the room the camera scrolls to when the king walks.
- Q in the Gardens says how many daughters are found (of 3) and not to end the week before that.
- A opens the Archives the way the Archives button does, also when the button is missing from the resource panel.
  Notifications of new entries say "Press A to read it in the Archives". The close button is named, and the section
  headings say whether they are open or closed.

## 0.2.4

From the 0.2.3 trail log:

- Dialogue review: Alt+Up / Alt+Down go over the lines of the current conversation, Alt+Left / Alt+Right over the words
  of a line, on every screen. While a scene or conversation plays, the plain arrows, Home, End and R do the same
  instead of moving in the room (the room cannot be used then).
- Speakers are named as the game shows them on screen: "Lord Etton" and "Peasant" instead of the game's internal
  names "Ransom" and "LostBelovedSon".
- "New Entry", "Entry Updated" and "Entry Completed" now say the entry's name and that it is in the Archives on the
  resource panel.
- When two windows open together, focus goes to the one drawn on top (the weekly summary opened under the game's
  first-time message, and focus went to the summary, whose Save and Continue could not be pressed yet).
- The castle map's close button is called "Close the castle map" instead of "Button"; the game's message window
  reads its text and calls its button "Continue" instead of "Whole Screen Button".

## 0.2.3

A general way out of being stuck, for every screen:

- Q now first says what the game is waiting for, worked out from the game engine's own state on any screen: a dialogue
  line that waits for Enter, an answer to choose, a scene that is still playing (and what it is doing: a line, a walk,
  a pause, a camera move), a tip the game shows, and which other areas have buttons. The week's tasks follow in normal
  play.
- When a dialogue line has waited for you for 8 seconds without a key press, the mod says "Press Enter to continue"
  once (config: WaitHints).
- Enter also clears a line that stays on screen during normal play, as a mouse click does.
- LogOutput.log now keeps a trail of what happens: scene, game state, open menus, running scenes and their current
  step, dialogue lines, and every Enter, Tab and Q with its result (config: TrailLog). A log alone now shows where a
  problem is, without a dump.

## 0.2.2

- New key V: goes straight to the king's inventory on the resource panel (the crown is kept there after you pick it up).
- Inventory items now say "inventory item" instead of "button".
- Items that enter or leave the inventory are announced, for example when the king picks up the crown.
- Q now says where the crown is: still in the room (pick it up while standing) or in the inventory (press V, Enter on it,
  then choose to wear it).

## 0.2.1

- Enter on a person now says "Talking to ..." and on an object "Using ..." (it said "Going to", but the king does not
  walk to petitioners: they come forward).
- The mod says when the king sits on the throne or stands up, and when he puts the crown on.
- Q explains how to put the crown on (Enter on the crown in the inventory, then choose to wear it).
- The petitioner is found also when the game's queue only knows the character by name (for example Audry in week 0).
- Fixed "petitioner waiting waiting" in Q. The debug dump also lists the petitioner queue.

## 0.2.0

Based on a study of the game's own data (scenes, menus and scripts), described in docs/GAME_NOTES.md.

- New key Q: what to do now. Petitioners waiting and who is first, whether to sit on the throne first, an unread
  letter, the family members or advisor you must see before the week can end (and where), optional conversations,
  advice from Audry, and when the Next Turn button can end the week.
- Room exits are in the room list ("Exit to the left, walk there to open the castle map"). Enter walks the king there,
  like a click on the floor. If he sits on the throne, the mod says to stand up first.
- The Throne says whether the king sits on it. The first petitioner says to sit on the throne first when he stands
  (petitioners only come forward while he sits).
- Audry says when she has advice. Aurelea, Lorsulia, Asalia, Cedani and Audry say "important matter" (blue icon) or
  "optional conversation" (green icon).
- Castle map rooms say "you are here", "important matter" and "optional conversation", as the icons show.
- Resource panel: the inactive Next Turn button says why it is inactive; the inventory scroll buttons are named; the
  invisible cover button is no longer listed.
- The debug dump also lists what to do and the room exits.

## 0.1.2

- Enter on a person or object in a room now does exactly what a left click does: with an inventory item selected,
  the item is used on it; otherwise its use action; otherwise it is looked at.
- S (status) also says the place you are in and when the week can end (Next Turn button shown).

## 0.1.1

- Rooms list only people and objects that are on screen, as a mouse player sees them.
- Petitioners are named with their place in line ("petitioner, first in line"); the person you are talking to is marked.
- The countdown bar under timed choices is read as seconds left, and is hidden when there is no countdown.
- Game menus are now recognised as the game's menus (they were read as unknown panels): correct titles, and the
  subtitle box is no longer a navigation area.

## 0.1.0

First complete version.

- Speech through Universal Speech (NVDA, JAWS, other screen readers, or SAPI), with braille.
- Keyboard navigation of every menu, window and panel, and of the people and objects in each room.
- Automatic reading of dialogue, choices, notifications, resource changes, the new week, petitioners, letters and messages.
- Readers for the weekly report, agents, lords, the kingdom map, the archives, the evidence table and the options.
- Speech history, debug dump, verbose log, and a log of unknown panels.
