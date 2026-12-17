# Icons, sounds, scenes and translations

Everything in your Godot project ends up in your mod's `.pck`. When the game starts, the pck's files appear
at the same `res://` paths as in your project.

## The res:// rules

- **A mod can add files, never replace them.** If a path already exists (in the game or a mod loaded earlier),
  the original stays. So you can't reskin the game's own icons, and two mods can't fight over a file.
- **Keep your files under `res://mods/<mod_id>/`**: scripts, scenes, sounds, translations, anything.
  The only exceptions are the paths the game looks up by convention (icons and sounds below), which you
  make unique by prefixing ids and file names with your mod id.
- **Only `res://` can be loaded**: `user://`, absolute paths and `..` are refused, and so is GDScript (use C# scripts).
  See [Sandbox](SANDBOX.md).
- Refer to resources by **path** (`res://mods/my_mod/...`), not by `uid://`: your mod's UIDs aren't known to the game.
  Godot saves both in scenes, and the path is used when the UID is unknown.

## Icons

Because of how I wrote placeholder stuff in the base game, every icon is an emoji until an image exists at its path. Drop a PNG (128×128 should work well, or something else with a squared aspect ratio) in your project:

| Content | Path |
|---------|------|
| Game | `res://assets/icons/games/<game id>.png` |
| Boon | `res://assets/icons/boons/<item id>.png` |
| Event | `res://assets/icons/events/<IconName>.png` (`IconName` defaults to the event id) |
| Challenge (malus) | `res://assets/icons/challenges/<nerf id>.png` |
| Challenge run | `res://assets/icons/challenge_runs/<challenge id>.png` |

Boons, challenges and conditions can also point anywhere with `IconPath`:

```csharp
public override string IconPath => "res://mods/my_mod/icons/piggy.png";
```

For `StatCondition`s, pass `iconPath:` to the constructor.

The example mod ships `assets/icons/games/sdk_coinflip.png`.

## Sounds

`needyrolls.Audio.AudioManager.PlaySfx("name")` plays `res://audio/sfx/<name>.ogg` (or `.wav`, `.mp3`) on the SFX
bus, with the player's volume. Ship yours as `res://audio/sfx/my_mod_ding.ogg` and play `"my_mod_ding"`.
The game's own sound names (`tick`, `buy`, `win`, `lose`, `push`, `error`) work too; missing sounds are silently skipped.

For anything fancier, add your own `AudioStreamPlayer` with `Bus = "SFX"` to your game's node.

## Scenes

Make scenes in the Godot editor, under `res://mods/<mod_id>/`. Your C# scripts work in them: the game registers
your mod's classes before anything is loaded. Load them like in any other Godot project:

```csharp
var popup = GD.Load<PackedScene>("res://mods/my_mod/ui/popup.tscn").Instantiate<Control>();
```

A game can use a scene as its whole UI with `ScenePath` (see [Games](GAMES.md#using-a-scene-instead-of-code)).

## Translations

The game is translated gettext-style; the English text is the key, and translations refer to that to fetch their versions. To translate your mod:

1. Wrap your texts in `Loc.T("...")` (`using needyrolls.Core;`). Put changing values in placeholders:
   `Loc.T("+{0} RLC.", amount)`, never `$"..."`.
2. Write a `.po` file per language in `res://mods/<mod_id>/locale/` (Poedit makes this easy):

   ```po
   msgid ""
   msgstr ""
   "Language: fr\n"
   "Content-Type: text/plain; charset=UTF-8\n"

   msgid "Lucky Penny"
   msgstr "Pièce porte-bonheur"
   ```

3. List them in `mod.json`: `"translations": ["res://mods/my_mod/locale/fr.po"]`.

Untranslated texts show in English. The game currently ships English (`en`) and French (`fr`). I might do more later, but probably not.
