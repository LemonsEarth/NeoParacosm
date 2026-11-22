using NeoParacosm.Core.Systems.Particles;
using NeoParacosm.Core.Systems.Particles.Renderers;

namespace NeoParacosm.Content.Projectiles.Friendly.Special
{
    public class MartianPowerDroneProjectile : ModProjectile
    {
        int AITimer;
        ref float TimeLeft => ref Projectile.ai[0];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 16;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.timeLeft = 300;

            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 5;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;

            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;

            Projectile.extraUpdates = 3;
            Projectile.Opacity = 0f;
        }

        public override void AI()
        {
            if (AITimer == 0)
            {

            }
            Projectile.rotation = Main.rand.NextRotation();

            ParticleSystem.SpawnParticle<AfterDustParticleRendererGlowy>(
                ParticleID.Glowy,
                Projectile.RandomPos(),
                Projectile.velocity,
                Main.rand.NextFromList(Color.Blue, Color.LightBlue),
                1f,
                Main.rand.NextFloat(0.65f, 0.1f),
                data0: 30,
                data1: 5f,
                data2: 20f,
                data3: 0.98f
                );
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
