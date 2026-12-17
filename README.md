# Slotrunner Mod SDK

Make new casino games, boons, events, challenges, challenge runs and Fun Pak games for **Slotrunner**, and share them on the
Steam Workshop.

A mod is a small Godot 4.7 .NET project. You write C# against the game's own classes, the same way the game's
built-in content is written. Building it gives you a folder the game loads at startup:

```
my_mod/
  mod.json        name, version, author... (docs/MANIFEST.md)
  my_mod.dll      your C# code
  my_mod.pck      your resources: icons, sounds, scenes, translations (Godot resource pack)
  preview.png     optional, Workshop thumbnail
```

## What you need

| Tool | Version | Why |
|------|---------|-----|
| Slotrunner | latest | your mod is compiled against the game's `needy-rolls.dll` (it was the game’s codename and i got too lazy to change it) |
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.0 or newer | compiles the mod |
| [Godot .NET](https://godotengine.org/download) | **4.7.x .NET** (the game's version) | exports the `.pck`, edits scenes |
| An IDE (optional) | Rider, VS Code + C# Dev Kit, Visual Studio | autocompletion; the game's doc comments come with it |

## Quick start

```sh
# 1. Build and install the example mod (Coin Flip game + events + challenges)
cd examples/sdk_examples
dotnet build -t:ModInstall

# 2. Start Slotrunner, open Mods: "SDK Examples" is listed. Coin Flip can show up in your runs.

# 3. Make your own mod (from the SDK folder)
dotnet new install ./template
dotnet new slotrunner-mod -n my_mod -o mods/my_mod
cd mods/my_mod
dotnet build -t:ModInstall
```

If the build can't find the game or Godot, tell it where they are in `Slotrunner.local.props`. See
[Getting started](docs/GETTING_STARTED.md).

## Contents

```
Slotrunner.Mod.targets          build logic shared by every mod (compile, export pck, package, install)
Slotrunner.local.props.example  per-machine paths: copy it to Slotrunner.local.props
template/                       "dotnet new slotrunner-mod" template: an empty mod with one event
examples/sdk_examples/          the example mod
  mods/sdk_examples/CoinFlipGame.cs   a complete casino game
  mods/sdk_examples/CoinFlipBoons.cs  two boons for it
  mods/sdk_examples/Events.cs         two events
  mods/sdk_examples/Challenges.cs     a challenge (malus) and a challenge run
  mods/sdk_examples/RegretTower.cs    a Fun Pak game: losses, minigames, saves, online store
  mods/sdk_examples/CafeExample.cs    a regular and an item for the Losers' Café
  mods/sdk_examples/SdkExamplesMod.cs optional entry point
  assets/icons/games/sdk_coinflip.png the game's icon, shipped in the pck
docs/
```

## Documentation

1. [Getting started](docs/GETTING_STARTED.md): setup, building, testing, the edit-build-test loop
2. [Mod format](docs/MANIFEST.md): `mod.json`, the files in a mod, how the game loads them
3. [Games](docs/GAMES.md): making a casino game
4. [Content](docs/CONTENT.md): boons, events, challenges, challenge runs, conditions and every hook
5. [Fun Pak games](docs/FUN_PAK.md): entries of the Fun Pak menu, sharing data online, and the Losers' Café
6. [Assets](docs/ASSETS.md): icons, sounds, scenes, translations, and the `res://` rules
7. [Publishing](docs/PUBLISHING.md): uploading to the Steam Workshop and updating your item
8. [Sandbox](docs/SANDBOX.md): what mod code can and can't use
9. [Troubleshooting](docs/TROUBLESHOOTING.md)

## Recommendations

- **Prefix every id with your mod id** (`my_mod_lucky_dice`): content with an id that's already taken is skipped, so you should make sure it’s something relatively unique.
- **Put your files under `res://mods/<mod_id>/`**, except icons, which go at the game's icon paths
  (see [Assets](docs/ASSETS.md)). A mod can add files but never replaces the game's.
- Mods run in a sandbox: no files, network or OS access, and nothing outside `res://` (see [Sandbox](docs/SANDBOX.md)). Still, don't ship anything you wouldn't run yourself. Don’t be a dick. I don’t want to be sued.
