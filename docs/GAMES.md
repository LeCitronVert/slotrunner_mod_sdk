# Making a casino game

The complete, commented example is `examples/sdk_examples/mods/sdk_examples/CoinFlipGame.cs`.

## The basics

A game is a `CasinoGame` subclass with a `[CasinoGameInfo]` attribute. It's a Godot `Control`, so the class must be `partial`:

```csharp
using needyrolls.Games;

[CasinoGameInfo("my_mod_dice", "Lucky Dice", "🎲",
    Description = "Roll a 6 to win 5x.",
    Category = GameCategory.PureChance, PureLuck = true, ShopPrice = 50)]
public partial class LuckyDiceGame : CasinoGame
{
    public double Payout { get; set; } = 5.6;   // public rules: boons can change them

    protected override void BuildUi()
    {
        Body.AddChild(MakeLabel("🎲", 64));
        SetActions("Roll");
    }

    public override async void OnPrimary()
    {
        if (!CanStartRound || PlaceBet() is not { } ticket) return;
        bool lucky = RollLuckyWin();
        bool win = lucky || Rig(() => Rng.Next(6) == 5, w => w);
        await Wait(0.5);
        Settle(ticket, win ? ticket.Amount * Payout : 0, win ? "six" : "miss", lucky);
    }
}
```

Nothing else is needed. The game can be drawn as one of a run's starting games, it appears in Free Play, and
an "install" item for it (`Lucky Dice.exe`) shows up in shops.

## The attribute

| Field | Default | Meaning |
|-------|---------|---------|
| `id` (1st argument) | — | Unique id. Prefix it with your mod id. Also names the icon file. |
| `title`, `icon` | — | Display name and emoji (shown when there's no icon image) |
| `Description` | `""` | Shown under the game before the first round, and in its shop item |
| `Category` | `PureChance` | Each run starts with one `PureChance` game, one `RiskManagement` game and one from either |
| `PureLuck` | `false` | No decisions after betting. Lets the Luck stat force wins (`RollLuckyWin`). |
| `StarterEligible` | `true` | Can be drawn as a starting game. When `false`, the game can only be bought. |
| `ShopRarity` / `ShopPrice` | `Uncommon` / 60 | The install item in the shop |
| `UnlockKey` | `null` | Profile unlock needed before it appears (null = always) |
| `Order` | 100 | Position in game lists |
| `Minigame` | `true` | Can be used for a single round in Fun Pak games. `false` for games that need more than that. |
| `ScenePath` | `null` | Scene that replaces the code-built UI (see below) |

## Lifecycle

A fresh instance is created for every stream (Play phase):

1. The instance is created.
2. Every boon, condition and challenge gets `ConfigureGame(game)`: this is where they change your public rules.
3. Your `BuildUi()` runs. The frame around it (status line, action buttons, controls hint) is built for you.
4. Input callbacks come in until the stream ends, then the game is freed.

Several games can run at the same time. Each game handles one round at a time (`RoundInProgress`).

## Input

| Override | Keyboard / gamepad | Typical use |
|----------|---------------------|-------------|
| `OnPrimary()` | Space / A, or the first button | play, spin, hit |
| `OnSecondary()` | E / X, or the second button | cash out, stand |
| `OnDirection(Vector2I)` | WASD (ZQSD on AZERTY) / left stick | change a selection |
| `ForceSettle()` | — | the timer ran out mid-round: finish the round now (cash out, stand...) |
| `ControlsHint` | — | small help line under the buttons |

`SetActions("Hit", "Stand")` sets the button labels (pass `null` as the second one to hide it).
Override `PrimaryEnabled` / `SecondaryEnabled` to control when they're clickable (call `UpdateActionButtons()` after a change).

## Money

- `PlaceBet()` takes the current bet from the player's cash. It returns `null` when the bet is refused
  (not enough money, betting closed, a modifier cancelled it): always check it. `PlaceBet(amount)` bets a specific
  amount. `PlaceBet(free: true)` doesn't take the stake (only the profit is paid on a win).
- `Settle(ticket, grossPayout, outcome, luckyWin)` ends the round. `grossPayout` is the **total paid back, stake
  included**: `0` = lost, `ticket.Amount` = push, `ticket.Amount * 2` = doubled. The session then applies Win payout,
  Loss prevention, boons and challenges, and updates the status line. `outcome` is a free-form tag ("six", "bust",
  "triple:🍒") that boons can read in `RoundResult.Outcome`.
- Every bet must be settled exactly once. If the stream ends while a round is in flight and you never settle it,
  the bet is refunded.

## Randomness: Rng, Rig and Luck

- Use `Rng` (the run's random generator), never `new Random()`: challenge runs with a fixed seed stay reproducible.
- Wrap **every draw that decides a round** in `Rig(roll, isGoodForPlayer)`. Early in a run, the house silently
  rerolls the first bad outcome of a round with some chance. It's the hidden difficulty curve, and games that skip it are
  much harder than the rest in the first streams. You can choose to not do it, but then it’ll feel a fair amount different than the base game games.
- For `PureLuck` games, call `RollLuckyWin()` right after `PlaceBet`: when it returns true, the round must be a win.
  Pass it to `Settle` as `luckyWin` (the player sees a 🍀). These are determined due to luck % and associated boons.

## Timing

- `await Wait(seconds)` instead of timers or `Task.Delay`: it pauses with the game and follows game-speed modifiers
  (`ResolutionScale`). If the game is freed while waiting, the rest of the method never runs, which is what you want.
- Use `async void` for input callbacks that wait.

## UI

- Add your controls to `Body` (a `VBoxContainer`). `MakeLabel(text, size)` makes a centered label.
- `SetStatus(text, color)` writes the status line. `XpTheme.Win`, `XpTheme.Loss`, `XpTheme.Gold`, `XpTheme.TextMuted` are the game's colors.
- Widgets from the game you can reuse: `OptionSelector` (◀ option ▶, see Coin Flip), `IconView.Create(icon, size)`,
  and the `XpTheme.InsetType` panel style for "screens".
- The icon (game list, shop) is `res://assets/icons/games/<id>.png` when your pck has it, the emoji otherwise. See [Assets](ASSETS.md).

## Other session tools

- `Session.DisableGame(GameId, "reason")`: the game is out for the rest of this stream.
- `Run.UninstallGame(GameId)`: out for the rest of the run.
- `Session.Cash`, `Session.Goal` (the bounty), `Session.TimeLeft`, `Session.AddCash(x)`, `Session.AddTime(s)`,
  `Session.RefillTime(s)` (stops at the stream's starting time: use it for boons).
- `Run`: the whole run (stats, items, RLC...). See [Content](CONTENT.md).

## Rules that boons can change

Expose game rules as public properties (`Payout`, `WinChance`, a list of wheel segments...). A boon then targets
your game with `GameBoon<TGame>`:

```csharp
public sealed class LoadedDice : GameBoon<LuckyDiceGame>
{
    public override string Id => "my_mod_loaded_dice";
    public override string Title => "Loaded Dice";
    public override string Description => "Lucky Dice pays 7x.";
    protected override void Configure(LuckyDiceGame game) => game.Payout = 7;
}
```

`GameBoon` boons are only offered while their game is installed, and are Rigged rarity unless you override `Rarity`.

## Using a scene instead of code

For a hand-made UI, build a scene in the Godot editor whose root node uses your game script, save it under
`res://mods/<mod_id>/`, and set `ScenePath = "res://mods/my_mod/lucky_dice.tscn"` in the attribute. `BuildUi()`
still runs after the scene is instantiated: grab your nodes there (`GetNode<Label>("%Result")`).
The frame (status line and buttons) is still added on top of your scene's children.
