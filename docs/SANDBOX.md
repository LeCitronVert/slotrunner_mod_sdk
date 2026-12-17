# The sandbox

Mods come from strangers on the Workshop, so the game runs them in a sandbox (following
[Steam's Workshop security guidelines](https://partner.steamgames.com/doc/features/workshop/readytouse)).
Your code uses the game's classes and Godot like any C# project. It just can't touch the player's computer,
the network, or the game's internals.

When your mod uses something it isn't allowed to, that call throws a `System.Security.SecurityException`
("Mods aren't allowed to use X"). The Mods screen then shows your mod in red with "Blocked by the sandbox: X",
and `godot.log` has the full stack trace. Nothing else happens, so you can catch the exception and carry on.

## What you can use

- **The game's classes**: everything `public` or `protected` (content, hooks, `RunState`, `CasinoGame`, UI helpers,
  `Loc`, `AudioManager`...), except what's listed below.
- **Godot**: nodes, controls, resources, math, tweens, timers, signals, `GD.Load` / `ResourceLoader.Load` of `res://`
  paths, input, audio, animation... Except what's listed below.
- **.NET**: collections, LINQ, strings, `Math`, `Random`, `Task` / `async`, `Regex`, JSON (`System.Text.Json`),
  reflection on what you're allowed to use.
- **Your own files**: `Info.ReadText("config.json")` reads a file from your mod's folder (subfolders are fine, `..` isn't).
- **Other mods**: the classes of mods you list in `dependencies`, and libraries you ship with `<ModExtraFile>`
  (they run in the sandbox too).

## What you can't

| Area | Blocked |
|------|---------|
| Files | `System.IO.File` / `Directory` / `FileStream`..., Godot's `FileAccess`, `DirAccess`, `ConfigFile`, `Image.Save*` / `Image.Load`, `ResourceSaver`, and any Godot method that takes a file path (`LoadFromFile`, `SaveToWav`, `ChangeSceneToFile`...). Use `Info.ReadText` for your own files and `GD.Load` for resources in your pck. |
| Loading resources | Anything outside `res://` (`user://`, absolute paths, `..`). GDScript files. |
| Network | The Fun Pak's client (`needyrolls.FunPak.Net`): use `FunPakApp.Online` instead. `HttpClient`, sockets, Godot's `HTTPRequest`, `HttpClient`, `StreamPeerTcp`, `PacketPeerUdp`, `WebSocketPeer`, `ENet`, WebRTC, UPnP, `IP`. |
| The OS | `Process`, environment variables, `Environment.Exit`, Godot's `OS`, `DisplayServer`, `LinkButton`, `FileDialog`. |
| Code loading | `Assembly.Load`, `AssemblyLoadContext`, `System.Reflection.Emit`, native libraries / P/Invoke, `unsafe` code, Godot's `GDScript`, `Expression`, `ClassDB`, script languages, GDExtensions. |
| Calls by name | `GodotObject.Call` / `CallDeferred` / `Callv` / `Set` / `SetDeferred` / `SetIndexed` / `SetScript`, `new Callable(object, "method")`, `Node.PropagateCall` / `Rpc*`, `SceneTree.CallGroup*` / `SetGroup*`. Use the C# members directly, and `Callable.From(...)` / C# events for signals. |
| Decoders that build objects | `GD.StrToVar`, `GD.BytesToVar*`, `Json.ToNative`, `Marshalls`. |
| Engine internals | `Engine` (except `TimeScale`, `GetMainLoop`, `GetFramesPerSecond`, `GetProcessFrames`, `GetPhysicsFrames`, `IsEditorHint`), `ProjectSettings`, `ResourceUid`, resource loaders / savers, `Resource.ResourcePath` / `TakeOverPath`, Godot's interop internals. |
| The game | `needyrolls.FunPak.Internal` (the player's Fun Pak save and account), `needyrolls.Platform` (Steam, Workshop, store, duels, rich presence), `WorkshopPublisher`, `DevMenu`, `ModLoader.LoadAll` / `SetEnabled`, `Profile.Load` / `Save` / `UnlockAchievement` / `ResetAchievements` / `UnlockEverything` / `RecordRun`, `Settings.Load` / `Save`, setting `Settings.DiscordPresence`. |

## Your pck

Before mounting your `.pck`, the game checks it and refuses the mod if it contains:

- GDScript: `.gd` files, or scripts built into a scene or resource ("Built-in Script" in the editor);
- `HTTPRequest`, `LinkButton` or `FileDialog` nodes, or anything else whose content says `GDExtension`;
- native libraries (`.dll`, `.so`, `.dylib`, `.exe`...);
- encrypted entries, entries that remove files, or compressed resources (Godot's exports don't make those).

The check looks for those class names anywhere in your files, so a file that just contains the text `GDScript` or
`HTTPRequest` (in a name, a label...) is refused too: rename it.

## In your mod.json

`assembly` and `pck` must be files inside your mod's folder: no absolute paths, no `..`, no links.
`translations` must be `res://` paths.
