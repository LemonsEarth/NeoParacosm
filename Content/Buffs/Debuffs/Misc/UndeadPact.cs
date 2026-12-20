namespace NeoParacosm.Content.Buffs.Debuffs.Misc;

public class UndeadPact : ModBuff
{
    public override void SetStaticDefaults()
    {
        Main.debuff[Type] = true;
        Main.buffNoTimeDisplay[Type] = true;
        BuffID.Sets.LongerExpertDebuff[Type] = false;
    }

    public override void Update(Player player, ref int buffIndex)
    {
        if (Main.myPlayer == player.whoAmI)
        {
            player.GetDamage(DamageClass.Generic) *= 0;
        }
    }
}
