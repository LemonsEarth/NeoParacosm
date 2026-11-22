using NeoParacosm.Content.Items.Armor.Ranged.Martian;
using NeoParacosm.Content.Projectiles.EffectProjectiles;
using NeoParacosm.Core.Systems.Assets;
using NeoParacosm.Core.Systems.Particles;
using NeoParacosm.Core.Systems.Particles.Renderers;
using System.Collections.Generic;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;

namespace NeoParacosm.Content.Projectiles.Friendly.Special;

public class MartianPowerShield : ModProjectile
{
    int AITimer;

    public override string Texture => ParacosmTextures.Empty100TexPath;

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
        Projectile.timeLeft = 600;

        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.penetrate = 1;

        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 60;

        Projectile.ignoreWater = true;
        Projectile.tileCollide = false;

        Projectile.hide = true;
    }

    public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
    {
        overPlayers.Add(index);
    }

    public override bool? CanHitNPC(NPC target)
    {
        return false;
    }

    public override bool CanHitPlayer(Player target)
    {
        return false;
    }

    Player player;
    public override void AI()
    {
        Projectile.damage = 0;
        Projectile.timeLeft = 2;
        player = Projectile.GetOwner();

        if (!player.IsAlive() || !player.GetModPlayer<MartianPowerArmorPlayer>().Active)
        {
            Projectile.Kill();
            return;
        }
        if (AITimer == 0)
        {

        }

        Projectile.Center = player.Center;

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
        for (int i = 0; i < 100; i++)
        {
            ParticleSystem.SpawnParticle<AfterDustParticleRendererGlowy>(
                ParticleID.Glowy,
                player.Center,
                Vector2.UnitY.RotatedBy(Main.rand.NextRotation()) * Main.rand.NextFloat(2f, 6f),
                Main.rand.NextFromList(Color.SlateBlue, Color.LightBlue),
                1f,
                Main.rand.NextFloat(0.5f, 1f),
                data0: 30,
                data1: 5f,
                data2: 20f,
                data3: 0.95f
            );
        }
    }

    Color color;

    public override bool PreDraw(ref Color lightColor)
    {
        var mpaPlayer = player.GetModPlayer<MartianPowerArmorPlayer>();
        // shield
        Texture2D texture = TextureAssets.Projectile[ProjectileType<PulseEffect>()].Value;
        Vector2 drawPos = player.Center - Main.screenPosition;
        var shader = GameShaders.Misc["NeoParacosm:ShieldPulseShader"];
        Main.instance.GraphicsDevice.Textures[1] = ParacosmTextures.NoiseTexture.Value;
        shader.Shader.Parameters["time"].SetValue(0.99f);
        shader.Shader.Parameters["noiseTimeX"].SetValue(0);
        shader.Shader.Parameters["noiseTimeY"].SetValue(mpaPlayer.DRTimer * 2.5f + AITimer);
        shader.Shader.Parameters["alwaysVisible"].SetValue(true);
        shader.Shader.Parameters["speed"].SetValue(1f);
        shader.Shader.Parameters["colorMultiplier"].SetValue(1f);
        color = Color.Lerp(color, Color.DeepSkyBlue, 1 / 10f);
        shader.Shader.Parameters["color"].SetValue(color.ToVector4() * (mpaPlayer.DRTimer / mpaPlayer.maxDRTimer) * 2);
        Main.spriteBatch.End();
        Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, Main.DefaultSamplerState, default, Main.Rasterizer, shader.Shader, Main.GameViewMatrix.TransformationMatrix);
        shader.Apply();
        Main.EntitySpriteDraw(texture, drawPos, null, Color.White, 0f, texture.Size() * 0.5f, 1f, SpriteEffects.None, 0);
        Main.spriteBatch.End();
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, default, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
        return true;
    }

    public override void PostDraw(Color lightColor)
    {
        Main.spriteBatch.End();
        LemonUtils.BeginSpriteBatchProjectile();
    }
}
