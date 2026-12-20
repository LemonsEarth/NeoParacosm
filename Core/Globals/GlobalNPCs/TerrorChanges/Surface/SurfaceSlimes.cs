using Terraria.Audio;
using NeoParacosm.Core.Systems.Particles;
using NeoParacosm.Core.Systems.Particles.Renderers;
using NeoParacosm.Core.Systems.TerrorMode;

namespace NeoParacosm.Core.Globals.GlobalNPCs.TerrorChanges.Surface;

public class SurfaceSlimes : TerrorNPC
{
    public override bool InstancePerEntity => true;
    public float BonusScale { get; set; } = 1f;
    public int OriginalWidth { get; set; } = 0;
    public int OriginalHeight { get; set; } = 0;

    public override bool Applies(NPC NPC, bool lateInstantiation)
    {
        return NPC.type == NPCID.BlueSlime;
    }

    public override void SetDefaults(NPC entity)
    {

    }

    public override bool PreAI(NPC NPC)
    {
        if (OriginalWidth == 0) OriginalWidth = NPC.width;
        if (OriginalHeight == 0) OriginalHeight = NPC.height;

        return true;
    }

    public override void AI(NPC NPC)
    {

    }

    public override void PostAI(NPC NPC)
    {
        if (NPC.ai[0] % 1000 == -1 && NPC.velocity.Y < NPC.oldVelocity.Y)
        {
            NPC.velocity *= MathF.Max(1, (NPC.scale * 2));
        }
        foreach (var otherNPC in Main.ActiveNPCs)
        {
            if (otherNPC.type == NPCID.BlueSlime && otherNPC.whoAmI != NPC.whoAmI)
            {
                if (NPC.Center.DistanceSQ(otherNPC.Center) < 100 * 100)
                {
                    NPC.velocity += (otherNPC.Center - NPC.Center).SafeNormalize(Vector2.Zero) * 0.16f;
                }
                if (NPC.Hitbox.Intersects(otherNPC.Hitbox))
                {
                    if (NPC.life > otherNPC.life)
                    {
                        otherNPC.active = false;
                        NPC.life += otherNPC.life;
                        if (NPC.life > NPC.lifeMax)
                        {
                            NPC.lifeMax = NPC.life;
                        }
                        NPC.scale += otherNPC.scale;
                        NPC.Size *= NPC.scale;
                        NPC.width = (int)(OriginalWidth * NPC.scale);
                        NPC.height = (int)(OriginalHeight * NPC.scale);
                        NPC.position.Y -= 16 * NPC.scale;
                        if (NPC.target == -1) NPC.target = otherNPC.target;
                        for (int i = 0; i < 8 * NPC.scale; i++)
                        {
                            ParticleSystem.SpawnParticle<AfterDustParticleRendererGlowy>(
                                ParticleID.Glowy,
                                NPC.RandomPos(),
                                Main.rand.NextVector2Circular(8, 8) * NPC.scale,
                                NPC.color,
                                1f,
                                Main.rand.NextFloat(0.8f, 2f),
                                data0: 30,
                                data1: 5,
                                data2: 20,
                                data3: 0.8f
                                );
                        }
                    }
                    else if (otherNPC.GetGlobalNPC<SurfaceSlimes>().OriginalWidth != 0)
                    {
                        NPC.active = false;
                        otherNPC.life += NPC.life;
                        if (otherNPC.life > otherNPC.lifeMax)
                        {
                            otherNPC.lifeMax = otherNPC.life;
                        }
                        otherNPC.scale += NPC.scale;
                        otherNPC.width = (int)(otherNPC.GetGlobalNPC<SurfaceSlimes>().OriginalWidth * otherNPC.scale);
                        otherNPC.height = (int)(otherNPC.GetGlobalNPC<SurfaceSlimes>().OriginalHeight * otherNPC.scale);
                        otherNPC.position.Y -= 16 * otherNPC.scale;
                        if (otherNPC.target == -1) otherNPC.target = NPC.target;
                        for (int i = 0; i < 8 * otherNPC.scale; i++)
                        {
                            ParticleSystem.SpawnParticle<AfterDustParticleRendererGlowy>(
                                ParticleID.Glowy,
                                otherNPC.RandomPos(),
                                Main.rand.NextVector2Circular(8, 8) * otherNPC.scale,
                                otherNPC.color,
                                1f,
                                Main.rand.NextFloat(0.8f, 2f),
                                data0: 30,
                                data1: 5,
                                data2: 20,
                                data3: 0.8f
                                );
                        }
                    }

                    SoundEngine.PlaySound(SoundID.Item167 with { PitchRange = (-0.5f, 0.5f) }, NPC.Center);
                    SoundEngine.PlaySound(SoundID.Item167 with { PitchRange = (-0.5f, 0.5f) }, NPC.Center);
                    SoundEngine.PlaySound(SoundID.Item167 with { PitchRange = (-0.5f, 0.5f) }, NPC.Center);
                }
            }
        }
    }

    public override void OnHitPlayer(NPC NPC, Player target, Player.HurtInfo hurtInfo)
    {

    }
}
