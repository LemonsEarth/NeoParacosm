using NeoParacosm.Core.Systems.TerrorMode;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;

namespace NeoParacosm.Core.Players.EffectPlayers;

public class JunglePlayer : ModPlayer
{
    float effectOpacity = 0f;
    float effectOpacityTimer = 0f;
    float maxDesaturateValue = 0.6f;

    public override void PostUpdateMiscEffects()
    {
        if (TerrorSystem.TerrorModeActive)
        {
            JungleEffects();
        }
        else
        {
            Filters.Scene.Deactivate("NeoParacosm:JungleNoiseShader");
        }
    }

    void JungleEffects()
    {
        if (Player.ZoneJungle && Player.ZoneRockLayerHeight)
        {
            effectOpacity = MathHelper.Lerp(0, maxDesaturateValue, effectOpacityTimer / 120f);
            if (effectOpacityTimer < 60) effectOpacityTimer++;
            ScreenShaderData data = Filters.Scene.Activate("NeoParacosm:JungleNoiseShader").GetShader();
            data.UseImage(ParacosmTextures.NoiseTexture.Value);
            data.Shader.Parameters["worldSize"].SetValue(new Vector2(Main.maxTilesX * 16, Main.maxTilesY * 16));
            data.UseProgress(effectOpacity);
            data.Apply();
        }
        else
        {
            effectOpacity = MathHelper.Lerp(0, maxDesaturateValue, effectOpacityTimer / 120f);
            if (effectOpacityTimer > 0) effectOpacityTimer--;
            if (effectOpacityTimer <= 0)
            {
                Filters.Scene.Deactivate("NeoParacosm:JungleNoiseShader");
            }
            else
            {
                Filters.Scene["NeoParacosm:JungleNoiseShader"].GetShader().UseProgress(effectOpacity);
            }
        }
    }
}
