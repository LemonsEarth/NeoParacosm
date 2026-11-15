using NeoParacosm.Content.Items.Weapons.Magic.Spells;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace NeoParacosm.Content.Items.Armor.Ranged.Martian;

[AutoloadEquip(EquipType.Body)]
public class MartianPowerArmor : ModItem
{
    static readonly float damageBoost = 15;
    static readonly float attackSpeedBoost = 12;
    static readonly int minionBoost = 1;
    static readonly int sentryBoost = 1;
    public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(damageBoost, attackSpeedBoost, minionBoost, sentryBoost);

    public override void SetDefaults()
    {
        Item.width = 36;
        Item.height = 24;
        Item.defense = 17;
        Item.rare = ItemRarityID.Yellow;
        Item.value = Item.sellPrice(0, 3, 0, 0);
    }

    public override void UpdateEquip(Player player)
    {
        player.GetDamage(DamageClass.Ranged) += damageBoost / 100f;
        player.GetDamage(DamageClass.Summon) += damageBoost / 100f;
        player.GetAttackSpeed(DamageClass.Ranged) += attackSpeedBoost / 100f;
        player.maxMinions += minionBoost;
        player.maxTurrets += sentryBoost;
    }
}

public class MartianPowerArmorDropNPC : GlobalNPC
{
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return entity.type == NPCID.MartianOfficer || entity.type == NPCID.MartianEngineer;
    }

    public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.Common(ItemType<MartianPowerArmor>(), 20, 1, 1));
    }
}
