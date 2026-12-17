# Getting started

## 1. Install the tools

- **Slotrunner** (Steam).
- **.NET SDK 10.0 or newer**: `dotnet --version` should work in a terminal.
- **Godot 4.7 .NET**: the ".NET" download, not the standard one. It must be the game's version (4.7.x). Patch version technically shouldn’t matter.

## 2. Tell the build where things are

The build looks for:

| What | Default | Property |
|------|---------|----------|
| The game (for `needy-rolls.dll`) | Steam's default library: `C:\Program Files (x86)\Steam\steamapps\common\Slotrunner`, `~/Library/Application Support/Steam/steamapps/common/Slotrunner`, `~/.local/share/Steam/steamapps/common/Slotrunner` | `SlotrunnerGameDir` (or `SlotrunnerGameDll`) |
| Godot | `$GODOT` environment variable, then `/Applications/Godot_mono.app` / `/Applications/Godot.app` on macOS, then `godot` on the PATH | `GodotPath` |
| The game's mods folder | `user://mods` of Slotrunner (see below) | `SlotrunnerModsDir` |

If the game is in another Steam library, or Godot is somewhere else, copy `Slotrunner.local.props.example` to
`Slotrunner.local.props` (next to it, in the SDK root) and set the paths you need. That file applies to every mod in the SDK.

To find the game folder: Steam > right-click Slotrunner > Manage > Browse local files.

The mods folder (`user://mods`) is:

| OS | Path |
|----|------|
| Windows | `%APPDATA%\Godot\app_userdata\Slotrunner\mods` |
| macOS | `~/Library/Application Support/Godot/app_userdata/Slotrunner/mods` |
| Linux | `~/.local/share/godot/app_userdata/Slotrunner/mods` |

The in-game **Mods** screen has an "Open mods folder" button.

## 3. Build the example

```sh
cd examples/sdk_examples
dotnet build -t:ModInstall
```

This compiles the code, exports `sdk_examples.pck` with Godot, assembles `dist/sdk_examples/` and copies it into the
mods folder. Start Slotrunner, open **Mods**, and "SDK Examples" should read "1 game, 2 boons, 2 events, 1 challenge, 1 challenge run".

To find the content in a run: play **Free Play** (every game installed, Coin Flip included), or the **Heads I Win**
challenge run in Challenges. The events and the challenge show up in endless runs like the built-in ones.

## 4. Create your mod

From the SDK root:

```sh
dotnet new install ./template                      # once
dotnet new slotrunner-mod -n my_mod -o mods/my_mod
```

- The name becomes the **mod id**: lowercase letters, digits and underscores only (`my_mod`, not `MyMod`).
  It names the `.csproj`, the `.dll`, the `.pck` and the `mods/my_mod/` resource folder, and is the namespace of the template code.
- Keep the mod **inside the SDK folder** (e.g. `mods/`): its `.csproj` looks for `Slotrunner.Mod.targets` in its parent folders.
- Then edit `mod.json` (name, author, description) and replace `HelloEvent.cs` with your content.

## 5. The edit / build / test loop

| Command (in the mod folder) | Does |
|------------------------------|------|
| `dotnet build` | Compiles only. Fast; use it to check for errors. |
| `dotnet build -t:ModPackage` | Compiles, exports the pck, assembles `dist/<mod_id>/`. |
| `dotnet build -t:ModInstall` | `ModPackage`, then copies the result into the mods folder (replacing the previous copy). |
| `dotnet publish` | Same as `ModInstall`. |

**From an IDE:** both run `ModInstall` through a publish.
- **Rider**: pick **Install mod** in the run configurations dropdown (shared in `.run/Install mod.run.xml`), then Run.
- **Visual Studio**: right-click the project > **Publish** > **Mod** (`Properties/PublishProfiles/Mod.pubxml`).

Mods load when the game starts: **restart Slotrunner after every install.**

To test without installing, start the game with `--mod=<folder>` (it can be repeated). The folder wins over any
installed copy with the same id:

```sh
# Steam: Slotrunner > Properties > Launch options
--mod="C:\Users\me\slotrunner_mod_sdk\mods\my_mod\dist\my_mod"
```

Errors show in the Mods screen. Godot's log has the details (the stack trace of a failing mod is printed there):

| OS | Log |
|----|-----|
| Windows | `%APPDATA%\Godot\app_userdata\Slotrunner\logs\godot.log` |
| macOS | `~/Library/Application Support/Godot/app_userdata/Slotrunner/logs/godot.log` |
| Linux | `~/.local/share/godot/app_userdata/Slotrunner/logs/godot.log` |

`GD.Print` from your code ends up there too.

## 6. Using the Godot editor

Open the mod folder (the one with `project.godot`) in Godot 4.7 .NET to create scenes, import icons and sounds, or
edit translations. The mod can't run from the editor: it's only half a game. Build and start Slotrunner to test it.

Click **Build** in the editor (hammer icon) after changing C# code, so scenes see your latest classes.

## Next

- [Games](GAMES.md), [Content](CONTENT.md), [Assets](ASSETS.md)
- The game's classes are documented in IntelliSense: hover anything from `needyrolls.*`.
