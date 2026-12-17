# Mod format

## Files

A mod is a folder. The SDK build produces it in `dist/<mod_id>/`:

| File | Required | Content |
|------|----------|---------|
| `mod.json` | yes | the manifest, below |
| `<mod_id>.dll` | no | your compiled C# code. Without it, the mod only adds resources. |
| `<mod_id>.pdb` | no | debug symbols: stack traces in the log show your file names and line numbers |
| `<mod_id>.pck` | no | a Godot resource pack: everything in your Godot project (icons, sounds, scenes, translations...) |
| `preview.png` / `.jpg` / `.gif` | no | Workshop thumbnail (square, under 1 MB). Not loaded by the game. |
| other `.dll` files | no | libraries your code uses. Add them with `<ModExtraFile Include="path/lib.dll" />` in your `.csproj`. |

## mod.json

```jsonc
{
  "id": "my_mod",                  // required. Lowercase letters, digits, underscores. Never change it after publishing.
  "name": "My Mod",                // required. Shown in the Mods screen, and the Workshop title on the first upload.
  "version": "1.2.0",              // free text, shown in the Mods screen
  "author": "me",
  "description": "What it adds.",  // Mods screen, and the Workshop description on the first upload
  "api_version": 1,                // modding API you built against (see below)

  "assembly": "my_mod.dll",        // default: <id>.dll if it exists
  "pck": "my_mod.pck",             // default: <id>.pck if it exists
  "translations": ["res://mods/my_mod/locale/fr.po"],
  "dependencies": ["other_mod"],   // ids of mods that must load before this one

  "funpak_server": "",             // https address of your own Fun Pak server. Default: the one the player picked (FUN_PAK.md).
  "tags": ["Funny"],               // extra Workshop tags
  "workshop_id": 0,                // Workshop item to update (see PUBLISHING.md). 0 = automatic.
  "change_note": "Fixed the dice." // sent with the next Workshop upload. Default: "Version <version>".
}
```

Comments and trailing commas are allowed. Unknown fields are ignored.

`assembly` and `pck` are file names inside the mod's folder (no absolute paths, no `..`), with the `.dll` / `.pck`
extension. When `assembly` or `pck` is set explicitly and the file is missing, the mod fails to load. When they're left out,
missing files are fine (a code-only or resources-only mod).

## api_version

The game has a modding API version (currently **1**). It goes up when an update changes the game's classes in a
way that breaks existing mods. A mod whose `api_version` is higher than the game's is refused ("update the game").
Mods with a lower version still load. If they use something that changed, they fail with an error in the Mods screen.

## Where the game finds mods

At startup, in this order:

1. `--mod=<folder>` command-line arguments (testing).
2. Folders in `user://mods/` (local installs, what `ModInstall` does).
3. Steam Workshop items the player is subscribed to.

When two copies have the same id, the first one found is used and the others show as "Not used". So a local
copy wins over the Workshop one, and you can test an update before uploading it.

Players can turn mods on and off in the Mods screen. Changes apply after a restart (the screen has a "Restart now" button).

## How a mod is loaded

1. The pck is checked (no GDScript, no `HTTPRequest` / `LinkButton` / `FileDialog` nodes: see [Sandbox](SANDBOX.md#your-pck)),
   then mounted. **It can only add files**: a path that already exists in the game (or in a mod loaded
   earlier) keeps its original content.
2. The `translations` are added to the game's translation server.
3. The dll is loaded into the [sandbox](SANDBOX.md) and its Godot classes are registered, so scenes in your pck can use your scripts.
4. Every class deriving from `needyrolls.Modding.SlotrunnerMod` is created and its `OnLoad()` runs.
5. Later, when the game lists content, your classes are found exactly like the built-in ones: any non-abstract
   subclass of `Item`, `ChallengeNerf`, `StreamEvent`, `ChallengeMode`, `FunPakApp`, `FunPakUpgrade`, `CafeContent` with a parameterless constructor, and any
   `CasinoGame` with a `[CasinoGameInfo]` attribute.

Content whose id is already used (by the game or a mod loaded earlier) is skipped, with a warning in the log.
So is content whose constructor throws.

Mods load in folder order, dependencies first. A mod whose dependency is missing, disabled or broken doesn't load.
Another mod's classes can be used directly: add a reference to its dll in your `.csproj` with `<Private>false</Private>`,
and list it in `dependencies`.

## Entry point (optional)

```csharp
using needyrolls.Modding;

public sealed class MyMod : SlotrunnerMod
{
    public override void OnLoad()
    {
        // Info.Id, Info.Folder (OS path of the mod folder), Info.Manifest...
        Godot.GD.Print($"{Info.Name} loaded");
    }
}
```

`OnLoad` runs at boot, before the main menu and before any content is listed. Use it for setup that isn't
content: reading a config file with `Info.ReadText("config.json")` (mods can't use `System.IO`), subscribing to static events...
