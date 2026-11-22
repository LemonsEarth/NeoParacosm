namespace NeoParacosm.Core.Systems.Misc;

public class KeybindSystem : ModSystem
{
    public static ModKeybind ArmorAbility;
    public static ModKeybind CycleSpellsForward;
    public static ModKeybind CycleSpellsBackward;
    public static ModKeybind InspectItem;

    public override void Load()
    {
        ArmorAbility = KeybindLoader.RegisterKeybind(Mod, "ArmorAbility", "U");
        CycleSpellsForward = KeybindLoader.RegisterKeybind(Mod, "CycleSpellsForward", "H");
        CycleSpellsBackward = KeybindLoader.RegisterKeybind(Mod, "CycleSpellsBackward", "G");
        InspectItem = KeybindLoader.RegisterKeybind(Mod, "Inspect", "LeftShift");
    }

    public override void Unload()
    {
        ArmorAbility = null;
        CycleSpellsForward = null;
        CycleSpellsBackward = null;
        InspectItem = null;
    }
}
