using System.IO;
using NeoParacosm.Core.Players.Mechanics;

namespace NeoParacosm;

public partial class NeoParacosm : Mod
{
    internal enum MessageType : byte
    {
        CurseLevelSync,
        EnergyCrystalSync,
        InventorySlotLockSync,
        CrestSync
    }

    public override void HandlePacket(BinaryReader reader, int whoAmI)
    {
        MessageType msg = (MessageType)reader.ReadByte();

        switch (msg)
        {
            case MessageType.CurseLevelSync:
                HandleCurseLevelSync(reader, whoAmI);
                break;
            case MessageType.EnergyCrystalSync:
                HandleEnergyCrystalSync(reader, whoAmI);
                break;
            case MessageType.InventorySlotLockSync:
                HandleInventorySlotLockSync(reader, whoAmI);
                break;
            case MessageType.CrestSync:
                HandleCrestSync(reader, whoAmI);
                break;
        }
    }

    void HandleCurseLevelSync(BinaryReader reader, int whoAmI)
    {
        byte playerNumber = reader.ReadByte();
        CurseLevelPlayer player = Main.player[playerNumber].GetModPlayer<CurseLevelPlayer>();
        player.ReceivePlayerSync(reader);
        if (Main.netMode == NetmodeID.Server)
        {
            player.SyncPlayer(-1, whoAmI, false);
        }
    }

    void HandleEnergyCrystalSync(BinaryReader reader, int whoAmI)
    {
        byte playerNumber = reader.ReadByte();
        StaminaPlayer player = Main.player[playerNumber].GetModPlayer<StaminaPlayer>();
        player.ReceivePlayerSync(reader);
        if (Main.netMode == NetmodeID.Server)
        {
            player.SyncPlayer(-1, whoAmI, false);
        }
    }

    void HandleInventorySlotLockSync(BinaryReader reader, int whoAmI)
    {
        byte playerNumber = reader.ReadByte();
        InventorySlotLockPlayer player = Main.player[playerNumber].GetModPlayer<InventorySlotLockPlayer>();
        player.ReceivePlayerSync(reader);
        if (Main.netMode == NetmodeID.Server)
        {
            player.SyncPlayer(-1, whoAmI, false);
        }
    }

    void HandleCrestSync(BinaryReader reader, int whoAmI)
    {
        byte playerNumber = reader.ReadByte();
        CrestPlayer player = Main.player[playerNumber].GetModPlayer<CrestPlayer>();
        player.ReceivePlayerSync(reader);
        if (Main.netMode == NetmodeID.Server)
        {
            player.SyncPlayer(-1, whoAmI, false);
        }
    }
}
