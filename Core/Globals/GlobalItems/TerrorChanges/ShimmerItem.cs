namespace NeoParacosm.Core.Globals.GlobalItems.TerrorChanges;

public class ShimmerItem : GlobalItem
{
    public override void SetStaticDefaults()
    {
        for (int i = 0; i < ContentSamples.ItemsByType.Count; i++)
        {
            if (ItemID.Sets.ShimmerTransformToItem[i] > 0)
            {
                continue;
            }
            ItemID.Sets.ShimmerTransformToItem[i] = ItemID.Seagull;
        }
    }
}
