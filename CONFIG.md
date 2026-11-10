# Checklist settings

Settings live in `BepInEx\config\com.dev.survivallog.checklist.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, or edit the file while the game is closed. Either way a change made while the game runs takes effect at once. Delete the file to get the defaults back.

Every setting is off until you turn it on.

## Codex

| Setting | Default | What it does |
| --- | --- | --- |
| `ShowLockedNames` | `false` | Shows the real name of every locked entry in the Survival Codex instead of `???`. |
| `ShowLockedIcons` | `false` | Shows the real icon of every locked entry instead of a black silhouette. Locked icons stay grey and dimmed, so you can still tell them from unlocked ones. |
| `ShowHowToGet` | `false` | When you click a locked entry, lists how to get it under the game's hint: where it is sold or found, which events, traps or plants give it, and what its recipe needs. |

With all three off, the Codex looks and works the way it does without the mod.

`ShowHowToGet` reads the game's data once, a few seconds after it loads, and again if you change the game's language. Until that is done a locked entry shows the game's hint and no list.
