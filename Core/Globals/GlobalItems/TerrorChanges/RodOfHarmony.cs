using NeoParacosm.Core.Systems.TerrorMode;
using System.Linq;

namespace NeoParacosm.Core.Globals.GlobalItems.TerrorChanges;

public class RodOfHarmony : TerrorItem
{
    public override bool InstancePerEntity => true;
    public override bool Applies(Item entity)
    {
        return entity.type == ItemID.RodOfHarmony;
    }

    public override bool? UseItem(Item item, Player player)
    {
        if (Main.npc.Any(npc => npc.active && npc.boss))
        {
            player.AddBuff(BuffID.ChaosState, 300);
        }
        return null;
    }
}
