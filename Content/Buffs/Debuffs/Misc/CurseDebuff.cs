using Terraria.Localization;
using NeoParacosm.Core.Players.Mechanics;

namespace NeoParacosm.Content.Buffs.Debuffs.Misc;

public class CurseDebuff : ModBuff
{
    int curseLevel = 0;
    public override LocalizedText Description => base.Description.WithFormatArgs(curseLevel);

    public override void SetStaticDefaults()
    {
        Main.debuff[Type] = true;
        BuffID.Sets.LongerExpertDebuff[Type] = false;
        BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        Main.buffNoTimeDisplay[Type] = true;
    }

    public override void Update(Player player, ref int buffIndex)
    {
        curseLevel = player.GetModPlayer<CurseLevelPlayer>().curseLevel;
    }

    public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
    {
        tip = base.Description.WithFormatArgs(curseLevel).Value;
        rare = ItemRarityID.Orange;
    }
}
