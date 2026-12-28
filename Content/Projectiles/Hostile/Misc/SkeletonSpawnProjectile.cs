using NeoParacosm.Core.Systems.Particles;
using NeoParacosm.Core.Systems.Particles.Renderers;
using Terraria.Audio;

namespace NeoParacosm.Content.Projectiles.Hostile.Misc
{
    public class SkeletonSpawnProjectile : ModProjectile
    {
        public override string Texture => ParacosmTextures.Empty100TexPath;

        int AITimer;
        ref float TimeLeft => ref Projectile.ai[0];
        ref float NPCType => ref Projectile.ai[1];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 2;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.timeLeft = 1200;

            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = 1;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;

            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (AITimer == 0)
            {

            }
            Projectile.velocity = Vector2.Zero;

            Vector2 bonePos = Projectile.Center + Main.rand.NextVector2Circular(200, 200);
            float timeToTravel = Main.rand.Next(10, 40);
            float distanceToTravel = bonePos.Distance(Projectile.Center);
            float speed = distanceToTravel / timeToTravel;
            Vector2 boneVelocity = bonePos.DirectionTo(Projectile.Center) * speed;

            ParticleSystem.SpawnParticle(
                ParticleID.Bone,
                bonePos,
                boneVelocity,
                Color.White,
                0f,
                Main.rand.NextFloat(0.6f, 1.2f),
                data0: timeToTravel,
                data1: Main.rand.NextFloat(-0.2f, 0.2f)
                );

            ParticleSystem.SpawnParticle<AfterDustParticleRendererGlowy>(
                ParticleID.Glowy,
                Projectile.Center,
                new Vector2(0, Main.rand.NextFloat(-2f, 0f)),
                Color.Gray,
                1f,
                Main.rand.NextFloat(0.5f, 1f),
                data0: 30,
                data1: 10,
                data2: 10,
                data3: 1f
                );

            if (AITimer > TimeLeft)
            {
                Projectile.Kill();
            }
            AITimer++;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {

        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {

        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 20; i++)
            {
                ParticleSystem.SpawnParticle<AfterDustParticleRendererGlowy>(
                    ParticleID.Glowy,
                    Projectile.Center,
                    Main.rand.NextVector2Circular(10f, 10f),
                    Color.Gray,
                    1f,
                    Main.rand.NextFloat(0.75f, 1.5f),
                    data0: 30,
                    data1: 5,
                    data2: 15,
                    data3: 0.96f
                );
            }
            SoundEngine.PlaySound(SoundID.ZombieMoan with { PitchRange = (0f, 0.2f)}, Projectile.Center);
            SoundEngine.PlaySound(SoundID.ZombieMoan with { PitchRange = (-0.5f, -0.3f) }, Projectile.Center);
            if (Projectile.owner == Main.myPlayer)
            {
                NPC.NewNPCDirect(
                    Projectile.GetSource_FromThis(),
                    Projectile.Center,
                    (int)NPCType
                    );
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            return true;
        }

        public override void PostDraw(Color lightColor)
        {

        }
    }
}
