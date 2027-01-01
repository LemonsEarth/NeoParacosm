using NeoParacosm.Core.Systems.TerrorMode;

namespace NeoParacosm.Core.Globals.GlobalItems.TerrorChanges;

public class HealingItem : TerrorItem
{
    public override bool InstancePerEntity => true;

    public override bool Applies(Item entity)
    {
        return entity.healLife > 0;
    }
}

public class HealingItemPlayer : ModPlayer
{
    public override void PreUpdateMovement()
    {
        if (TerrorSystem.TerrorModeActive && Player.HeldItem.healLife > 0 && Player.ItemAnimationActive)
        {
            Player.velocity.X *= 0.9f;
        }
    }
}
