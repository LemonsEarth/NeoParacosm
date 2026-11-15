using NeoParacosm.Content.Items.Weapons.Magic.Spells;
using NeoParacosm.Content.Projectiles.Friendly.Special;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace NeoParacosm.Content.Items.Armor.Ranged.Martian;

[AutoloadEquip(EquipType.Head)]
public class MartianPowerHelm : ModItem
{
    static readonly float damageBoost = 15;
    static readonly float critChanceBoost = 10;
    static readonly int minionBoost = 1;
    static readonly int sentryBoost = 1;
    static readonly int minionBoostSet = 2;
    static readonly int sentryBoostSet = 2;
    static readonly int mountDamageBoostSet = 20;
    static readonly int mountCritChanceBoostSet = 10;
    public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(damageBoost, critChanceBoost, minionBoost, sentryBoost);

    public static LocalizedText setBonusText;

    public override void SetStaticDefaults()
    {
        setBonusText = this.GetLocalization("SetBonus");
    }

    public override void SetDefaults()
    {
        Item.width = 28;
        Item.height = 28;
        Item.defense = 16;
        Item.rare = ItemRarityID.Yellow;
        Item.value = Item.sellPrice(0, 3, 0, 0);
    }

    public override void UpdateEquip(Player player)
    {
        player.GetDamage(DamageClass.Ranged) += damageBoost / 100f;
        player.GetDamage(DamageClass.Summon) += damageBoost / 100f;
        player.GetCritChance(DamageClass.Ranged) += critChanceBoost;
        player.maxMinions += minionBoost;
        player.maxTurrets += sentryBoost;
    }

    public override void UpdateInventory(Player player)
    {

    }

    public override bool IsArmorSet(Item head, Item body, Item legs)
    {
        return body.type == ItemType<MartianPowerArmor>() && legs.type == ItemType<MartianHoverModule>();
    }

    public override void UpdateArmorSet(Player player)
    {
        player.setBonus = setBonusText.Value;
        player.maxMinions += minionBoostSet;
        player.maxTurrets += sentryBoostSet;

        if (player.mount.Active)
        {
            player.GetDamage(DamageClass.Ranged) += mountDamageBoostSet / 100f;
            player.GetDamage(DamageClass.Summon) += mountDamageBoostSet / 100f;
            player.GetCritChance(DamageClass.Ranged) += mountCritChanceBoostSet;
        }

        player.GetModPlayer<MartianPowerArmorPlayer>().Active = true;
    }
}

public class MartianPowerArmorPlayer : ModPlayer
{
    public bool Active { get; set; } = false;

    public override void ResetEffects()
    {
        Active = false;
    }
}

public class MartianPowerHelmDropNPC : GlobalNPC
{
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return entity.type == NPCID.MartianSaucerCore;
    }

    public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.Common(ItemType<MartianPowerHelm>(), 5, 1, 1));
    }
}