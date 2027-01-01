using NeoParacosm.Content.Buffs.Debuffs;
using Terraria.DataStructures;

namespace NeoParacosm.Content.Projectiles.Hostile.Ice;

public class SpikySnowballHostile : ModProjectile
{
    int AITimer = 0;
    ref float FallThrough => ref Projectile.ai[2];

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.TrailCacheLength[Type] = 20;
        ProjectileID.Sets.TrailingMode[Type] = 2;
        Main.projFrames[Type] = 1;
    }

    public override void SetDefaults()
    {
        Projectile.CloneDefaults(ProjectileID.SpikyBall);
        Projectile.hostile = true;
        Projectile.friendly = false;
        Projectile.aiStyle = ProjAIStyleID.GroundProjectile;
        AIType = ProjectileID.SpikyBall;
        Projectile.timeLeft = 300;
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {

        return true;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {

    }

    public override void OnSpawn(IEntitySource source)
    {
        if (Main.rand.NextBool())
        {
            FallThrough = 1;
        }
        else
        {
            FallThrough = 0;
        }
    }

    public override void AI()
    {

        AITimer++;
    }

    public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
    {
        fallThrough = FallThrough == 1;
        return true;
    }

    public override void OnKill(int timeLeft)
    {

    }

    public override bool PreDraw(ref Color lightColor)
    {

        return true;
    }
}
