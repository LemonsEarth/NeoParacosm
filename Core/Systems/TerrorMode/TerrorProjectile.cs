namespace NeoParacosm.Core.Systems.TerrorMode;

public class TerrorProjectile : GlobalProjectile
{
    public override bool InstancePerEntity => true;

    public virtual bool Applies(Projectile projectile, bool lateInstantiation) => true;

    public sealed override bool AppliesToEntity(Projectile projectile, bool lateInstantiation)
    {
        return TerrorSystem.TerrorModeActive && Applies(projectile, lateInstantiation);
    }
}
