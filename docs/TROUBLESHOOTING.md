# Troubleshooting

## Building

**`Couldn't find needy-rolls.dll`**
The build can't find the game. Set `SlotrunnerGameDir` (or `SlotrunnerGameDll`) in `Slotrunner.local.props` at the
SDK root. See [Getting started](GETTING_STARTED.md#2-tell-the-build-where-things-are).

**`The imported project "...Slotrunner.Mod.targets" was not found`**
The mod folder isn't inside the SDK folder. Move it into `mods/`, or copy `Slotrunner.Mod.targets` (and your
`Slotrunner.local.props`) into a parent folder of the mod.

**`Godot didn't export <id>.pck` / `godot: command not found`**
Set `GodotPath` in `Slotrunner.local.props` to the Godot 4.7 **.NET** executable (on Windows, the `_console.exe` one).

**`This project contains C# files but no solution file was found`**
The `.sln` next to the `.csproj` is missing or renamed. Its name must be the mod id.

**`The type or namespace name 'needyrolls' could not be found`**
Same as the first one: the game's dll wasn't referenced.

**The Godot editor says the C# assembly couldn't be loaded**
Build once (`dotnet build`, or the hammer in the editor). The `.csproj` name, `project/assembly_name` in
`project.godot` and the mod id must all be the same.

## Loading (Mods screen)

| Message | Fix |
|---------|-----|
| `No mod.json found` | The folder in `mods/` must directly contain `mod.json`, not a sub-folder. |
| `Bad mod.json: ...` | JSON syntax, or an invalid id (lowercase letters, digits, underscores). |
| `Made for a newer version of Slotrunner` | Update the game, or lower `api_version` if you didn't use anything new. |
| `Not used: Another copy is used instead` | Two mods share an id. Command-line wins over local, local over Workshop. |
| `Missing, disabled or broken dependency` | Install / enable the mods listed in `dependencies`. |
| `Could not load file or assembly ...` | A library your mod uses isn't shipped. Add it with `<ModExtraFile>`. |
| `... must be a file inside the mod's folder` | `assembly` / `pck` in mod.json must be file names in the mod's folder. |
| `... contains GDScript, which mods can't use` (or `HTTPRequest`, `LinkButton`...) | Your pck has something the sandbox refuses: see [Sandbox](SANDBOX.md#your-pck). |
| `... .gd files aren't allowed in mods` | Use C# scripts. |
| `Blocked by the sandbox: X` (mod in red) | Your code used something mods can't use: see [Sandbox](SANDBOX.md). The call threw a `SecurityException`. |
| `Method not found` / `TypeLoadException` | The game changed a class you use since you built the mod: rebuild against the current game. |

The full error and stack trace should be in `godot.log` (paths in [Getting started](GETTING_STARTED.md#5-the-edit--build--test-loop)).

## In game

**My content doesn't show up**
- The Mods screen lists what was found ("1 game, 2 events..."). If something is missing there: is the class
  `public`, not `abstract`, with a parameterless constructor? Is the id unique? (`godot.log` should warn about skipped content.)
- Boons with `RequiredGame` only appear while that game is installed. Events with `CanOccur` returning false never show.
- Content with an `UnlockKey` stays hidden until the profile has unlocked it.
- Test games in Free Play, which installs every game. If your game isn’t here, it might be something with reflection or your game’s class.

**My icon doesn't show**
Check the path and the id (see [Assets](ASSETS.md#icons)), and that the PNG was imported. Open the project in the
Godot editor once, or run `ModPackage`, which imports before exporting.

**I changed the code but nothing changed**
Run `ModInstall` again and restart the game. Mods load at startup only. Also check that no other copy of the
mod with the same id wins (see "Not used" above).
