# Checklist settings

Settings live in `BepInEx\config\com.dev.survivallog.checklist.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, where they take effect at once, or edit the file while the game is closed. Delete the file to get the defaults back.

Every setting is on when you install the mod.

## Codex

| Setting | Default | What it does |
| --- | --- | --- |
| `ShowLockedNames` | `true` | Shows the real name of every locked entry in the Survival Codex instead of `???`. |
| `ShowLockedIcons` | `true` | Shows the real icon of every locked entry instead of a black silhouette. Locked icons stay grey and dimmed, so you can still tell them from unlocked ones. |
| `ShowHowToGet` | `true` | When you click a locked entry, lists how to get it under the game's hint: where it is sold or found, which events, traps or plants give it, and what its recipe needs. |

With all three off, the Codex looks and works the way it does without the mod.

`ShowLockedNames` and `ShowHowToGet` read the game's data a few seconds after the game loads, and again when you change the language or switch between an Autumn and a Winter save. Until that's done, locked entries still show `???` and no list.
