using NeoParacosm.Core.Systems.TerrorMode;
using Terraria.Audio;

namespace NeoParacosm.Content.Projectiles.Hostile.Misc;

public class GoblinCatapultBoulder : ModProjectile
{
    ref float AITimer => ref Projectile.ai[0];

    public override void SetDefaults()
    {
        Projectile.width = 22;
        Projectile.height = 22;
        Projectile.hostile = true;
        Projectile.friendly = false;
        Projectile.ignoreWater = true;
        Projectile.tileCollide = true;
        Projectile.timeLeft = 1600;
    }

    public override void AI()
    {
        if (AITimer == 0)
        {
            //SoundEngine.PlaySound(SoundID.Item1 with { MaxInstances = 2 }, Projectile.Center);
        }
        Projectile.velocity.Y += 0.1f;
        int dir = LemonUtils.Sign(Projectile.velocity.X, 1);
        Projectile.rotation = MathHelper.ToRadians(dir * AITimer * 6);

        AITimer++;
    }

    public override void OnKill(int timeLeft)
    {
        LemonUtils.DustBurst(12, Projectile.Center, DustID.Stone, 2, 4, 1.5f, 1.75f);

        SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact with { PitchRange = (-0.6f, -0.4f) }, Projectile.Center);
        SoundEngine.PlaySound(SoundID.Tink with { PitchRange = (-0.2f, 0.2f) }, Projectile.Center);
        SoundEngine.PlaySound(SoundID.Tink with { PitchRange = (-0.2f, 0.2f) }, Projectile.Center);

        if (LemonUtils.NotClient() && TerrorSystem.TerrorModeActive)
        {
            int explosionRadius = 2;
            int minTileX = (int)(Projectile.Center.X / 16f) - explosionRadius;
            int maxTileX = (int)(Projectile.Center.X / 16f) + explosionRadius;
            int minTileY = (int)(Projectile.Center.Y / 16f) - explosionRadius;
            int maxTileY = (int)(Projectile.Center.Y / 16f) + explosionRadius;
            bool explodeWalls = false;
            Projectile.ExplodeTiles(Projectile.Center, explosionRadius, minTileX, maxTileX, minTileY, maxTileY, explodeWalls);

            int count = Main.rand.Next(0, 4);
            for (int i = 0; i < count; i++)
            {
                LemonUtils.QuickProj(
                    Projectile,
                    Projectile.RandomPos(),
                    Projectile.velocity.RotatedBy(Main.rand.NextFloat(-MathHelper.Pi / 8f, MathHelper.Pi / 8f)),
                    ProjectileType<StoneProjectile>()
                    );
            }
        }

    }
}
