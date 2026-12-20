using NeoParacosm.Content.Items.Misc;
using NeoParacosm.Core.Systems.TerrorMode;
using System.IO;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace NeoParacosm.Core.Players.Mechanics;

public class InventorySlotLockPlayer : ModPlayer
{
    public int StartMaxSlots { get; set; } = 20;
    public int MaxSlots { get; set; } = 20;

    public override void PostUpdate()
    {
        if (!TerrorSystem.TerrorModeActive) return;
        for (int i = 0; i < 50; i++) // Main inventory
        {
            if (i >= MaxSlots)
            {
                if (Player.inventory[i].type != ItemType<InventoryLockIcon1>())
                {
                    Player.inventory[i].SetDefaults(ItemType<InventoryLockIcon1>());
                }
            }
            else
            {
                if (Player.inventory[i].type == ItemType<InventoryLockIcon1>())
                {
                    Player.inventory[i].TurnToAir();
                }
            }
        }
    }

    public override void UpdateEquips()
    {

    }

    public override void Load()
    {
        On_ItemSlot.OverrideLeftClick += On_ItemSlot_OverrideLeftClick;
    }

    private bool On_ItemSlot_OverrideLeftClick(On_ItemSlot.orig_OverrideLeftClick orig, Item[] inv, int context, int slot)
    {
        if (!TerrorSystem.TerrorModeActive) return orig(inv, context, slot);
        // Due to some bullshit, this hook runs on more than just the needed player
        // So we have to use the inv param to find which player's inventory is currently targeted
        Player clickedPlayer = null;
        for (int i = 0; i < Main.maxPlayers; i++)
        {
            if (Main.player[i].active && Main.player[i].inventory == inv)
            {
                clickedPlayer = Main.player[i];
                break;
            }
        }

        if (clickedPlayer != null)
        {
            var lockPlayer = clickedPlayer.GetModPlayer<InventorySlotLockPlayer>();
            if (context == ItemSlot.Context.InventoryItem && slot >= lockPlayer.MaxSlots && slot < 50)
            {
                return true; // Override left click for the slot
            }
        }

        return orig(inv, context, slot);
    }

    public override void Initialize()
    {
        MaxSlots = StartMaxSlots;
    }

    public override void SaveData(TagCompound tag)
    {
        tag["MaxSlots"] = MaxSlots;
    }

    public override void LoadData(TagCompound tag)
    {
        MaxSlots = tag.GetInt("MaxSlots");
    }

    public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
    {
        ModPacket packet = Mod.GetPacket();
        packet.Write((byte)NeoParacosm.MessageType.InventorySlotLockSync);
        packet.Write((byte)Player.whoAmI);
        packet.Write((byte)MaxSlots);
        packet.Send(toWho, fromWho);
    }

    public void ReceivePlayerSync(BinaryReader reader)
    {
        MaxSlots = reader.ReadByte();
    }

    public override void CopyClientState(ModPlayer targetCopy)
    {
        InventorySlotLockPlayer clone = (InventorySlotLockPlayer)targetCopy;
        clone.MaxSlots = MaxSlots;
    }

    public override void SendClientChanges(ModPlayer clientPlayer)
    {
        InventorySlotLockPlayer clone = (InventorySlotLockPlayer)clientPlayer;

        if (clone.MaxSlots != MaxSlots)
        {
            SyncPlayer(-1, Main.myPlayer, false);
        }
    }
}
