using NeoParacosm.Content.Items.Weapons.Magic.Spells;
using Terraria.Localization;

namespace NeoParacosm.Content.Items.Armor.Melee.DeathKnight;

[AutoloadEquip(EquipType.Body)]
public class DeathKnightChestplate : ModItem
{
    static readonly float damageBoost = 4;
    static readonly float meleeSpeedBoost = 12;
    static readonly float elementalDamageBoost = 15;
    public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(damageBoost, meleeSpeedBoost, elementalDamageBoost);

    public override void SetDefaults()
    {
        Item.width = 34;
        Item.height = 22;
        Item.defense = 17;
        Item.rare = ItemRarityID.Yellow;
        Item.value = Item.sellPrice(0, 3, 0, 0);
    }

    public override void UpdateEquip(Player player)
    {
        player.GetDamage(DamageClass.Melee) += damageBoost / 100f;
        player.GetDamage(DamageClass.Magic) += damageBoost / 100f;
        player.GetAttackSpeed(DamageClass.Melee) += meleeSpeedBoost / 100f;
        player.AddElementalDamageBoost(SpellElement.Holy, elementalDamageBoost / 100f);
        player.AddElementalDamageBoost(SpellElement.Lightning, elementalDamageBoost / 100f);
    }

    public override void AddRecipes()
    {

    }
}
