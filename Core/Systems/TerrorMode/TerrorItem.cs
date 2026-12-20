namespace NeoParacosm.Core.Systems.TerrorMode;

public class TerrorItem : GlobalItem
{
    public override bool InstancePerEntity => true;

    public virtual bool Applies(Item entity, bool lateInstantiation) => true;

    public sealed override bool AppliesToEntity(Item entity, bool lateInstantiation)
    {
        return TerrorSystem.TerrorModeActive && Applies(entity, lateInstantiation);
    }
}
