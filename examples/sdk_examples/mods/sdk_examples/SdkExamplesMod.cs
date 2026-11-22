namespace SdkExamples;

using Godot;
using needyrolls.Modding;

// Optional entry point: content is found without it. OnLoad runs at boot, once the mod's pck is mounted.
public sealed class SdkExamplesMod : SlotrunnerMod
{
    public override void OnLoad() => GD.Print($"[{Info.Id}] Hello from {Info.Name} {Info.Manifest.Version}!");
}
