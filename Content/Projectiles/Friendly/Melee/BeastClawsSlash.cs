namespace NeoParacosm.Content.Projectiles.Friendly.Melee;

public class BeastClawsSlash : ModProjectile
{
    int AITimer;

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.TrailCacheLength[Projectile.type] = 2;
        ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        Main.projFrames[Type] = 3;
    }

    public override void SetDefaults()
    {
        Projectile.width = 40;
        Projectile.height = 40;
        Projectile.timeLeft = 10;

        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.penetrate = 3;
        Projectile.stopsDealingDamageAfterPenetrateHits = true;

        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 60;

        Projectile.ignoreWater = true;
        Projectile.tileCollide = false;
    }

    Vector2 spawnOffset;
    public override void AI()
    {
        Player player = Projectile.GetOwner();
        if (AITimer == 0)
        {
            Projectile.rotation = Main.rand.NextRotation();
            spawnOffset = Projectile.Center - player.Center;
        }

        Projectile.velocity = Vector2.Zero;
        Projectile.Center = player.Center + spawnOffset;
        Projectile.StandardAnimation(3, 3, false);

        /*if (AITimer > TimeLeft)
        {
            Projectile.Kill();
        }*/
        AITimer++;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (Main.rand.NextBool(5))
        {
            target.AddBuff(BuffID.Bleeding, 240);
        }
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
