namespace NeoParacosm.Core.Systems.World.Seasons.Winter;

public class LateWinter : Season
{
    public override float Temperature => -45;

    public override void Update()
    {
        if (Main.rand.NextBool((5 / LemonUtils.GetWorldSize()) + 1))
        {
            /*Vector2 randPos = new Vector2(
                Main.rand.Next(0, Main.maxTilesX) * 16,
                Main.rand.Next((int)(Main.worldSurface * 0.35f), (int)(Main.worldSurface * 0.35f + 10)) * 16);
            Projectile.NewProjectileDirect(
                new EntitySource_Misc("EarlyWinterSnowball"),
                randPos,
                Vector2.Zero,
                ProjectileType<FallingSnowball>(),
                10,
                5f
                );*/

            // Freeze water
            for (int i = 0; i < 5; i++)
            {
                int randX = Main.rand.Next(1, Main.maxTilesX);
                int randY = Main.rand.Next(1, (int)Main.worldSurface);
                Tile tile = Main.tile[randX, randY];
                Tile tileAbove = Main.tile[randX, randY - 1];
                if (!tile.HasTile && !tileAbove.HasTile
                    && tile.LiquidType == LiquidID.Water && tile.LiquidAmount > byte.MaxValue * 0.5f
                    && tileAbove.LiquidAmount == 0)
                {
                    WorldGen.PlaceTile(randX, randY, TileID.IceBlock, false);
                }
            }
        }
    }
}
