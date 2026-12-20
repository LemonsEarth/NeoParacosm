using NeoParacosm.Content.Items.Placeable.Tiles.Dungeon;
using NeoParacosm.Core.Systems.TerrorMode;

namespace NeoParacosm.Core.Systems.World;

public class DungeonPactTileSystem : ModSystem
{
    public static void PlaceDungeonPactTiles() // Generated after wof and plantera kill
    {
        int count = LemonUtils.GetWorldSize() * 8; // Starting at the maximum amount of pact tiles that can be placed
        int attemptnum = 0;
        while (count > 0 && attemptnum < 2500)
        {
            attemptnum++;
            int i = WorldGen.genRand.Next(0, Main.maxTilesX);
            int j = WorldGen.genRand.Next((int)Main.rockLayer, Main.maxTilesY - 200);
            if (!WorldGen.InWorld(i, j)) continue;
            Tile tile = Main.tile[i, j];
            if (tile == null || !tile.HasTile)
            {
                continue;
            }

            if (tile.TileType == TileID.BlueDungeonBrick || tile.TileType == TileID.PinkDungeonBrick || tile.TileType == TileID.GreenDungeonBrick)
            {
                if (WorldGen.InWorld(i, j, 5) && !Main.tile[i, j - 1].HasTile)
                {
                    WorldGen.PlaceTile(i, j - 1, TileType<DungeonPactTile>());
                    count--;
                }
            }
        }
    }

    public override void PostWorldGen()
    {
        if (!TerrorSystem.TerrorModeActive) return;
        PlaceDungeonPactTiles();
    }
}
