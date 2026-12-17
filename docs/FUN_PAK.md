# Fun Pak games

The Fun Pak is the menu of extras players unlock by losing $10,000. Mods can add entries to it: they show up there with the
game's own, for players who have the mod. The complete example is `examples/sdk_examples/mods/sdk_examples/RegretTower.cs`.

## An entry

```csharp
using needyrolls.FunPak;

public sealed class MyApp : FunPakApp
{
    public override string Id => "my_mod_thing";            // prefix it with your mod id
    public override string Title => "My Thing";
    public override string Description => "What it does.";
    public override string Emoji => "🎈";                   // or res://assets/icons/funpak/my_mod_thing.png
    public override FunPakScreen CreateScreen() => new MyScreen();
}

public partial class MyScreen : FunPakScreen                // a Godot control: partial
{
    protected override string Title => "My Thing";
    protected override GameIcon Icon => new("🎈");
    protected override void Build() => Window.Content.AddChild(Text("Hello, loser."));
}
```

| Member | Default | Meaning |
|--------|---------|---------|
| `Group` / `Order` | `Games` / 100 | Section of the menu (`People`, `Modes`, `Games`, `Shop`) and position in it |
| `IsUnlocked`, `UnlockHint` | unlocked | Locking |
| `PublicStats()`, `DescribeStat(key, value)` | none | Progress shown on the player's public profile: numbers, five at most. Prefix the keys. |

`FunPakScreen` is one window with the losses in its title bar and a Back button. Fill `Window.Content`. It comes with
`Text`, `MakeButton`, `Row`, `Column`, `ScrollList`, `Ask` (a dialog) and `Pay`.

## Losses

Players pay with the money they lost in normal runs: `Losses.Balance`, `Losses.TrySpend(amount)`, `Losses.PayBack(amount)`.
In a screen, `Pay(amount)` does it and tells the player when it's too much. Be fair: 10,000 is a bad evening for a beginner, and
nothing for someone who reached stream 20.

## Casino games as minigames

```csharp
var game = new Minigame(Minigame.Pick("", Random.Shared));  // or a GameDefinition, or a player's favourite game
container.AddChild(game);
bool won = await game.Result;                               // one round. Push, refund or time out = false
game.QueueFree();
```

`Minigame.Pick(card.FavouriteGame, rng)` falls back to a random game of the base game when the player doesn't have that one.

Your own casino games can be picked too. If one makes no sense for a single round, set `Minigame = false` in its `[CasinoGameInfo]`.

## Saving

`Storage` is a small key / text store on the player's computer: `Get`, `Set`, `GetJson<T>`, `SetJson<T>`. 256 K characters per entry.

## Online

`Online` lets players of your mod share small values through the Fun Pak server they picked. You never talk to the server
yourself, and there's no account to deal with.

```csharp
if (Online is { IsAvailable: true } online)
{
    await online.Set("best", "{\"floor\":12}");     // the player's own value, JSON
    var mine = await online.Get("best");
    var others = await online.Others("best");       // the latest 20 of other players, with their profile
}
```

| Limit (servers can change them) | |
|---|---|
| Keys per player | 16. Lowercase letters, digits, underscores |
| A value | 4 KB of JSON, 8 levels deep |
| Your whole mod, all players | 20 MB |
| Writes | about one every 5 seconds |

- It can always fail: offline, full, banned, too fast. Check `Ok`, and keep the game playable without it.
- **What comes back from `Others` was written by strangers.** Check types and ranges, catch `JsonException`, and don't show
  text from it: it isn't moderated. `Player.Name` is.
- Scores can be faked, like everything computed on a player's machine. Don't give rewards for them.

### Your own server

For more room, host the open source `slotrunner-server` or anything with the same API, and name it in `mod.json`:

```jsonc
"funpak_server": "https://funpak.example.com"
```

The game shows players the address and asks before using it. Only `https`. Your entries then use that server, and only that one.

## Things for the Upgrades shop

Derive from `FunPakUpgrade`: `Id`, `Title`, `Description`, `Price` (in losses), `Slot` (upgrades of one slot replace each other,
like wallpapers) and `OnChanged()`. Check `IsActive` where it matters.

## The Losers' Café

Derive from `CafeContent` and override the lists you need. Everything shows up next to the game's own.

```csharp
using System.Collections.Generic;
using Godot;
using needyrolls.FunPak;

public sealed class MyCafeStuff : CafeContent
{
    const string Dir = "res://mods/my_mod/cafe";

    public override string Id => "my_mod_cafe";

    // Somebody who drops by. Each visit picks one chat and says its lines in order.
    public override IEnumerable<CafeRegular> Regulars =>
    [
        new("my_mod_dave", "Dave", [["I'm up, overall.", "Overall is a big word."], ["Nice coffee."]]) { Face = $"{Dir}/dave_face.png" },
    ];

    // Music. The title is the file's name unless you give one: credit the author.
    public override IEnumerable<CafeTrack> Tracks => [new($"{Dir}/rain.ogg", "Dave - Rain Again")];

    // Another café. The player picks one next to the music controls.
    public override IEnumerable<CafePlace> Places =>
        [new("my_mod_rooftop", "Rooftop Bar", $"{Dir}/rooftop.png") { Window = new Rect2(0.1f, 0.1f, 0.3f, 0.3f) }];

    // Things around a café: in the game's own one unless you set Place.
    public override IEnumerable<CafeItem> Items =>
    [
        new($"{Dir}/jukebox.png", new Vector2(0.55f, 0.95f), 0.4f),
        new($"{Dir}/neon.png", new Vector2(0.5f, 0.3f), 0.2f) { Place = "my_mod_rooftop", Frames = 4, Fps = 3 },
    ];

    // Crosses the room from time to time, like the cats.
    public override IEnumerable<CafeWalker> Walkers => [new($"{Dir}/crab.png", 6, 0.15f)];
}
```

| Class | What to know |
|-------|--------------|
| `CafeRegular` | `Picture`: standing, transparent, 70% of the room's height. Without it they're a shadow, with `Face` (square) on their post-it. `Place`: the only café they go to. |
| `CafeTrack` | Ogg, mp3 or wav. Leave Loop off in Godot's import settings, or the next track never starts. |
| `CafePlace` | `Picture` is stretched to the room: 1900x740 fits. `Window`: a transparent hole in it, with the rainy city behind. `Visitor`: where people stand. |
| `CafeItem` | `Position` is its bottom centre, `Height` its size. `InFront` draws it over visitors. `Frames`: animation, frames side by side. |
| `CafeWalker` | Walk cycle facing right, frames side by side. The game flips it. `Place`: its only café, all of them by default. |

- Positions and sizes are shares of the room, from 0 to 1, starting at the top left corner. The game's café is `CafeContent.MainPlace`;
  `Place = null` means every café.
- Pictures are smoothed when resized. Save pixel art 4 times bigger to keep it sharp.
- Texts are translated when they're shown: don't wrap them in `Loc.T`, just add them to your `.po` files.
- A missing file or an empty chat is skipped, with a warning in the log.

## Testing

`Dev menu > Fun Pak` only exists in development builds. With the released game, start it with `--funpak-server=http://127.0.0.1:8000` to
use a server on your own computer.
