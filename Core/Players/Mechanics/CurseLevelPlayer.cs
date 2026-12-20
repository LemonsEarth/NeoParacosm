using NeoParacosm.Content.Buffs.Debuffs.Misc;
using NeoParacosm.Core.Systems.TerrorMode;
using System.IO;
using Terraria.DataStructures;
using Terraria.Graphics.Effects;
using Terraria.ModLoader.IO;

namespace NeoParacosm.Core.Players.Mechanics;

public class CurseLevelPlayer : ModPlayer
{
    public static int Timer { get; private set; } = 0;
    public bool undeadAmulet = false;

    public int curseLevel = 0;

    public override void ResetEffects()
    {
        undeadAmulet = false;
    }

    public override void PostUpdate()
    {
        if (Main.netMode == NetmodeID.Server) return;
        if (!TerrorSystem.TerrorModeActive) return;
        if (curseLevel > 0)
        {
            Player.AddBuff(BuffType<CurseDebuff>(), 2);
        }

        Timer++;
    }

    public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
    {
        if (!TerrorSystem.TerrorModeActive) return;
        if (Player.difficulty == 0 && !undeadAmulet) curseLevel++;
    }

    public override void PostUpdateMiscEffects()
    {
        if (!TerrorSystem.TerrorModeActive) return;
        for (int i = 0; i < curseLevel; i++)
        {
            if (Player.statLifeMax2 > 50)
            {
                Player.statLifeMax2 -= 10;
            }
        }
    }

    public override void Initialize()
    {
        curseLevel = 0;
    }

    public override void SaveData(TagCompound tag)
    {
        tag["curseLevel"] = curseLevel;
    }

    public override void LoadData(TagCompound tag)
    {
        curseLevel = tag.GetInt("curseLevel");
    }

    public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
    {
        ModPacket packet = Mod.GetPacket();
        packet.Write((byte)NeoParacosm.MessageType.CurseLevelSync);
        packet.Write((byte)Player.whoAmI);
        packet.Write((byte)curseLevel);
        packet.Send(toWho, fromWho);
    }

    public void ReceivePlayerSync(BinaryReader reader)
    {
        curseLevel = reader.ReadByte();
    }

    public override void CopyClientState(ModPlayer targetCopy)
    {
        CurseLevelPlayer clone = (CurseLevelPlayer)targetCopy;
        clone.curseLevel = curseLevel;
    }

    public override void SendClientChanges(ModPlayer clientPlayer)
    {
        CurseLevelPlayer clone = (CurseLevelPlayer)clientPlayer;

        if (clone.curseLevel != curseLevel)
        {
            SyncPlayer(-1, Main.myPlayer, false);
        }
    }
}
