using NeoParacosm.Content.Projectiles.Hostile.Ice;
using NeoParacosm.Core.Systems.Particles;
using NeoParacosm.Core.Systems.Particles.Renderers;
using NeoParacosm.Core.Systems.TerrorMode;

namespace NeoParacosm.Content.Items.Placeable.Tiles.Ice;

public class WinterSnowBlock : ModTile
{
    public override string Texture => "Terraria/Images/Tiles_" + TileID.SnowBlock;

    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = true;
        Main.tileBlockLight[Type] = true;
        Main.tileBrick[Type] = true;
        DustType = DustID.SnowBlock;

        HitSound = SoundID.Item48;

        MineResist = 0.5f;
        AddMapEntry(new Color(211, 236, 241));
        TileID.Sets.Snow[Type] = true;
        TileID.Sets.SnowBiome[Type] = 3;
        TileID.Sets.CanBeClearedDuringOreRunner[Type] = false;
        TileID.Sets.HasSlopeFrames[Type] = true;
        TileID.Sets.Conversion.Snow[Type] = true;
        TileID.Sets.ChecksForMerge[Type] = true;
        TileID.Sets.Falling[Type] = true;
        TileID.Sets.FallingBlockProjectile[Type] = new TileID.Sets.FallingBlockProjectileInfo(ProjectileType<FallingSnowball>(), 10);
    }

    public override void RandomUpdate(int i, int j)
    {
        if (!TerrorSystem.TerrorModeActive)
        {
            return;
        }
        if (!WorldGen.SolidTile(i + 1, j))
        {
            ParticleSystem.SpawnParticle<AfterDustParticleRendererForSnowballs>(
                ParticleID.SnowBall,
                new Vector2(i + 1, j) * 16,
                new Vector2(0, Main.rand.Next(2, 5)),
                Color.White,
                1f,
                Main.rand.NextFloat(1f, 2f)
                );
            if (Main.rand.NextBool(4))
            {
                WorldGen.KillTile(i, j, noItem: true);
                return;
            }

        }
        if (!WorldGen.SolidTile(i - 1, j))
        {
            ParticleSystem.SpawnParticle<AfterDustParticleRendererForSnowballs>(
                ParticleID.SnowBall,
                new Vector2(i - 1, j) * 16,
                new Vector2(0, Main.rand.Next(2, 5)),
                Color.White,
                1f,
                Main.rand.NextFloat(1f, 2f)
                );
            if (Main.rand.NextBool(4))
            {
                WorldGen.KillTile(i, j, noItem: true);
                return;
            }
        }
    }
}

// Bullshit attempt to make trees work and shi that failed, thanks claude

/*public class TreeInSnowTile : GlobalTile
{
    public override void Load()
    {
        On_WorldGen.GetTreeType += On_WorldGen_GetTreeType;
        On_WorldGen.CheckTree += On_WorldGen_CheckTree;
    }

    private void On_WorldGen_CheckTree(On_WorldGen.orig_CheckTree orig, int i, int j)
    {
        // Get the tile below the tree
        Tile tileBelow = Main.tile[i, j + 1];
        int tileBelowType = tileBelow.HasTile ? tileBelow.TileType : -1;

        // Check if the tile below is our custom snow block
        bool isCustomSnow = tileBelowType == TileType<WinterSnowBlock>();

        if (isCustomSnow && tileBelow != null)
        {
            // Temporarily convert to vanilla snow (147) for the validation check
            ushort originalType = tileBelow.TileType;
            Main.tile[i, j + 1].TileType = 147; // Vanilla snow type

            try
            {
                // Call the original CheckTree - it will now see vanilla snow and pass validation
                orig(i, j);
            }
            finally
            {
                // Restore our custom snow block
                Main.tile[i, j + 1].TileType = originalType;
            }
        }
        else
        {
            // Not our custom block, run normally
            orig(i, j);
        }
    }

    private static TreeTypes On_WorldGen_GetTreeType(On_WorldGen.orig_GetTreeType orig, int tileType)
    {
        if (tileType == TileType<WinterSnowBlock>())
        {
            return TreeTypes.Snow;
        }
        return orig(tileType);
    }

    public override void RandomUpdate(int i, int j, int type)
    {
        if (type == TileID.Trees)
        {
            Tile tileAbove;
            if ((tileAbove = Framing.GetTileSafely(i, j - 1)).HasTile && tileAbove.TileType == TileID.Trees)
            {
                return;
            }
            Tile tileRight;
            Tile tileLeft;
            if (((tileRight = Framing.GetTileSafely(i + 1, j)).HasTile && tileRight.TileType == TileType<WinterSnowBlock>())
                || ((tileLeft = Framing.GetTileSafely(i - 1, j)).HasTile && tileLeft.TileType == TileType<WinterSnowBlock>()))
            {
                WorldGen.KillTile(i, j, noItem: true);
                WorldGen.PlaceTile(i, j, TileType<WinterSnowBlock>());
            }
        }
    }
}*/
