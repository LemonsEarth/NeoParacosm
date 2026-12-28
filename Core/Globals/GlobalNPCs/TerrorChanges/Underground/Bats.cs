using NeoParacosm.Content.Projectiles.Hostile.Misc;
using NeoParacosm.Core.Systems.TerrorMode;
using System.Collections.Generic;
using Terraria.Audio;
using Terraria.DataStructures;
using static Terraria.ID.NPCID;

namespace NeoParacosm.Core.Globals.GlobalNPCs.TerrorChanges.Underground;

public class Bats : TerrorNPC
{
    HashSet<int> ValidNPCs = new HashSet<int>()
    {
        CaveBat,
        GiantBat,
        SporeBat,
        JungleBat,
        IceBat,
        IlluminantBat,
    };

    public override bool Applies(NPC NPC)
    {
        return ValidNPCs.Contains(NPC.type);
    }

    public override void SetDefaults(NPC NPC)
    {

    }

    public override void OnSpawn(NPC npc, IEntitySource source)
    {
        npc.scale = Main.rand.NextFloat(0.2f, 2f);
        npc.width = (int)(npc.width * npc.scale);
        npc.height = (int)(npc.height * npc.scale);
        npc.defense = (int)(npc.defense * npc.scale);
        npc.damage = (int)(npc.damage * npc.scale);
    }

    public override bool PreAI(NPC NPC)
    {
        return true;
    }

    public override void OnKill(NPC npc)
    {

    }

    public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
    {

    }

    public override void AI(NPC NPC)
    {

    }

    public override void PostAI(NPC NPC)
    {

    }

    public override void OnHitPlayer(NPC NPC, Player target, Player.HurtInfo hurtInfo)
    {

    }
}
