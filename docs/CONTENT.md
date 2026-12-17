# Boons, events, challenges and challenge runs

Every type of content is a class. There is nothing to register: build the mod and the game finds it. (found via Reflection not registration)
Samples: `examples/sdk_examples/mods/sdk_examples/`.

| To add… | Derive from | Shown |
|---------|-------------|-------|
| a boon | `Item` (or `GameBoon<TGame>`, `StatBoon`) | Buy phase shop |
| an event | `StreamEvent` | Event phase popup |
| a challenge (malus) | `ChallengeNerf` | Challenge phase: the player picks one of several |
| a challenge run | `ChallengeMode` | Main menu > Challenges |
| a temporary effect | `Condition` / `StatCondition` | created by your events, challenge runs or boons |
| a Fun Pak game | `FunPakApp` | see [Fun Pak games](FUN_PAK.md) |
| regulars, music, cafés and items for the Losers' Café | `CafeContent` | see [The Losers' Café](FUN_PAK.md#the-losers-café) |
| a game | `CasinoGame` | see [Games](GAMES.md) |

Classes must be public, non-abstract, with a parameterless constructor. **Prefix every `Id` with your mod id.** Again, make sure it’s something relatively unique.

## Modifiers and hooks

Boons, conditions and challenges are all `RunModifier`s: they change the run by overriding hooks. Every hook has a
neutral default, so override only what you need.

- `Modify*` hooks are **folded**: each modifier receives the value returned by the previous one and returns a
  new one. Order: boons → conditions → challenges, so challenges have the last word.
- `On*` hooks are notifications.
- Inside a modifier, `Run` is the run and `Session` the current stream (null outside Play phases). `RemoveSelf()` removes it.

| Hook | Use |
|------|-----|
| `ModifyStat(stat, value)` | Change a stat. Percentages are additive: `value + 0.05` = +5%. |
| `ModifyBounty`, `ModifyStartingMoney`, `ModifyMinBet`, `ModifyBetFloor(floor, cash)` | Stream money rules |
| `ModifyPlayDuration(seconds)`, `ModifyGameSpeed(speed)` | Stream timer and speed |
| `ModifyRlcGain(rlc, outcome)`, `ModifyRampIncrease` | Rewards and difficulty scaling |
| `IsGameAvailable(gameId, available)` | Add or remove games for the run |
| `ConfigureGame(game)` | Change a game's rules each stream (`if (game is SlotsGame s) ...`) |
| `ModifyResolutionTime(scale, game)`, `AllowsBonuses(game, allowed)` | Per-game speed, disable stat bonuses |
| `GetGameBadge(gameId)`, `GetGameGauge(gameId)` | Text / gauge next to a game in the list |
| `OnBeforeBet(bet)` | Change the amount, make it free, or cancel it (`bet.Cancelled = true; bet.CancelReason = "..."`) |
| `OnBetPlaced(ticket)` | A bet went through. `ticket.Tags` can carry data to the result. |
| `ModifyLuckyWinChance(chance, ticket)` | Luck's forced-win chance |
| `ModifyRoundResult(result)` | Change a round's raw outcome (`result.GrossPayout`, `result.Refund("reason")`) |
| `ModifyRoundWinPayout`, `ModifyRoundLossPrevention` | Stat bonuses for one round |
| `OnRoundResolved(result)` | After the money moved |
| `OnMoneyChanged(old, new)`, `TryPreventBankruptcy()` | Cash watchers |
| `OnPlayTick(delta)`, `OnPlayEnded(outcome)` | During and at the end of a stream |
| `GetPlayActions()`, `GetShopActions()` | Add buttons to the stream wallet / the shop |
| `ModifyItemPrice`, `ModifyStatUpgradeCost`, `CanBuyItem`, `CanUpgradeStat`, `CanAppearInShop`, `ModifyShopOffers`, `RedirectStatUpgrade` | Shop rules |
| `ModifyOdds(bias, game)` | Tilt a game's odds: chance that a losing draw is rolled again (above 0), or a winning one (below 0). -1 to 1. |
| `ModifyRarityWeight(rarity, weight)`, `ModifyEventWeight(ev, weight)`, `CanOfferNerf(nerf, allowed)` | What shops, events and Challenge phases draw |
| `OnItemPurchased(item)`, `OnStatUpgraded(stat, level)` | Shop notifications |
| `OnAdded()`, `OnRemoved()`, `OnPhaseStarted(phase)`, `OnPhaseEnded(phase)` | Lifecycle |

Every hook has a doc comment: hover it in your IDE.

The stats (`StatType`): `InitialMoney`, `WinPayout`, `LossPrevention`, `Forex`, `Shop` (number of shop items),
`Luck`. `Shop` and `Forex` are plain numbers, the others are fractions (0.1 = 10%).

## Boons

```csharp
using needyrolls.Content;
using needyrolls.Core;

public sealed class PiggyBank : Item
{
    public override string Id => "my_mod_piggy_bank";
    public override string Title => "Piggy Bank";
    public override string Description => "+10% Initial money.";
    public override string Emoji => "🐷";
    public override Rarity Rarity => Rarity.Common;     // Common, Uncommon, Rare, Rigged

    public override double ModifyStat(StatType stat, double value) =>
        stat == StatType.InitialMoney ? value + 0.10 : value;
}
```

| Member | Default | Meaning |
|--------|---------|---------|
| `BasePrice` | by rarity | RLC price before the run's price ramp |
| `MaxCopies` | 1 | Copies the player can own. A new instance is created for each copy, so fields are per copy. |
| `RequiredGame` | `null` | Only offered while that game id is installed |
| `UnlockKey` | `null` | Profile unlock needed (null = always available) |
| `CanAppearInShop(run)` | — | Extra availability rule. Call `base`. |

Helpers from the game (`using needyrolls.Content.Items;`):
- `StatBoon`: override `Stat` and `Delta`.
- `GameBoon<TGame>`: a boon for one game, with `Configure(TGame game)`. See [Games](GAMES.md).
- `result.Refund("reason")`: turns a lost round into a push.

## Events

```csharp
public sealed class Donation : StreamEvent
{
    public override string Id => "my_mod_donation";
    public override string Title => "Big Donation";
    public override string Body => "Someone donates 20 RLC. Keep it, or give it to charity?";
    public override string Emoji => "💸";
    public override EventMood Mood => EventMood.Good;     // Good, Neutral, Bad

    public override IReadOnlyList<EventChoice> GetChoices(RunState run) =>
    [
        new("Keep it", r => { r.Rlc += 20; return "+20 RLC."; }),
        new("Charity", r =>
        {
            r.AddModifier(new StatCondition("Good Karma", StatType.Luck, 0.05, playPhases: 3));
            return "+5% Luck for 3 streams.";
        }),
    ];
}
```

- Each choice returns the follow-up message (`""` for none). One choice = an announcement.
- `CanOccur(run)`: whether the event can be drawn right now. `Weight` (1 by default): how often.
- `Prepare(run)`: runs right before the popup, e.g. to pick a random stat or boon into fields that `Body` and
  `GetChoices` then read. Capture those fields in local variables before the choice lambdas.
- Icon: `res://assets/icons/events/<IconName>.png` (`IconName` defaults to `Id`).

## Conditions (temporary effects)

`StatCondition` covers most event outcomes:

```csharp
r.AddModifier(new StatCondition("Hangover", StatType.WinPayout, -0.10, playPhases: 2, emoji: "🥴"));
r.AddModifier(new StatCondition("Pep Talk", [(StatType.Luck, 0.05), (StatType.WinPayout, 0.05)], playPhases: 1));
```

For anything else, derive from `Condition` and override hooks. `playPhases` (constructor argument) counts down at the
end of each stream; `-1` lasts the whole run. `IsPositive` colours it in the UI.

```csharp
sealed class Jinxed() : Condition(playPhases: 1)
{
    public override string Title => "Jinxed";
    public override string Description => "Losses can't be refunded during the next stream.";
    public override bool IsPositive => false;
    public override void OnBetPlaced(BetTicket ticket) => ticket.NoLossPrevention = true;
}
```

## Challenges (maluses)

At each Challenge phase, the player must pick one malus among several. Same hooks as boons:

```csharp
public sealed class SweatyPalms : ChallengeNerf
{
    public override string Id => "my_mod_sweaty_palms";
    public override string Title => "Sweaty Palms";
    public override string Flavour => "The coins keep slipping out of your hands.";   // story text
    public override string Description => "-5% Win payout.";                         // effect
    public override int Severity => 1;     // 1 = mild .. 3 = harsh. Luck makes mild ones more likely.
    public override double ModifyStat(StatType stat, double value) => stat == StatType.WinPayout ? value - 0.05 : value;
}
```

| Member | Meaning |
|--------|---------|
| `Repeatable` | Can be picked again (rarer each time). Otherwise never offered while active. |
| `UntilNextChallenge` | Removed when the next Challenge phase starts |
| `CanBeOffered(run)` | Availability rule |
| `PickedMessage`, `GetPickedChoices(run)` | Message or follow-up question after the pick |

Icon: `res://assets/icons/challenges/<id>.png`.

## Challenge runs

Fixed-length runs with their own rules, listed in Challenges:

```csharp
public sealed class Speedrun : ChallengeMode
{
    public override string Id => "my_mod_speedrun";
    public override string Title => "Speedrun";
    public override string Description => "Streams last 30 seconds. Clear 6 of them.";
    public override int PlayPhaseCount => 6;

    public override void Setup(RunState run) => run.AddModifier(new SpeedrunRules());

    sealed class SpeedrunRules : Condition
    {
        public override string Title => "Speedrun";
        public override string Description => "Streams last 30 seconds.";
        public override double ModifyPlayDuration(double seconds) => 30;
    }
}
```

| Member | Meaning |
|--------|---------|
| `Setup(run)` | Starting state: `run.Rlc`, `run.StatLevels[stat] = 2`, `run.AddModifier(...)`, `run.BaseGames` (the starting games, already drawn) |
| `PlayPhaseCount` | Streams to clear to win (8) |
| `BaseStat(stat, level)` | Fixed stat values instead of the usual per-level ones (null = usual) |
| `Opening`, `Cycle` | Custom phase order (`PhaseType.Play`, `Buy`, `Event`, `Challenge`) |
| `Seed` | Fixed random seed: every attempt plays the same |
| `GetStartChoice(run)` | A question before the first phase (e.g. "pick your only game") |
| `AllowsEarlyCashOut`, `HidesCash` | Special rules |
| `UnlockKey`, `IsUnlocked`, `UnlockHint` | Locking. Challenge runs don't count for the endless high score. |

Icon: `res://assets/icons/challenge_runs/<id>.png`.

## The run (`RunState`)

What events and setups usually touch:

- `run.Rlc` (shop currency, get/set), `run.Ramp`, `run.CurrentBounty`
- `run.GetStat(stat)`, `run.StatLevels`, `run.LevelUpStat(stat)`, `run.LevelDownStat(stat)`
- `run.Items`, `run.HasItem(id)`, `run.AddModifier(m)`, `run.RemoveModifier(m)`, `run.Conditions`, `run.Nerfs`
- `run.IsGameAvailable(id)`, `run.AvailableGames`, `run.InstallGame(id)`, `run.UninstallGame(id)`
- `run.Rng`: always use it for randomness
- `run.Notify(title, text, icon)`, `run.Toast(text, positive)`: messages to the player
- `run.Events`: C# events (`RoundResolved`, `ItemPurchased`, `PhaseStarted`...) for code that only watches

`ContentRegistry` lists everything (`Games`, `Events`, `Challenges`, `CreateAllItems()`, `CreateItem(id)`), mods included.

## Text and translations

To make your text translatable, wrap it in `Loc.T("...")`
(`using needyrolls.Core;`) and ship translations: see [Assets](ASSETS.md#translations).
