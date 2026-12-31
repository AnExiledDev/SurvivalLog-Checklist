# Checklist

Makes the Survival Codex show what you haven't unlocked yet: the real name and icon of every locked entry, and how to get it.

All three parts are on when you install it. Turn off any you don't want under **Codex** in its settings (the Mod Manager's Mods screen, or the config file).

## Features

- **Names instead of ???** (`ShowLockedNames`): every locked entry shows its real name, in the grid and in the panel on the right.
- **Icons instead of silhouettes** (`ShowLockedIcons`): every locked entry shows its real icon. Locked icons are grey and dimmed, so you can still tell them from the ones you have.
- **How to get it** (`ShowHowToGet`): click a locked entry and a list under the game's hint says how to get it. With [Field Guide](https://github.com/AnExiledDev/SurvivalLog-FieldGuide) 0.3.0 or newer installed, the list ends with an `Open in Field Guide` link to the entry's page.
- **Read from your game**: the list is put together from the game's data while the game runs, so it matches the version you play.
- **Seven languages**: English, Chinese, Korean, Japanese, Russian, French and Spanish. Korean, Japanese, Russian, French and Spanish are machine translations and need Exiled's Toolkit 0.47.0 or later (0.53.1 for Spanish). The game has no French pack, so to get French, pick it in the Toolkit's `Language` setting.
- **Keep only what you want**: each part has its own setting. Changes apply at once, and turning them all off puts the Codex back exactly as it was.

## Which tabs are covered

Food, Dish, Plant, Prey, Craft, Furniture, Decor and Bartending.

| Tab | What "How to get it" lists |
| --- | --- |
| Food | Stores that sell it before the disaster, places where it is in containers or on the ground, camps, phone contacts and strangers that trade it, events and zombie waves that reward it, Aid Platform commissions, the plant to harvest and the food to cut up. |
| Dish | The ingredients of up to three recipes that make the dish, the Cooking proficiency level it needs, and the Survival Planning card, Codex milestone or recipe book that unlocks the recipe. |
| Plant | The seed it grows from, and where that seed comes from. |
| Prey | The traps that catch it, whether you can catch one running around, and anywhere else it turns up. |
| Craft | The materials, the Crafting, Defense, Planting or Trapping proficiency level the recipe needs, and the event, Survival Planning card, Codex milestone or recipe book that unlocks it. On a Winter save, a recipe sold in Furniture Planning shows its price in Survival Points, the recipes you need first and the level Furniture Planning wants, in place of the level lines. |
| Furniture | Where its package is sold before the disaster or found, and the workbench recipe that makes it with what that recipe needs. |
| Decor | What the game says about where the wallpaper or flooring comes from, and the workbench recipe that makes it with what that recipe needs. |
| Bartending | What goes in at the Bar Counter and how many of each, and how to serve the drink. |

## Known issues and limits

- The Codex search box still finds unlocked entries only. Use the Locked filter next to it to see what is missing.
- An event is named, but the list does not say when the event happens or which character gets it.
- Places are listed for every character together. A few items sit only in one character's containers.
- A few workbench recipes, such as robot parts, show their materials and nothing else, because the game's data does not say what unlocks them.
- Two foods (Food Supply Box and Cup of Hot Water) and the Fueled Stove have no source in the game's data, and their list says so.
- A place is listed even if the item is rare there. The list does not show odds.
- A recipe book is named, but the list does not say where to find the book.

Checklist adds nothing to your save and does not edit game files. You can remove it at any time.

## Requirements

- Survival Log 1.3.25706. Built for this version. A game update can break it until the mod is updated.
- The [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12), the BepInEx 6 (IL2CPP) build for the game.
- [Exiled's Toolkit](https://www.nexusmods.com/survivallog/mods/61) 0.19.0 or newer. Checklist does not load without it.
- Optional: [Field Guide](https://github.com/AnExiledDev/SurvivalLog-FieldGuide) 0.3.0 or newer, for the `Open in Field Guide` link.
- Optional: [Mod Manager](https://www.nexusmods.com/survivallog/mods/73). With it, you change the settings in game on its Mods screen, without opening the config file.

## Install

1. Install the [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12) (if no other mods were installed before, start the game once so BepInEx finishes setup, then quit).
2. Install Exiled's Toolkit: download `ExiledToolkit-x.y.z.zip` from [its latest release](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit/releases/latest) or from [Nexus Mods](https://www.nexusmods.com/survivallog/mods/61), and extract it into the game folder (the folder with `SurvivalLog.exe`).
3. Extract `Checklist-x.y.z.zip` into the game folder, merging the folders. `Checklist.dll` ends up in `BepInEx\plugins\`.
4. Everything is on from the start. To turn a part off, see [CONFIG.md](CONFIG.md).

## Uninstall

Delete `Checklist.dll` from the `BepInEx\plugins` folder. For a clean slate, also delete `BepInEx\config\com.dev.survivallog.checklist.cfg` and `BepInEx\checklist.log`.

## Troubleshooting

Check `BepInEx\LogOutput.log` for `===== Checklist 0.1.7 started`. The same lines are in `BepInEx\checklist.log`, which survives restarts.

If the Codex looks the same as before, make sure at least one of the three settings is `true`. If icons show but names or the list do not, look for `the guide is ready` in the log. Names and the list are put together a few seconds after the game loads.

## Feedback and bug reports

Found a bug, have an idea, or a line in the list is wrong? Come say hi in the [unofficial modding Discord for Survival Log](https://discord.gg/pDrQtqbZgb). When reporting a bug, attach `BepInEx\LogOutput.log` and `BepInEx\checklist.log`.

To reach me directly, message `exiled.dev` on Discord. You can find me in the [unofficial modding Discord](https://discord.gg/pDrQtqbZgb) and the [official Survival Log Discord](https://discord.gg/MZGg4gQAUe). I'm also on X as [@AnExiledDev](https://x.com/AnExiledDev).

## Build

This is a BepInEx 6 IL2CPP plugin. It compiles against BepInEx, the game's IL2CPP interop assemblies and Exiled's Toolkit, so a game install with BepInEx set up and started once is required. Those assemblies are not part of this repo. The .NET 8 SDK is required.

```
dotnet build src/Checklist -c Release -p:GameDir="C:\path\to\Survival Log" -p:ToolkitDll="C:\path\to\ExiledToolkit.dll"
```

`GameDir` is the game folder and `ToolkitDll` is a built `ExiledToolkit.dll`. The defaults in the project file are local paths you will almost certainly need to override. The output DLL is at `src\Checklist\bin\Release\Checklist.dll`.

The unit tests cover how the list is put together and the Codex page script, and need nothing from the game:

```
dotnet test tests/Checklist.Tests
```

## License

MIT. Copyright (c) 2026 AnExiledDev. See [LICENSE](LICENSE).
