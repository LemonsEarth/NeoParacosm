namespace NeoParacosm.Core.Systems.TerrorMode;

public class TerrorNPC : GlobalNPC
{
    public override bool InstancePerEntity => true;

    public virtual bool Applies(NPC NPC) => true;

    public override bool AppliesToEntity(NPC NPC, bool lateInstantiation)
    {
        return true;
    }

    public override GlobalNPC NewInstance(NPC target)
    {
        return TerrorSystem.TerrorModeActive && Applies(target) ? base.NewInstance(target) : null;
    }
}
