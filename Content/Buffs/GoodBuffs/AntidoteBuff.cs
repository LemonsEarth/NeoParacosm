using NeoParacosm.Content.Buffs.Debuffs;

namespace NeoParacosm.Content.Buffs.GoodBuffs;

public class AntidoteBuff : ModBuff
{
    public override void Update(Player player, ref int buffIndex)
    {
        player.buffImmune[BuffType<InfectedCorrupt>()] = true;
        player.buffImmune[BuffType<InfectedCrimson>()] = true;
    }
}
