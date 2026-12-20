namespace NeoParacosm.Content.Items.Accessories.Info;

public class PocketCalendar : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 44;
        Item.height = 44;
        Item.accessory = true;
        Item.value = Item.buyPrice(0, 2);
        Item.rare = ItemRarityID.Green;
    }

    public override void UpdateInfoAccessory(Player player)
    {
        player.GetModPlayer<PocketCalendarPlayer>().ShowDaysPassed = true;
    }
}

public class FishFinderPocketCalendarGlobalItem : GlobalItem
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
        player.GetModPlayer<PocketCalendarPlayer>().ShowDaysPassed = true;
    }
}

public class FishFinderPocketCalendarRecipe : ModSystem
{
    public override void PostAddRecipes()
    {
        foreach (var recipe in Main.recipe)
        {
            if (recipe.createItem.type == ItemID.FishFinder)
            {
                recipe.AddIngredient(ItemType<PocketCalendar>());
            }
        }
    }
}

public class PocketCalendarPlayer : ModPlayer
{
    public bool ShowDaysPassed { get; set; } = false;

    public override void ResetInfoAccessories()
    {
        ShowDaysPassed = false;
    }

    public override void RefreshInfoAccessoriesFromTeamPlayers(Player otherPlayer)
    {
        if (otherPlayer.GetModPlayer<PocketCalendarPlayer>().ShowDaysPassed)
        {
            ShowDaysPassed = true;
        }
    }
}