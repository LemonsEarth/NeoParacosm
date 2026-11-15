using NeoParacosm.Content.Items.Materials;
using Terraria.Audio;
using Terraria.DataStructures;

namespace NeoParacosm.Content.Items.Weapons.Ranged;

public class BlackCannon : ModItem
{
    public override void SetDefaults()
    {
        Item.damage = 24;
        Item.knockBack = 8f;
        Item.crit = 6;
        Item.DamageType = DamageClass.Ranged;
        Item.width = 72;
        Item.height = 30;
        Item.useTime = 30;
        Item.useAnimation = 30;
        Item.reuseDelay = 0;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.value = Item.sellPrice(0, 5);
        Item.rare = ItemRarityID.Yellow;
        Item.shoot = ProjectileID.Bullet;
        Item.autoReuse = true;
        Item.useAmmo = AmmoID.Bullet;
        Item.shootSpeed = 20;
        Item.noMelee = true;
        Item.UseSound = SoundID.Item36;
    }

    public override Vector2? HoldoutOffset()
    {
        return Main.rand.NextVector2Circular(2, 2);
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        for (int i = 0; i < 6; i++)
        {
            Projectile.NewProjectileDirect(
                source,
                position + velocity.SafeNormalize(Vector2.Zero) * 40,
                velocity.RotatedByRandom(Main.rand.NextFloat(-MathHelper.Pi / 6f, MathHelper.Pi / 6f)),
                type,
                damage,
                knockback,
                player.whoAmI
                );

            Projectile.NewProjectileDirect(
                source,
                position + velocity.SafeNormalize(Vector2.Zero) * 10,
                velocity.RotatedByRandom(Main.rand.NextFloat(-MathHelper.Pi / 6f, MathHelper.Pi / 6f)),
                ProjectileID.BlackBolt,
                damage * 2,
                knockback,
                player.whoAmI
                );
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

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient(ItemID.OnyxBlaster, 1);
        recipe.AddIngredient(ItemID.QuadBarrelShotgun, 1);
        recipe.AddIngredient(ItemID.TacticalShotgun, 1);
        recipe.AddIngredient(ItemID.ShroomiteBar, 12);
        recipe.AddTile(TileID.MythrilAnvil);
        recipe.Register();
    }
}
