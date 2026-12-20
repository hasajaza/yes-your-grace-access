# Yes, Your Grace Access

A screen reader accessibility mod for Yes, Your Grace (Windows). It speaks through NVDA, JAWS, other screen readers
or SAPI, shows text on a braille display, and lets you play the whole game with the keyboard: petitions, dialogue,
the castle and world maps, the Archives, letters, agents, allies, the weekly summary and the ending.

It only reads the game and uses the game's own buttons; it does not change the game. The one exception is optional:
timed dialogue choices wait for you (Ctrl+Shift+T gives back the game's timer).

Tested with the GOG version (32-bit) from start to finish. The Steam version should be the same game, but it has
not been tested; reports are welcome.

## Requirements

- Yes, Your Grace for Windows.
- BepInEx 5 for 32-bit games (BepInEx_x86 5.4.x), from https://github.com/BepInEx/BepInEx/releases.
  Unzip it into the game folder (next to `Yes, Your Grace.exe`), start the game once, then close it.

## Install

1. Download both files into your Downloads folder:
   - https://github.com/hasajaza/yes-your-grace-access/raw/main/dist/YesYourGraceAccess.zip
   - https://github.com/hasajaza/yes-your-grace-access/raw/main/dist/Install-YesYourGraceAccess.bat
2. Run Install-YesYourGraceAccess.bat. It finds the game (GOG or Steam), copies the files and keeps
   your settings. Run it with `uninstall` to remove the mod. If it cannot find the game, run it with the game
   folder: `Install-YesYourGraceAccess.bat "D:\Games\Yes, Your Grace"`.

Manual install: copy `BepInEx\plugins\YesYourGraceAccess.dll` from the zip into the game's `BepInEx\plugins` folder
and the speech DLLs from the zip next to `Yes, Your Grace.exe`.

When the game starts you hear "Yes, Your Grace Access version X loaded".

## Keys

See docs/KEYS.md, or press F1 in the game. In short: arrows move, Enter activates, Tab changes area, R repeats,
Ctrl+R reads everything, T details, I character information, S status, Q what to do now. Shortcuts: A Archives,
M map, L allies, G agents, O options, N twice ends the week, C walks to the castle map, D door, P petitioner,
K throne, V inventory, E the Archives entry of a map place. Alt+G, Alt+S, Alt+A, Alt+H, Alt+E, Alt+W: gold,
supplies, army, happiness, agents, week. Space stays the game's fast-forward; Escape is the game's menu.

## Settings

`BepInEx\config\com.hasajaza.yesyourgraceaccess.cfg` is created at the first start. It holds all keys, what is read
automatically, verbosity, braille and debug options.

## Reporting a problem

Open an issue and attach `BepInEx\LogOutput.log` (lines start with `[YYGAccess]`). If a screen is read wrongly,
also attach a dump made with Ctrl+Shift+D on that screen (`BepInEx\YesYourGraceAccess_dump_<date-time>.txt`).

## Known limits

- Pictures without text (comic panels, the map image) cannot be described beyond their texts and names.

## Building

The game's assemblies are not included. Copy the DLLs from `Yes, Your Grace_Data\Managed` of your own copy of the
game into `lib/game`. Then:
`dotnet build src/YesYourGraceAccess/YesYourGraceAccess.csproj -c Release`
(BepInEx and HarmonyX come from nuget.bepinex.dev). docs/GAME_NOTES.md describes how the game works and how the mod
reads it.

## Credits

Speech through Universal Speech by Quentin Cosendey (license in `lib/speech`).
