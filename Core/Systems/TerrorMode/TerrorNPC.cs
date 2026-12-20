namespace NeoParacosm.Core.Systems.TerrorMode;

public class TerrorNPC : GlobalNPC
{
    public override bool InstancePerEntity => true;

    public virtual bool Applies(NPC NPC, bool lateInstantiation) => true;

    public sealed override bool AppliesToEntity(NPC NPC, bool lateInstantiation)
    {
        return TerrorSystem.TerrorModeActive && Applies(NPC, lateInstantiation);
    }
}
