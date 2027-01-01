using NeoParacosm.Content.Items.Ammo;
using NeoParacosm.Content.Projectiles.Friendly.Magic;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;

namespace NeoParacosm.Content.Items.Weapons.Magic;

public class GlowingCargoBag : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.staff[Type] = false;
    }

    public override void SetDefaults()
    {
        Item.damage = 60;
        Item.DamageType = DamageClass.Magic;
        Item.width = 48;
        Item.height = 44;
        Item.useTime = 45;
        Item.useAnimation = 45;
        Item.reuseDelay = 0;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.knockBack = 3;
        Item.value = Item.sellPrice(gold: 5);
        Item.rare = ItemRarityID.Yellow;
        Item.UseSound = SoundID.Item45;
        Item.autoReuse = true;
        Item.mana = 24;
        Item.shoot = ProjectileType<GiantGlowingMushroom>();
        //Item.useAmmo = ItemType<GlowingMushroomSpore>();
        Item.shootSpeed = 10;
        Item.noMelee = true;
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {

        return true;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient(ItemType<GlowingSporeSack>(), 1);
        recipe.AddIngredient(ItemID.ShroomiteBar, 10);
        recipe.AddTile(TileID.Autohammer);
        recipe.Register();
    }
}