using NeoParacosm.Core.Players.Mechanics;

namespace NeoParacosm.Content.Items.Consumables;

public class InventoryPouch : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 100;
    }

    public override void SetDefaults()
    {
        Item.width = 24;
        Item.height = 24;
        Item.maxStack = 9999;
        Item.rare = ItemRarityID.Green;
        Item.useAnimation = 20;
        Item.useTime = 20;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.consumable = true;
        Item.UseSound = SoundID.Grab;
    }

    public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
    {
        itemGroup = ContentSamples.CreativeHelper.ItemGroup.BuffPotion;
    }

    public override bool CanUseItem(Player player)
    {
        return player.GetModPlayer<InventorySlotLockPlayer>().MaxSlots < 50;
    }

    public override bool? UseItem(Player player)
    {
        //Main.NewText(player.GetModPlayer<InventorySlotLockPlayer>().MaxSlots);
        if (player.GetModPlayer<InventorySlotLockPlayer>().MaxSlots < 50)
            player.GetModPlayer<InventorySlotLockPlayer>().MaxSlots++;

        return true;
    }
}
