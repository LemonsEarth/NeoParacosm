using NeoParacosm.Content.Items.Materials;
using NeoParacosm.Content.Projectiles.Friendly.Melee;
using Terraria.Audio;
using Terraria.DataStructures;

namespace NeoParacosm.Content.Items.Weapons.Melee;

public class BeastClaws : ModItem
{
    public override void SetStaticDefaults()
    {
        //Item.staff[Type] = true;

    }

    public override void SetDefaults()
    {
        Item.damage = 10;
        Item.DamageType = DamageClass.Melee;
        Item.width = 48;
        Item.height = 48;
        Item.useTime = 8;
        Item.useAnimation = 24;
        Item.reuseDelay = 15;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.knockBack = 5;
        Item.value = Item.buyPrice(gold: 5);
        Item.rare = ItemRarityID.Green;
        //Item.UseSound = SoundID.DD2_BetsysWrathShot with { PitchRange = (1f, 1.5f) };
        Item.autoReuse = true;
        Item.shoot = ProjectileType<BeastClawsSlash>();
        Item.shootSpeed = 5;
        Item.noUseGraphic = true;
        Item.noMelee = true;
    }

    public override void ModifyWeaponCrit(Player player, ref float crit)
    {
        float boost = (1 - player.GetLifePercent()) * 50;
        if (player.wereWolf || player.merman)
        {
            boost *= 2;
        }
        crit += boost;
    }

    public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
    {
        if (player.wereWolf || player.merman)
        {
            float boost = 30;
            boost *= 1 + (1 - player.GetLifePercent());
            damage.Base += boost;
        }
    }

    public override float UseSpeedMultiplier(Player player)
    {
        float lifePercent = player.GetLifePercent();
        float boost = 2 - lifePercent;
        if (player.wereWolf || player.merman)
        {
            boost *= 2;
        }
        return boost;
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        SoundEngine.PlaySound(SoundID.DD2_BetsysWrathShot with { PitchRange = (2f, 2.5f) }, player.Center);
        return true;
    }

    public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
    {
        float maxRange = 64 * (2 - player.GetLifePercent());
        if (player.wereWolf || player.merman)
        {
            maxRange *= 2;
        }
        position = player.Center +
            velocity
            .SafeNormalize(Vector2.Zero)
            .RotatedBy(Main.rand.NextFloat(-MathHelper.Pi / 8f, MathHelper.Pi / 8f))
            * Main.rand.NextFloat(32, maxRange);
        //velocity = velocity.RotatedBy(Main.rand.NextFloat(-MathHelper.Pi / 6f, MathHelper.Pi / 6f));
    }
}


public class BeastClawsShopNPC : GlobalNPC
{
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return entity.type == NPCID.BestiaryGirl;
    }

    public override void ModifyShop(NPCShop shop)
    {
        shop.Add(ItemType<BeastClaws>(), Condition.TimeNight);
    }
}