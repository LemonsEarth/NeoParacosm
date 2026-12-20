using Terraria.WorldBuilding;
using NeoParacosm.Core.Systems.Particles;
using NeoParacosm.Core.Systems.Particles.Renderers;

namespace NeoParacosm.Core.Systems.World.Seasons.Winter;

public class EarlyWinter : Season
{
    public override float Temperature => -30;

    public override void Update()
    {
        int chance = (3 / LemonUtils.GetWorldSize()) + 1;
        if (Main.rand.NextBool(chance))
        {
            int amount = 2;
            for (int i = 0; i < amount; i++)
            {
                Vector2 randPos = new Vector2(
                    Main.rand.Next(0, Main.maxTilesX) * 16,
                    Main.rand.Next((int)(Main.worldSurface * 0.35f), (int)(Main.worldSurface * 0.35f + 10)) * 16);
                if (randPos.X > GenVars.desertHiveLeft && randPos.X < GenVars.desertHiveRight)
                {
                    continue;
                }
                ParticleSystem.SpawnParticle<AfterDustParticleRendererForSnowballs>(
                    ParticleID.SnowBall,
                    randPos,
                    new Vector2(0, Main.rand.Next(2, 5)),
                    Color.White,
                    1f,
                    Main.rand.NextFloat(1f, 2f)
                    );
            }
            /*Projectile.NewProjectileDirect(
                new EntitySource_Misc("EarlyWinterSnowball"),
                randPos,
                Vector2.Zero,
                ProjectileType<FallingSnowball>(),
                10,
                5f
                );*/
        }

        /*if ((int)Main.timeForVisualEffects % 180 == 0)
        {

        ParticleSystem.SpawnParticle<AfterDustParticleRendererForSnowballs>(
                ParticleID.SnowBall,
                Main.MouseWorld,
                new Vector2(0, Main.rand.Next(2, 5)),
                Color.White,
                1f,
                Main.rand.NextFloat(1f, 2f)
                );
        }*/
    }
}
