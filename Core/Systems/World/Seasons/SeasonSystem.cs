using NeoParacosm.Core.Systems.TerrorMode;
using NeoParacosm.Core.Systems.World.Seasons.Autumn;
using NeoParacosm.Core.Systems.World.Seasons.Spring;
using NeoParacosm.Core.Systems.World.Seasons.Summer;
using NeoParacosm.Core.Systems.World.Seasons.Winter;

namespace NeoParacosm.Core.Systems.World.Seasons;

public class SeasonSystem : ModSystem
{
    public static int CycleLength => 40;
    public static int DayCount => DayCountSystem.DayCount % CycleLength;

    EarlyAutumn EarlyAutumn => GetInstance<EarlyAutumn>();
    LateAutumn LateAutumn => GetInstance<LateAutumn>();
    EarlyWinter EarlyWinter => GetInstance<EarlyWinter>();
    LateWinter LateWinter => GetInstance<LateWinter>();
    EarlySpring EarlySpring => GetInstance<EarlySpring>();
    LateSpring LateSpring => GetInstance<LateSpring>();
    EarlySummer EarlySummer => GetInstance<EarlySummer>();
    LateSummer LateSummer => GetInstance<LateSummer>();
    public static Season CurrentSeason { get; set; }

    public override void ClearWorld()
    {
        CurrentSeason = EarlyAutumn;
    }

    public override void PreUpdateWorld()
    {
        if (!TerrorSystem.TerrorModeActive) return;
        SetCurrentSeason();
        CurrentSeason.Update();
    }

    public void SetCurrentSeason()
    {
        switch (DayCount)
        {
            case >= 0 and < 5:
                CurrentSeason = EarlyAutumn;
                break;
            case >= 5 and < 10:
                CurrentSeason = LateAutumn;
                break;
            case >= 10 and < 15:
                CurrentSeason = EarlyWinter;
                break;
            case >= 15 and < 20:
                CurrentSeason = LateWinter;
                break;
            case >= 20 and < 25:
                CurrentSeason = EarlySpring;
                break;
            case >= 25 and < 30:
                CurrentSeason = LateSpring;
                break;
            case >= 30 and < 35:
                CurrentSeason = EarlySummer;
                break;
            case >= 35 and < 40:
                CurrentSeason = LateSummer;
                break;
        }
    }
}
