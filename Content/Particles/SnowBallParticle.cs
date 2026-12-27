using Microsoft.Xna.Framework.Design;
using NeoParacosm.Content.Items.Placeable.Tiles.Ice;
using NeoParacosm.Core.Systems.Particles;

namespace NeoParacosm.Content.Particles;

public class SnowBallParticle : ParticleType
{
    public override string TexturePath => ParacosmTextures.GlowBallTexturePath;

    public override void OnSpawn(ref Particle particle)
    {
        particle.opacity = 0f;
        particle.scale *= 2;
    }

    public override void Update(ref Particle particle)
    {
        float duration = particle.data[0];
        if (duration == 0) duration = 1800;
        if (particle.timer < 30)
        {
            particle.opacity += 1f / 30f;
        }
        particle.rotation = MathHelper.ToRadians(particle.timer) * 10;
        Collision(ref particle);

        if (particle.timer > duration)
        {
            Kill(ref particle);
        }
    }

    void Collision(ref Particle particle)
    {
        Point tileCoords = particle.position.ToTileCoordinates();
        Tile tile = Framing.GetTileSafely(tileCoords);
        if (WorldGen.SolidTile(tileCoords.X, tileCoords.Y))
        {
            /*ParticleSystem.SpawnParticle(
                ParticleID.Glowy,
                tileCoords.ToWorldCoordinates(),
                Vector2.Zero,
                Color.Red,
                2f,
                1f,
                120, 15, 15, 1
                );*/

            if (tile.HasTile)
            {
                Tile tileAbove = Framing.GetTileSafely(tileCoords.X, tileCoords.Y - 1);
                switch (tileAbove.TileType)
                {
                    case TileID.Trees:
                        Tile tileAboveMaybeTreeBase = Framing.GetTileSafely(tileCoords.X, tileCoords.Y - 2);
                        if (!tileAboveMaybeTreeBase.HasTile || tileAboveMaybeTreeBase.TileType != TileID.Trees)
                        {
                            WorldGen.KillTile(tileCoords.X, tileCoords.Y - 1, noItem: true);
                        }
                        break;
                    case TileID.LargePiles or TileID.LargePiles2 or TileID.SmallPiles or TileID.JunglePlants or TileID.Plants:
                        WorldGen.KillTile(tileCoords.X, tileCoords.Y - 1, noItem: true);
                        break;
                }
            }

            WorldGen.PlaceTile(tileCoords.X, tileCoords.Y - 1, TileType<WinterSnowBlock>(), true);

            bool prev = TileID.Sets.CanBeClearedDuringOreRunner[TileID.Grass];
            TileID.Sets.CanBeClearedDuringOreRunner[TileID.Grass] = true;

            WorldGen.OreRunner(tileCoords.X, tileCoords.Y, Main.rand.Next(4, 6), Main.rand.Next(2, 4), TileID.SnowBlock);
            TileID.Sets.CanBeClearedDuringOreRunner[TileID.Grass] = prev;

            Kill(ref particle);
        }
        else
        {
            if (tile.LiquidAmount > 0)
            {
                switch (tile.LiquidType)
                {
                    case LiquidID.Water:
                        WorldGen.PlaceTile(tileCoords.X, tileCoords.Y, TileID.BreakableIce, true);

                        break;
                }
                Kill(ref particle);
            }
        }
    }

    public override void Draw(Particle particle)
    {
        /*var shader = GameShaders.Misc["NeoParacosm:FireballShader"];
        shader.Shader.Parameters["noiseStepThreshold"].SetValue(0.3f);
        shader.UseColor(particle.color);
        shader.UseImage1(ParacosmTextures.NoiseTexture);
        shader.UseOpacity(particle.opacity);
        shader.Apply();*/
        Main.spriteBatch.Draw(
            Texture.Value,
            particle.position - Main.screenPosition,
            null,
            particle.color * particle.opacity,
            0f,
            Texture.Size() * 0.5f,
            particle.scale * 0.2f,
            SpriteEffects.None,
            0
            );

        Texture2D snowballTexture = TextureAssets.Item[ItemID.Snowball].Value;
        Main.spriteBatch.Draw(
            snowballTexture,
            particle.position - Main.screenPosition,
            null,
            particle.color * particle.opacity,
            particle.rotation,
            snowballTexture.Size() * 0.5f,
            particle.scale * 0.5f,
            SpriteEffects.None,
            0
            );
    }
}
