using NeoParacosm.Core.Players.Mechanics;

namespace NeoParacosm.Content.Items.Consumables;

public class EnergyCrystal : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 20;
    }

    public override void SetDefaults()
    {
        Item.width = 22;
        Item.height = 26;
        Item.maxStack = 20;
        Item.rare = ItemRarityID.Green;
        Item.useAnimation = 10;
        Item.useTime = 10;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.consumable = true;
        Item.UseSound = SoundID.Item4;
    }

    public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
    {
        itemGroup = ContentSamples.CreativeHelper.ItemGroup.ConsumableThatDoesNotDamage;
    }

    public override bool CanUseItem(Player player)
    {
        return player.GetModPlayer<StaminaPlayer>().ConsumedEnergyCrystals < player.GetModPlayer<StaminaPlayer>().MaxConsumedEnergyCrystals;
    }

    public override bool? UseItem(Player player)
    {
        LemonUtils.DustCircle(player.Center, 16, 10, DustID.GemEmerald, 1.2f);

        player.GetModPlayer<StaminaPlayer>().ConsumedEnergyCrystals++;

        return true;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe(5);
        recipe.AddRecipeGroup(RecipeGroupID.Fruit, 5);
        recipe.Register();
    }
}
