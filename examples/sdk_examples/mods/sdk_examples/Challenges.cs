namespace SdkExamples;

using needyrolls.Content;
using needyrolls.Core;
using needyrolls.Hooks;
using needyrolls.Run;

// A challenge: a malus the player picks during a Challenge phase. Same hooks as boons.
public sealed class SweatyPalms : ChallengeNerf
{
    public override string Id => "sdk_sweaty_palms";
    public override string Title => "Sweaty Palms";
    public override string Flavour => "Your hands are so sweaty the coins keep slipping out of them.";
    public override string Description => "-5% Win payout. Can be picked several times.";
    public override string Emoji => "💦";
    public override int Severity => 1;          // 1 = mild .. 3 = harsh
    public override bool Repeatable => true;    // each copy stacks

    public override double ModifyStat(StatType stat, double value) => stat == StatType.WinPayout ? value - 0.05 : value;
}

// A challenge run: fixed length, custom rules, listed in the Challenges menu.
public sealed class CoinFlipOnly : ChallengeMode
{
    public override string Id => "sdk_coinflip_only";
    public override string Title => "Heads I Win";
    public override string Description => "Coin Flip is the only game. No other machine can be installed. Clear 5 streams.";
    public override int PlayPhaseCount => 5;

    public override void Setup(RunState run)
    {
        run.BaseGames.Clear();
        run.BaseGames.Add("sdk_coinflip");
        run.AddModifier(new OnlyCoinFlip());
    }

    // Run rules are usually a Condition added in Setup (permanent by default).
    sealed class OnlyCoinFlip : Condition
    {
        public override string Title => "Heads I Win";
        public override string Description => "Coin Flip is the only game.";
        public override string Emoji => "🪙";
        public override bool IsPositive => false;

        public override bool IsGameAvailable(string gameId, bool available) => gameId == "sdk_coinflip";
        public override bool CanAppearInShop(Item item, bool allowed) => allowed && item is not GameUnlockItem;
    }
}
