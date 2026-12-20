using NeoParacosm.Core.Players.Mechanics;

namespace NeoParacosm.Content.Items.Accessories.Fishing;

public class BasicFishingLicense : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 48;
        Item.height = 34;
        Item.accessory = true;
        Item.value = Item.buyPrice(0, 0, 1, 0);
        Item.rare = ItemRarityID.Blue;
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        if (player.GetModPlayer<FishingPlayer>().fishingPower < 1)
        {
            player.GetModPlayer<FishingPlayer>().fishingPower = 1;
        }
    }
}
