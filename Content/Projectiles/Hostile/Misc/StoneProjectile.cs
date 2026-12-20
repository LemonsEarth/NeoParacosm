using Terraria.Audio;

namespace NeoParacosm.Content.Projectiles.Hostile.Misc;

public class StoneProjectile : ModProjectile
{
    int AITimer = 0;
    ref float TimeLeft => ref Projectile.ai[0];

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.TrailCacheLength[Projectile.type] = 2;
        ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        Main.projFrames[Type] = 1;
    }

    public override void SetDefaults()
    {
        Projectile.width = 10;
        Projectile.height = 10;
        Projectile.hostile = true;
        Projectile.friendly = false;
        Projectile.ignoreWater = false;
        Projectile.tileCollide = true;
        Projectile.penetrate = 1;
        Projectile.timeLeft = 1600;
        Projectile.scale = 1f;
        Projectile.Opacity = 0f;
        Projectile.extraUpdates = 2;
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        return true;
    }

    public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
    {
        fallThrough = true;
        return true;
    }

    public override void AI()
    {
        Projectile.tileCollide = AITimer > 5;
        if (AITimer == 0)
        {

        }

        int dir = LemonUtils.Sign(Projectile.velocity.X, 1);
        Projectile.rotation = MathHelper.ToRadians(dir * AITimer * 6);

        Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 1);
        Projectile.velocity.Y += 0.1f;
        var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Stone, Scale: Main.rand.NextFloat(1.5f, 2.5f));
        dust.noGravity = true;
        AITimer++;
    }

    public override void OnKill(int timeLeft)
    {
        SoundEngine.PlaySound(SoundID.Tink with { PitchRange = (-0.2f, 0.2f) }, Projectile.Center);
        if (LemonUtils.NotClient())
        {
            WorldGen.PlaceTile((int)(Projectile.Center.X / 16), (int)(Projectile.Center.Y / 16), TileID.Stone);
            NetMessage.SendTileSquare(-1, (int)(Projectile.Center.X / 16), (int)(Projectile.Center.Y / 16));
        }
    }

    public override void OnHitPlayer(Player target, Player.HurtInfo info)
    {
        target.AddBuff(BuffID.Slow, 240);
    }
}
