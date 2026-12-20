using Terraria.GameContent.ItemDropRules;
using NeoParacosm.Content.Items.Accessories.Misc;

namespace NeoParacosm.Content.Items.Misc;

public class LootToken : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 999;
    }

    public override void SetDefaults()
    {
        Item.width = 30;
        Item.height = 30;
        Item.rare = ItemRarityID.White;
    }

    public override bool CanUseItem(Player player)
    {
        return false;
    }

    public override bool CanRightClick()
    {
        return true;
    }

    public override void ModifyItemLoot(ItemLoot itemLoot)
    {
        IItemDropRule bombRule = ItemDropRule.Common(ItemID.StickyBomb, 1, 5, 5);
        IItemDropRule grenadeRule = ItemDropRule.Common(ItemID.Grenade, 1, 15, 15);
        IItemDropRule campRule = ItemDropRule.Common(ItemID.Campfire, 1, 2, 2);
        IItemDropRule regenRule = ItemDropRule.Common(ItemID.BandofRegeneration, 1, 1, 1);
        IItemDropRule frostStoneRule = ItemDropRule.Common(ItemType<FrostStone>(), 1, 1, 1);
        IItemDropRule fireStoneRule = ItemDropRule.Common(ItemType<FireStone>(), 1, 1, 1);
        itemLoot.Add(new OneFromRulesRule(1, bombRule, grenadeRule, campRule, regenRule, frostStoneRule, fireStoneRule));
    }
}
