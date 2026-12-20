namespace NeoParacosm.Core.Systems.World.Seasons.Autumn;

public class LateAutumn : Season
{
    public override float Temperature => -15;

    public override void Update()
    {
        // It rain forever
        Main.StartRain();
        Main.windSpeedTarget *= 1.02f;

        // Occasionally, water forms
        if (Main.rand.NextBool(30))
        {
            int randX = Main.rand.Next(0, Main.maxTilesX);
            int randY = Main.rand.Next(0, (int)Main.worldSurface);
            Tile tile = Main.tile[randX, randY];
            if (tile.HasTile && !Main.tile[randX, randY - 1].HasTile)
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        WorldGen.PlaceLiquid(randX + i, randY + j, (byte)LiquidID.Water, byte.MaxValue);
                    }
                }
            }
        }
    }
}
