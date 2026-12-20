using NeoParacosm.Content.Items.Placeable.Tiles.Ice;
using Terraria.DataStructures;

namespace NeoParacosm.Content.Projectiles.Hostile.Ice;

public class FallingSnowball : ModProjectile
{
    public override void SetStaticDefaults()
    {

    }

    public override void SetDefaults()
    {
        Projectile.width = 8;
        Projectile.height = 8;
        Projectile.friendly = true;
        Projectile.hostile = false;
    }

    public override bool? CanCutTiles()
    {
        return true;
    }

    ref float FallThrough => ref Projectile.ai[2];

    public override void CutTiles()
    {

    }

    public override void AI()
    {

        Projectile.velocity.Y += 0.1f;
    }

    public override void OnSpawn(IEntitySource source)
    {
        FallThrough = Main.rand.Next(0, 2);
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        Point tileCoords = Projectile.Center.ToTileCoordinates();
        Tile tile = Framing.GetTileSafely(tileCoords);

        if (tile.HasTile)
        {
            switch (tile.TileType)
            {
                case TileID.Trees:
                    Tile tileAbove = Framing.GetTileSafely(tileCoords.X, tileCoords.Y - 1);
                    if (!tileAbove.HasTile || tileAbove.TileType != TileID.Trees)
                    {
                        WorldGen.KillTile(tileCoords.X, tileCoords.Y, noItem: true);
                    }
                    break;
                case TileID.LargePiles or TileID.LargePiles2 or TileID.SmallPiles or TileID.JunglePlants or TileID.Plants:
                    WorldGen.KillTile(tileCoords.X, tileCoords.Y, noItem: true);
                    break;
            }
        }

        WorldGen.PlaceTile(tileCoords.X, tileCoords.Y, TileType<WinterSnowBlock>());

        bool prev = TileID.Sets.CanBeClearedDuringOreRunner[TileID.Grass];
        TileID.Sets.CanBeClearedDuringOreRunner[TileID.Grass] = true;

        WorldGen.OreRunner(tileCoords.X, tileCoords.Y, Main.rand.Next(4, 6), Main.rand.Next(2, 4), TileID.SnowBlock);
        TileID.Sets.CanBeClearedDuringOreRunner[TileID.Grass] = prev;

        return true;
    }

    public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
    {
        fallThrough = (FallThrough == 1);
        return true;
    }
}
