using Terraria.Localization;

namespace NeoParacosm.Core.Systems.World.Seasons;

public abstract class Season : ModSystem
{
    public LocalizedText SeasonName => Language.GetText($"Mods.NeoParacosm.Seasons.{GetType().Name}.Name");
    public virtual float Temperature => 0;
    public abstract void Update();
}
