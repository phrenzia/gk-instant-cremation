# GK Instant Cremation (Graveyard Keeper mod)

A BepInEx 5 plugin that makes burning a body instant (about half a second instead of 20 seconds), in both the Wall Crematorium and on the pyre. The burnt pyre also clears away at once.

Everything else is unchanged: a burn needs the same fuel or wood and drops the same ash, salt and paper. A body that is already burning when you load your save finishes right away.

## Settings

`BepInEx/config/gkinstantcremation.burn.cfg`: `Enabled` (default on).

## Install

1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) (x64) into the Graveyard Keeper folder and run the game once.
2. Build with `dotnet build -c Release` (set `GameDir` if your game isn't in the default Steam folder). The build copies `GKInstantCremation.dll` into `BepInEx/plugins/GKInstantCremation`.
