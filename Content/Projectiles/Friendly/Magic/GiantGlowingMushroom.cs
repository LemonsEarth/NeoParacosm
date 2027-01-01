using Mono.Cecil;
using NeoParacosm.Content.Buffs.Debuffs;
using NeoParacosm.Core.Systems.Particles;
using NeoParacosm.Core.Systems.Particles.Renderers;
using Terraria.Audio;
using static System.Net.Mime.MediaTypeNames;
using static Terraria.ModLoader.BackupIO;

namespace NeoParacosm.Content.Projectiles.Friendly.Magic;

public class GiantGlowingMushroom : ModProjectile
{
    ref float AITimer => ref Projectile.ai[0];

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.TrailCacheLength[Projectile.type] = 2;
        ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        Main.projFrames[Type] = 1;
    }

    public override void SetDefaults()
    {
        Projectile.width = 28;
        Projectile.height = 28;
        Projectile.hostile = false;
        Projectile.friendly = true;
        Projectile.ignoreWater = false;
        Projectile.tileCollide = true;
        Projectile.penetrate = 1;
        Projectile.timeLeft = 300;
        Projectile.scale = 3f;
    }

    public override void AI()
    {
        if (AITimer == 0)
        {

        }

        Lighting.AddLight(Projectile.Center, 0, 0, 1);


        var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom);
        dust.noGravity = true;
        Projectile.rotation = MathHelper.ToRadians(AITimer * 18);
        AITimer++;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        target.AddBuff(BuffType<ShroomedDebuff>(), 600);
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {

    }

    public override bool PreDraw(ref Color lightColor)
    {
        Projectile.DrawProjectile(Color.White);
        return false;
    }

    public override void OnKill(int timeLeft)
    {
        SoundEngine.PlaySound(SoundID.Item62 with { PitchRange = (-0.5f, -0.3f) }, Projectile.Center);
        SoundEngine.PlaySound(SoundID.Item62 with { PitchRange = (-0.5f, -0.3f) }, Projectile.Center);

        for (int i = 0; i < 30; i++)
        {
            ParticleSystem.SpawnParticle<AfterDustParticleRendererGlowy>(
                ParticleID.Glowy,
                Projectile.RandomPos(8, 8),
                Main.rand.NextVector2Circular(10, 10),
                Main.rand.NextFromList(Color.White, Color.Blue),
                scale: Main.rand.NextFloat(1, 4f),
                data0: 60,
                data1: 10,
                data2: 30,
                data3: 0.93f);
        }

        LemonUtils.DustCircle(Projectile.Center, 8, 2, DustID.GlowingMushroom);
        for (int i = 0; i < 6; i++)
        {
            if (Main.myPlayer == Projectile.owner)
            {
                LemonUtils.QuickProj(
                    Projectile,
                    Projectile.Center,
                    Vector2.UnitY.RotatedBy(Main.rand.NextRotation()) * Main.rand.NextFloat(3f, 10f),
                    ProjectileType<MushroomGas>(),
                    Projectile.damage / 2, 0, ai2: 120
                    );
            }
        }
    }
}
