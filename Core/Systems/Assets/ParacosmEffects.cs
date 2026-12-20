using NeoParacosm.Core.CustomSkies.Biome;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;

namespace NeoParacosm.Core.Systems.Assets;

public class ParacosmEffects : ModSystem
{
    public override void Load()
    {
        LoadFilterShader("ScreenTintShader", "Common/Assets/Shaders/ScreenTintShader", EffectPriority.Medium);
        LoadFilterShader("DesaturateShader", "Common/Assets/Shaders/DesaturateShader", EffectPriority.Medium);
        LoadFilterShader("DeathbirdArenaShader", "Common/Assets/Shaders/NPCs/DeathbirdArenaShader", EffectPriority.High);
        LoadFilterShader("NauseaShader", "Common/Assets/Shaders/NauseaShader", (EffectPriority)9999);
        LoadFilterShader("DCEffect", "Common/Assets/Shaders/Biome/DCEffect", (EffectPriority)9999);
        LoadFilterShader("DCDomainEffect", "Common/Assets/Shaders/Biome/DCDomainEffect", (EffectPriority)9999);
        LoadFilterShader("WavyShader", "Common/Assets/Shaders/WavyShader", EffectPriority.VeryHigh);
        LoadFilterShader("VignetteShader", "Common/Assets/Shaders/VignetteShader", EffectPriority.VeryHigh);
        LoadFilterShader("JungleNoiseShader", "Common/Assets/Shaders/Biome/JungleNoiseShader", EffectPriority.VeryHigh);
        SkyManager.Instance["NeoParacosm:DCSky"] = new DCSky();
        SkyManager.Instance["NeoParacosm:DCDomainSky"] = new DCDomainSky();
    }

    void LoadFilterShader(string name, string path, EffectPriority priority)
    {
        Asset<Effect> filter = Mod.Assets.Request<Effect>(path);
        Filters.Scene[$"NeoParacosm:{name}"] = new Filter(new ScreenShaderData(filter, name), priority);
    }

    void LoadMiscShader(string name, string path)
    {
        Asset<Effect> shader = Mod.Assets.Request<Effect>(path);
        GameShaders.Misc[$"NeoParacosm:{name}"] = new MiscShaderData(shader, name);
    }
}
