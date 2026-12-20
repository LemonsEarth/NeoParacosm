using NeoParacosm.Core.Systems.TerrorMode;
using System.Collections.Generic;

namespace NeoParacosm.Core.Players.Changes;

public class PickaxePowerPlayer : ModPlayer
{
    public override void Load()
    {
        On_Player.GetPickaxeDamage += On_Player_GetPickaxeDamage;
    }

    public static Dictionary<int, int> PickaxePowerByTileType = new Dictionary<int, int>
    {
        { TileID.Copper, 35 },
        { TileID.Tin, 35 },
        { TileID.Iron, 35 },
        { TileID.Lead, 35 },
        { TileID.Silver, 40 },
        { TileID.Tungsten, 40 },
        { TileID.Gold, 45 },
        { TileID.Platinum, 45 },
        { TileID.Demonite, 55 },
        { TileID.Crimtane, 55 },
        { TileID.Meteorite, 55 },
    };

    private int On_Player_GetPickaxeDamage(On_Player.orig_GetPickaxeDamage orig, Player self, int x, int y, int pickPower, int hitBufferIndex, Tile tileTarget)
    {
        if (TerrorSystem.TerrorModeActive)
        {
            if (PickaxePowerByTileType.ContainsKey(tileTarget.TileType))
            {
                var power = PickaxePowerByTileType[tileTarget.TileType];
                if (pickPower < power)
                {
                    return 0;
                }
            }
        }
        return orig(self, x, y, pickPower, hitBufferIndex, tileTarget);
    }
}