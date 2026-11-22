namespace SdkExamples;

using System.Collections.Generic;
using needyrolls.Content;
using needyrolls.Core;
using needyrolls.Run;

// Events show up as popups during Event phases. Each choice returns the follow-up message ("" = none).

// The simplest event: one button, announces the player's fate.
public sealed class LuckyPenny : StreamEvent
{
    public override string Id => "sdk_lucky_penny";
    public override string Title => "Lucky Penny";
    public override string Body => "You find a penny on the floor of your streaming room. Heads up, too!";
    public override string Emoji => "🪙";
    public override EventMood Mood => EventMood.Good;

    public override IReadOnlyList<EventChoice> GetChoices(RunState run) =>
    [
        new("Pocket it", r =>
        {
            // StatCondition covers most stat effects: +5% Luck for 1 stream.
            r.AddModifier(new StatCondition("Lucky Penny", StatType.Luck, 0.05, playPhases: 1, emoji: "🪙"));
            return "+5% Luck for your next stream.";
        }),
    ];
}

// Two choices, a condition (CanOccur) and a cost.
public sealed class CoinCollector : StreamEvent
{
    const double Price = 15;

    public override string Id => "sdk_coin_collector";
    public override string Title => "Coin Collector";
    public override string Body => $"A viewer offers {Price} RLC for the \"rare\" coin you flip on stream. It's a regular coin. You could just sell it, or keep it for good luck.";
    public override string Emoji => "💰";

    // Only while Coin Flip is in the run.
    public override bool CanOccur(RunState run) => run.IsGameAvailable("sdk_coinflip");

    public override IReadOnlyList<EventChoice> GetChoices(RunState run) =>
    [
        new("Sell it", r =>
        {
            r.Rlc += Price;
            return $"+{Price} RLC. Your chat calls you a sellout.";
        }),
        new("Keep it", r =>
        {
            r.AddModifier(new StatCondition("Sentimental Coin", StatType.WinPayout, 0.10, playPhases: 2, emoji: "🪙"));
            return "+10% Win payout for 2 streams.";
        }),
    ];
}
