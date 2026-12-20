using NeoParacosm.Content.Items.Placeable.Tiles.Ice;

namespace NeoParacosm.Core.Systems.World.Seasons.Spring;

public class EarlySpring : Season
{
    public override float Temperature => 5;

    public override void Update()
    {
        // Melting random snow blocks
        for (int i = 0; i < 1; i++)
        {
            int randX = Main.rand.Next(0, Main.maxTilesX);
            int randY = Main.rand.Next(0, (int)Main.worldSurface);
            Tile tile = Main.tile[randX, randY];
            if (tile.HasTile && tile.TileType == TileType<WinterSnowBlock>())
            {
                if (!Main.tile[randX, randY - 1].HasTile || !Main.tile[randX, randY + 1].HasTile || !Main.tile[randX - 1, randY].HasTile || !Main.tile[randX + 4, randY].HasTile)
                {
                    WorldGen.KillTile(randX, randY, noItem: true);
                }
            }
        }
    }
}
