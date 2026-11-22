namespace SdkExamples;

using needyrolls.Content.Items;
using needyrolls.Core;
using needyrolls.Hooks;

// A boon tied to one game: only offered while Coin Flip is installed, and Configure runs on every fresh
// Coin Flip instance at the start of each stream.
public sealed class WeightedCoin : GameBoon<CoinFlipGame>
{
    public override string Id => "sdk_weighted_coin";
    public override string Title => "Weighted Coin";
    public override string Description => "Coin Flip lands on your call 55% of the time.";
    public override string Emoji => "⚖️";
    public override Rarity Rarity => Rarity.Uncommon;

    protected override void Configure(CoinFlipGame game) => game.WinChance = 0.55;
}

// A plain boon using a round hook: works on every game.
public sealed class DoubleOrNothing : needyrolls.Content.Item
{
    public override string Id => "sdk_double_or_nothing";
    public override string Title => "Double or Nothing";
    public override string Description => "Coin Flip wins pay 2.5x instead of 1.9x, but losses can't be refunded by Loss prevention.";
    public override string Emoji => "🎲";
    public override Rarity Rarity => Rarity.Rare;
    public override string? RequiredGame => "sdk_coinflip";

    public override void ConfigureGame(needyrolls.Games.CasinoGame game)
    {
        if (game is CoinFlipGame coin) coin.Payout = 2.5;
    }

    public override void OnBetPlaced(BetTicket ticket)
    {
        if (ticket.Game is CoinFlipGame) ticket.NoLossPrevention = true;
    }
}
