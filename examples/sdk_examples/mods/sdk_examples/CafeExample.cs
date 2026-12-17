namespace SdkExamples;

using System.Collections.Generic;
using Godot;
using needyrolls.FunPak;

/// <summary>A regular and a decoration for the Losers' Café. Music, other cafés and walkers work the same way: see docs/FUN_PAK.md.</summary>
public sealed class CafeExample : CafeContent
{
    const string Coin = "res://assets/icons/games/sdk_coinflip.png";

    public override string Id => "sdk_cafe";

    // No Picture: a shadow with the coin on their post-it.
    public override IEnumerable<CafeRegular> Regulars =>
    [
        new("sdk_flipper", "Coin Flipper",
        [
            ["Heads, I stay. Tails, I also stay.", "It's a nice café."],
            ["I lost a coin flip against myself."],
        ]) { Face = Coin },
    ];

    // On the wall, between the visitors and the big plant.
    public override IEnumerable<CafeItem> Items => [new(Coin, new Vector2(0.58f, 0.65f), 0.16f)];
}
