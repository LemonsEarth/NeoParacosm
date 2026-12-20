using NeoParacosm.Core.Players.Mechanics;

namespace NeoParacosm.Content.Items.Accessories.Misc;

public class UndeadAmulet : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 40;
        Item.height = 36;
        Item.accessory = true;
        Item.value = Item.buyPrice(0, 8);
        Item.rare = ItemRarityID.Red;
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.GetModPlayer<CurseLevelPlayer>().undeadAmulet = true;
        player.buffImmune[BuffID.ShadowCandle] = true;
    }
}
