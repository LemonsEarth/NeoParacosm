using NeoParacosm.Core.Systems.Particles;
using NeoParacosm.Core.Systems.Particles.Renderers;
using Terraria.WorldBuilding;

namespace NeoParacosm.Core.Systems.World.Seasons.Winter;

public class LateWinter : Season
{
    public override float Temperature => -45;

    public override void Update()
    {
        int chance = (10 / LemonUtils.GetWorldSize()) + 1;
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

            for (int i = 0; i < 5; i++)
            {
                int randX = Main.rand.Next(1, Main.maxTilesX);
                int randY = Main.rand.Next(1, (int)Main.worldSurface);
                Tile tile = Main.tile[randX, randY];
                if (!tile.HasTile 
                    && tile.LiquidType == LiquidID.Water 
                    && tile.LiquidAmount > byte.MaxValue * 0.5f)
                {
                    WorldGen.PlaceTile(randX, randY, TileID.BreakableIce, true);
                }
            }
        }
    }
}
