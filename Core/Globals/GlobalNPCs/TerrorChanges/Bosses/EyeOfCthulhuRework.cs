using NeoParacosm.Content.Projectiles.EffectProjectiles;
using NeoParacosm.Core.Systems.TerrorMode;
using Terraria.Audio;
using Terraria.DataStructures;

namespace NeoParacosm.Core.Globals.GlobalNPCs.TerrorChanges.Bosses;

public class EyeOfCthulhuRework : TerrorNPC
{
    int AITimer = 0;

    //Set to 0 each blink teleport
    int BlinkTimer = 0;

    public override bool Applies(NPC NPC)
    {
        return NPC.type == NPCID.EyeofCthulhu;
    }

    public override void SetDefaults(NPC NPC)
    {
        BlinkTimer = 31;
    }

    public override bool PreAI(NPC NPC)
    {
        return true;
    }

    public override void AI(NPC NPC)
    {
        if (AITimer == 0)
        {
            
        }
        //NPC.PrintAI();
        if (NPC.ai[1] == 0) // spawning servants
        {
            if (NPC.ai[3] < 30) NPC.ai[3] = 30;
        }
        if (AITimer % 300 == 0 && AITimer > 0)
        {
            BlinkTeleport(NPC);
        }

        if (BlinkTimer < 30)
        {
            NPC.velocity = Vector2.Zero;
        }
        else if (BlinkTimer == 30 && NPC.GetTarget() != null)
        {
            NPC.velocity = NPC.DirectionTo(NPC.GetTarget().Center) * 20;
        }
        BlinkTimer++;
    }

    void BlinkTeleport(NPC NPC)
    {
        Blink(NPC, 45, 0, 10);
        Player player = NPC.GetTarget();
        if (LemonUtils.NotClient() && player != null)
        {
            foreach (var npc in Main.ActiveNPCs)
            {
                if (npc.type == NPCID.ServantofCthulhu)
                {
                    npc.Center = player.Center + Main.rand.NextVector2CircularEdge(500, 500);
                    npc.velocity = Vector2.Zero;
                    NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
                }
            }
            NPC.Center = player.Center + Main.rand.NextVector2CircularEdge(500, 500);
            NPC.netUpdate = true;
        }
        NPC.velocity = Vector2.Zero;
        BlinkTimer = 0;
    }

    void Blink(NPC NPC, int duration = 30, int fadeIn = 1, int fadeOut = 10)
    {
        SoundEngine.PlaySound(SoundID.Item78 with { PitchRange = (-1f, -0.8f)}, null);
        if (LemonUtils.NotClient())
        {
            LemonUtils.QuickProj(
                    NPC,
                    NPC.Center,
                    Vector2.Zero,
                    ProjectileType<BlackScreenProj>(),
                    ai0: duration,
                    ai1: fadeIn,
                    ai2: fadeOut
                );
        }
    }

    public override void PostAI(NPC NPC)
    {
        AITimer++;
    }

    public override void OnHitPlayer(NPC NPC, Player target, Player.HurtInfo hurtInfo)
    {

    }
}

public class ServantOfCthulhuRework : TerrorNPC
{
    int AITimer = 0;
    public override bool Applies(NPC NPC)
    {
        return NPC.type == NPCID.ServantofCthulhu;
    }

    public override void SetDefaults(NPC entity)
    {
        entity.lifeMax *= 2;
    }

    public override void OnSpawn(NPC npc, IEntitySource source)
    {
        
    }

    public override bool PreAI(NPC npc)
    {
        if (AITimer == 0)
        {
            npc.velocity = Main.rand.NextVector2CircularEdge(5, 5);
        }
        return true;
    }

    public override void AI(NPC npc)
    {
        AITimer++;
    }
}
