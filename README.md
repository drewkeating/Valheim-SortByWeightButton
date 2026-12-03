# SortByWeightButton

BepInEx plugin for Valheim. Adds a W button under [Quick Stack Store](https://thunderstore.io/c/valheim/p/Goldenrevolver/Quick_Stack_Store_Sort_Trash_Restock/)'s S button that sorts your inventory by weight (heaviest first, from the bottom-left slot), and adds hover text to the S, R, Q and favorite buttons. See `package/README.md` for what it does and its settings.

## Build
Needs Valheim and a BepInEx install (a Gale/r2modman profile works) for reference assemblies, and a C# compiler (Visual Studio Build Tools Roslyn `csc.exe`).

```powershell
./build.ps1                 # builds dist/SortByWeightButton.dll
./build.ps1 -Package        # also builds dist/Scooby_Drew902-SortByWeightButton-<version>.zip (Thunderstore layout)
./build.ps1 -ValheimDir 'D:\Steam\steamapps\common\Valheim' -BepInExDir '<profile>\BepInEx'
```

## Layout
- `src/SortByWeightButton.cs` - the whole plugin
- `package/` - manifest.json, README.md, CHANGELOG.md, icon.png for publishing
- `build.ps1` - build + package script

Plugin ID: `scooby_drew902.valheim.sortbyweightbutton`.

Quick Stack Store is reached by reflection (nothing is compiled against it), so the plugin builds without it and does nothing if its internals change.

## License
GPL-3.0. See `LICENSE`.
