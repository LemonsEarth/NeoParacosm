using NeoParacosm.Content.Items.Materials;
using Terraria.Audio;
using Terraria.DataStructures;

namespace NeoParacosm.Content.Items.Weapons.Ranged;

public class TheGetaway : ModItem
{
    public override void SetStaticDefaults()
    {

    }

    public override void SetDefaults()
    {
        Item.damage = 2;
        Item.knockBack = 20f;
        Item.crit = 6;
        Item.DamageType = DamageClass.Ranged;
        Item.width = 44;
        Item.height = 24;
        Item.useTime = 60;
        Item.useAnimation = 60;
        Item.reuseDelay = 0;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.value = Item.sellPrice(0, 1);
        Item.rare = ItemRarityID.Blue;
        Item.shoot = ProjectileID.Bullet;
        Item.autoReuse = true;
        Item.useAmmo = AmmoID.Bullet;
        Item.shootSpeed = 20;
        Item.noMelee = true;
        Item.UseSound = SoundID.Item36;
    }

    public override Vector2? HoldoutOffset()
    {
        return null;
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        for (int i = 0; i < 6; i++)
        {
            var proj = Projectile.NewProjectileDirect(
                source,
                position,
                velocity.RotatedByRandom(Main.rand.NextFloat(-MathHelper.Pi / 6f, MathHelper.Pi / 6f)),
                type,
                2,
                knockback,
                player.whoAmI
                );
            proj.timeLeft = 15;
        }
        return false;
    }

    public override bool AltFunctionUse(Player player)
    {
        return false;
    }

    public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
    {

    }
}

public class TheGetawayChestItem : ModSystem
{
    public override void PostWorldGen()
    {
        LemonUtils.GenerateItemInChest(ItemType<TheGetaway>(), 0, 10, true);
    }
}