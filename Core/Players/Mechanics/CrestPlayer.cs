using NeoParacosm.Content.Buffs.Debuffs.Misc;
using NeoParacosm.Core.Systems.TerrorMode;
using System.IO;
using Terraria.DataStructures;
using Terraria.Graphics.Effects;
using Terraria.ModLoader.IO;

namespace NeoParacosm.Core.Players.Mechanics;

public class CrestPlayer : ModPlayer
{
    public static int Timer { get; private set; } = 0;

    public int CurrentCrest { get; set; } = 0;

    public override void ResetEffects()
    {

    }

    public override void Initialize()
    {
        CurrentCrest = 0;
    }

    public override void SaveData(TagCompound tag)
    {
        tag["currentCrest"] = CurrentCrest;
    }

    public override void LoadData(TagCompound tag)
    {
        CurrentCrest = tag.GetInt("currentCrest");
    }

    public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
    {
        ModPacket packet = Mod.GetPacket();
        packet.Write((byte)NeoParacosm.MessageType.CrestSync);
        packet.Write((byte)Player.whoAmI);
        packet.Write((byte)CurrentCrest);
        packet.Send(toWho, fromWho);
    }

    public void ReceivePlayerSync(BinaryReader reader)
    {
        CurrentCrest = reader.ReadByte();
    }

    public override void CopyClientState(ModPlayer targetCopy)
    {
        CrestPlayer clone = (CrestPlayer)targetCopy;
        clone.CurrentCrest = CurrentCrest;
    }

    public override void SendClientChanges(ModPlayer clientPlayer)
    {
        CrestPlayer clone = (CrestPlayer)clientPlayer;

        if (clone.CurrentCrest != CurrentCrest)
        {
            SyncPlayer(-1, Main.myPlayer, false);
        }
    }
}
