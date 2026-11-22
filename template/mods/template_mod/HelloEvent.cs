namespace template_mod;

using System.Collections.Generic;
using needyrolls.Content;
using needyrolls.Run;

// Your first event: it can pop up during Event phases. Prefix ids with your mod id so they never collide.
// More samples in the SDK's examples/sdk_examples folder.
public sealed class HelloEvent : StreamEvent
{
    public override string Id => "template_mod_hello";
    public override string Title => "Hello, modder!";
    public override string Body => "Your mod is loaded. Chat is impressed and sends you a little something.";
    public override string Emoji => "👋";
    public override EventMood Mood => EventMood.Good;

    public override IReadOnlyList<EventChoice> GetChoices(RunState run) =>
    [
        new("Thanks, chat!", r =>
        {
            r.Rlc += 5;
            return "+5 RLC.";
        }),
    ];
}
