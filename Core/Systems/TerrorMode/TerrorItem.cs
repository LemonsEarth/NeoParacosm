namespace NeoParacosm.Core.Systems.TerrorMode;

public class TerrorItem : GlobalItem
{
    public override bool InstancePerEntity => true;

    public virtual bool Applies(Item entity) => true;

    public sealed override bool AppliesToEntity(Item entity, bool lateInstantiation)
    {
        return true;
    }

    public override GlobalItem NewInstance(Item target)
    {
        return TerrorSystem.TerrorModeActive && Applies(target) ? base.NewInstance(target) : null;
    }
}
