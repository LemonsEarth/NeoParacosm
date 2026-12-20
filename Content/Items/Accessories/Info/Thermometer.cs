using NeoParacosm.Core.Systems.TerrorMode;

namespace NeoParacosm.Content.Items.Accessories.Info;

public class Thermometer : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 56;
        Item.height = 56;
        Item.accessory = true;
        Item.value = Item.buyPrice(0, 2);
        Item.rare = ItemRarityID.Green;
    }

    public override void UpdateInfoAccessory(Player player)
    {
        player.TemperaturePlayer().ShowTemperature = true;
    }
}

public class FishFinderThermometerGlobalItem : GlobalItem
{
    public override bool AppliesToEntity(Item entity, bool lateInstantiation)
    {
        return entity.type == ItemID.FishFinder ||
            entity.type == ItemID.PDA ||
            entity.type == ItemID.CellPhone ||
            entity.type == ItemID.Shellphone;
    }

    public override void UpdateInfoAccessory(Item item, Player player)
    {
        player.TemperaturePlayer().ShowTemperature = true;
    }
}

public class FishFinderThermometerRecipe : ModSystem
{
    public override void PostAddRecipes()
    {
        foreach (var recipe in Main.recipe)
        {
            if (recipe.createItem.type == ItemID.FishFinder)
            {
                recipe.AddIngredient(ItemType<Thermometer>());
            }
        }
    }
}