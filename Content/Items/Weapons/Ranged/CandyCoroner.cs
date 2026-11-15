using NeoParacosm.Content.Items.Materials;
using Terraria.Audio;
using Terraria.DataStructures;

namespace NeoParacosm.Content.Items.Weapons.Ranged;

public class CandyCoroner : ModItem
{
    public override void SetDefaults()
    {
        ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        Item.damage = 40;
        Item.knockBack = 3f;
        Item.crit = 10;
        Item.DamageType = DamageClass.Ranged;
        Item.width = 84;
        Item.height = 58;
        Item.useTime = 5;
        Item.useAnimation = 50;
        Item.reuseDelay = 45;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.value = Item.sellPrice(0, 5);
        Item.rare = ItemRarityID.Yellow;
        Item.shoot = ProjectileID.CandyCorn;
        Item.autoReuse = true;
        Item.useAmmo = AmmoID.CandyCorn;
        Item.shootSpeed = 35;
        Item.noMelee = true;
        Item.UseSound = SoundID.Item11;
    }

    public override Vector2? HoldoutOffset()
    {
        return new Vector2(-16, -16) + Main.rand.NextVector2Circular(1, 1);
    }

    int shootCount = 0;
    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        shootCount++;
        SoundEngine.PlaySound(SoundID.Item11, player.Center);
        return true;
    }

    public override bool AltFunctionUse(Player player)
    {
        return true;
    }

    public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
    {
        if (player.altFunctionUse == 2)
        {
            type = ProjectileID.JackOLantern;
            damage *= 3;
            knockback *= 5;
            velocity = velocity.RotatedBy(Main.rand.NextFloat(-MathHelper.Pi / 8f, MathHelper.Pi / 8f));
            shootCount = 0;
            Item.useTime = 5;
            Item.useAnimation = 50;
            Item.reuseDelay = 75;
        }
        else
        {
            Item.useTime = 5;
            Item.useAnimation = 50;
            Item.reuseDelay = 45;
        }
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient(ItemID.CandyCornRifle, 1);
        recipe.AddIngredient(ItemID.JackOLanternLauncher, 1);
        recipe.AddIngredient(ItemID.ClockworkAssaultRifle, 1);
        recipe.AddTile(TileID.MythrilAnvil);
        recipe.Register();
    }
}
