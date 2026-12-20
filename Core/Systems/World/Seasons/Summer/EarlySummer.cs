using NeoParacosm.Content.Items.Placeable.Tiles.Ice;
using Terraria.WorldBuilding;

namespace NeoParacosm.Core.Systems.World.Seasons.Summer;

public class EarlySummer : Season
{
    public override float Temperature => 30;

    public override void Update()
    {
        // Melting random snow blocks AND ice blocks
        for (int i = 0; i < 10; i++)
        {
            int randX = Main.rand.Next(0, Main.maxTilesX);
            if (randX > GenVars.snowOriginLeft && randX < GenVars.snowOriginRight)
            {
                if (!Main.rand.NextBool(5))
                {
                    continue;
                }
            }
            int randY = Main.rand.Next(0, (int)Main.worldSurface);
            Tile tile = Main.tile[randX, randY];
            if (tile.HasTile && tile.TileType == TileType<WinterSnowBlock>() || tile.TileType == TileID.IceBlock)
            {
                if (!Main.tile[randX, randY - 1].HasTile || !Main.tile[randX, randY + 1].HasTile || !Main.tile[randX - 1, randY].HasTile || !Main.tile[randX + 4, randY].HasTile)
                {
                    WorldGen.KillTile(randX, randY, noItem: true);
                    if (tile.TileType == TileID.IceBlock)
                    {
                        WorldGen.PlaceLiquid(randX, randY, (byte)LiquidID.Water, byte.MaxValue);
                    }
                }
            }
        }
    }
}
