using NeoParacosm.Core.Players.Mechanics;
using NeoParacosm.Core.Systems.Data;
using NeoParacosm.Core.Systems.TerrorMode;
using NeoParacosm.Core.Systems.World;

namespace NeoParacosm.Core.Commands;

public class InventorySlotCommand : ModCommand
{
    public override string Command => "setMaxInventorySlots";
    public override bool IsCaseSensitive => false;
    public override CommandType Type => CommandType.World;

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (!ModLoader.TryGetMod("DragonLens", out Mod DragonLens))
        {
            Main.NewText("DragonLens must be enabled for this command!");
            return;
        }

        Main.LocalPlayer.GetModPlayer<InventorySlotLockPlayer>().MaxSlots = args.Length > 0 && int.TryParse(args[0], out int maxSlots) ? maxSlots : 0;
        Main.NewText("Max Inventory Slots is now " + Main.LocalPlayer.GetModPlayer<InventorySlotLockPlayer>().MaxSlots + ".");
    }
}
