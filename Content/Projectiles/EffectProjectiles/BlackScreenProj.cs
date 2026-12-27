using System.Collections.Generic;

namespace NeoParacosm.Content.Projectiles.EffectProjectiles;

public class BlackScreenProj : ModProjectile
{
    public override string Texture => ParacosmTextures.Empty100TexPath;

    int AITimer;
    ref float TimeLeft => ref Projectile.ai[0];
    ref float FadeInDuration => ref Projectile.ai[1];
    ref float FadeOutDuration => ref Projectile.ai[2];

    public override void SetStaticDefaults()
    {

    }

    public override void SetDefaults()
    {
        Projectile.width = 16;
        Projectile.height = 16;
        Projectile.timeLeft = 9999;

        Projectile.friendly = false;
        Projectile.hostile = false;
        Projectile.penetrate = -1;

        Projectile.ignoreWater = true;
        Projectile.tileCollide = false;
        Projectile.Opacity = 0;
        Projectile.hide = true;
    }

    public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
    {
        overWiresUI.Add(index);
    }

    public override void AI()
    {
        if (AITimer == 0)
        {

        }

        if (AITimer < FadeInDuration)
        {
            Projectile.Opacity = MathHelper.Lerp(0f, 1f, AITimer / FadeInDuration);
        }
        else if (AITimer > TimeLeft - FadeOutDuration)
        {
            float fadeOutStartTime = TimeLeft - FadeOutDuration;
            Projectile.Opacity = MathHelper.Lerp(1f, 0f, (AITimer - fadeOutStartTime) / FadeOutDuration);
        }
        else
        {
            Projectile.Opacity = 1f;
        }

        if (AITimer > TimeLeft)
        {
            Projectile.Kill();
        }
        AITimer++;
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Player player = Main.LocalPlayer;
        var sb = Main.spriteBatch;

        Rectangle topRect = new Rectangle(0, 0, Main.screenWidth, (int)(Main.screenHeight * Projectile.Opacity));
        sb.Draw(
            ParacosmTextures.TrueMagicPixel.Value,
            topRect,
            Color.Black * Projectile.Opacity
            );

        Rectangle bottomRect = new Rectangle(0, Main.screenHeight - (int)(Main.screenHeight * Projectile.Opacity), Main.screenWidth, (int)(Main.screenHeight * Projectile.Opacity));
        sb.Draw(
            ParacosmTextures.TrueMagicPixel.Value,
            bottomRect,
            Color.Black * Projectile.Opacity
            );
        return false;
    }

    public override void PostDraw(Color lightColor)
    {

    }
}
