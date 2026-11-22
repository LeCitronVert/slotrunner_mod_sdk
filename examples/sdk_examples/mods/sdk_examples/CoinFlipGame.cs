namespace SdkExamples;

using Godot;
using needyrolls.Games;
using needyrolls.UI;

// A complete casino game. The attribute registers it: it can be drawn as a starting game, and an
// "install" item for it appears in shops automatically. Icon: assets/icons/games/sdk_coinflip.png
// (shipped in this mod's pck), the emoji is the fallback.
[CasinoGameInfo("sdk_coinflip", "Coin Flip", "🪙",
    Description = "Call heads or tails. Guess right to almost double your bet.",
    Category = GameCategory.PureChance, PureLuck = true, ShopPrice = 40, ShopRarity = needyrolls.Core.Rarity.Common)]
public partial class CoinFlipGame : CasinoGame
{
    // ---- Rules: public so boons can change them in ConfigureGame (see CoinFlipBoons.cs) ----
    /// <summary>Gross payout of a win, stake included (1.9 = +90%).</summary>
    public double Payout { get; set; } = 1.9;
    /// <summary>Chance to land on the side the player called.</summary>
    public double WinChance { get; set; } = 0.5;
    public double FlipSeconds { get; set; } = 0.6;

    static readonly string[] Sides = ["Heads", "Tails"];

    OptionSelector _call = null!;
    Label _coin = null!;

    protected override void BuildUi()
    {
        var inset = new PanelContainer { ThemeTypeVariation = XpTheme.InsetType, SizeFlagsHorizontal = SizeFlags.ShrinkCenter };
        Body.AddChild(inset);
        _coin = MakeLabel("🪙", 72);
        _coin.CustomMinimumSize = new Vector2(260, 120);
        inset.AddChild(_coin);

        _call = new OptionSelector("Call");
        _call.SetOptions(Sides);
        Body.AddChild(_call);

        SetActions("Flip");
    }

    public override void OnDirection(Vector2I direction) => _call.Step(direction.X != 0 ? direction.X : -direction.Y);

    public override async void OnPrimary()
    {
        // PlaceBet takes the stake (or returns null if the bet is refused: no money, game disabled, etc.).
        if (!CanStartRound || PlaceBet() is not { } ticket) return;
        int called = _call.Index;
        _call.Locked = true;

        // Luck stat: forces a win sometimes. Only for PureLuck games.
        bool lucky = RollLuckyWin();
        // Rig: the house may silently reroll a bad outcome early in a run. Use it for every draw that decides a round.
        bool win = lucky || Rig(() => Rng.NextDouble() < WinChance, w => w);
        int landed = win ? called : 1 - called;

        for (int i = 0; i < 6; i++)
        {
            _coin.Text = i % 2 == 0 ? "🪙" : "⚪";
            await Wait(FlipSeconds / 6); // pause-aware, scaled by game speed modifiers
        }
        _coin.Text = Sides[landed];
        _coin.AddThemeColorOverride("font_color", win ? XpTheme.Win : XpTheme.Loss);
        _call.Locked = false;

        // Gross payout: 0 = lost, ticket.Amount = push. The outcome tag is free text other mods can look at.
        Settle(ticket, win ? ticket.Amount * Payout : 0, Sides[landed].ToLowerInvariant(), lucky);
    }

    public override string ControlsHint => "◀ ▶ heads or tails";
}
