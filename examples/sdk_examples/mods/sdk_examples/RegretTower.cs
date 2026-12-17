namespace SdkExamples;

using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;
using needyrolls.Core;
using needyrolls.FunPak;
using needyrolls.UI;

// A Fun Pak entry: found like the rest of the content, listed under "Games" in the Fun Pak menu.
// It shows the four things an entry can use: losses, a casino game as a minigame, local saves and the online store.
public sealed class RegretTowerApp : FunPakApp
{
    public const double Entry = 250;

    public override string Id => "sdk_regret_tower";
    public override string Title => "Regret Tower";
    public override string Description => $"Pay {Money.Format(Entry)} in losses, win random casino games in a row, and climb. One loss and you fall.";
    public override string Emoji => "🗼";

    public override FunPakScreen CreateScreen() => new RegretTowerScreen();

    public int Best
    {
        get => int.TryParse(Storage.Get("best"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int best) ? best : 0;
        set => Storage.Set("best", value.ToString(CultureInfo.InvariantCulture));
    }

    // Shown on the player's public profile, if they have the mod, and to other players who do.
    public override IEnumerable<(string Key, double Value)> PublicStats() => [("sdk_tower_best", Best)];
    public override string? DescribeStat(string key, double value) => key == "sdk_tower_best" ? $"Regret Tower: floor {value:0}" : null;
}

public partial class RegretTowerScreen : FunPakScreen
{
    readonly RegretTowerApp _app = new();
    VBoxContainer _area = null!;
    Label _status = null!;
    Label _others = null!;
    bool _playing;
    int _floor;

    protected override string Title => _app.Title;
    protected override GameIcon Icon => _app.Icon;

    protected override void Build()
    {
        _status = Text(_app.Description);
        Window.Content.AddChild(_status);
        _area = new VBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        Window.Content.AddChild(_area);
        _others = Text("", 13, XpTheme.TextMuted);
        Window.Content.AddChild(_others);
        Window.Content.AddChild(MakeButton($"Climb ({Money.Format(RegretTowerApp.Entry)})", Climb, expand: true));
        LoadOthers();
    }

    async void Climb()
    {
        if (_playing || !Pay(RegretTowerApp.Entry)) return;   // Pay tells the player when they can't afford it
        _playing = true;
        for (_floor = 0; ; _floor++)
        {
            _status.Text = $"Floor {_floor + 1}. Best: {_app.Best}.";
            var game = new Minigame(Minigame.Pick("", Random.Shared)) { SizeFlagsVertical = SizeFlags.ExpandFill };
            _area.AddChild(game);
            bool won = await game.Result;
            if (!IsInsideTree()) return;                      // the player left
            game.QueueFree();
            if (!won) break;
        }
        _status.Text = $"You fell from floor {_floor + 1}. Regret it?";
        if (_floor > _app.Best)
        {
            _app.Best = _floor;
            // Rate limited: save at the end of a game, not during it. Fails quietly when the player is offline.
            if (_app.Online is { IsAvailable: true } online) await online.Set("best", $"{{\"floor\":{_floor}}}");
        }
        _playing = false;
    }

    async void LoadOthers()
    {
        if (_app.Online is not { IsAvailable: true } online) return;
        var result = await online.Others("best");
        if (!IsInsideTree() || !result.Ok) return;
        var lines = new List<string>();
        foreach (var shared in result.Value!)
        {
            // Anybody can send anything: read it carefully, and never show text you find in there.
            try
            {
                using var json = System.Text.Json.JsonDocument.Parse(shared.Json);
                if (json.RootElement.TryGetProperty("floor", out var f) && f.TryGetInt32(out int floor) && floor is > 0 and < 1000)
                    lines.Add($"{shared.Player.Name}: floor {floor}");
            }
            catch (Exception e) when (e is System.Text.Json.JsonException or InvalidOperationException) { }
        }
        if (lines.Count > 0) _others.Text = string.Join("   ", lines);
    }
}
