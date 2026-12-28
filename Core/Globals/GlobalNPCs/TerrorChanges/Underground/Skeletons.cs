using NeoParacosm.Content.Projectiles.Hostile.Misc;
using NeoParacosm.Core.Systems.TerrorMode;
using System.Collections.Generic;
using Terraria.Audio;
using Terraria.DataStructures;
using static Terraria.ID.NPCID;

namespace NeoParacosm.Core.Globals.GlobalNPCs.TerrorChanges.Underground;

public class Skeletons : TerrorNPC
{
    HashSet<int> ValidNPCs = new HashSet<int>()
    {
        Skeleton,
        SporeSkeleton,
        SkeletonArcher,
        ArmoredSkeleton,
        ArmoredViking,
        UndeadViking,
        UndeadMiner,
        AngryBones,
        HellArmoredBones,
        HellArmoredBonesMace,
        HellArmoredBonesSpikeShield,
        HellArmoredBonesSword,
        BlueArmoredBones,
        BlueArmoredBonesMace,
        BlueArmoredBonesNoPants,
        BlueArmoredBonesSword,
        RustyArmoredBonesAxe,
        RustyArmoredBonesFlail,
        RustyArmoredBonesSword,
        RustyArmoredBonesSwordNoArmor,
        DarkCaster,
        BoneLee,
        SkeletonAlien,
        SkeletonCommando,
        TacticalSkeleton,
        SkeletonSniper,
        DiabolistRed,
        DiabolistWhite,
        Necromancer,
        NecromancerArmored,
        RaggedCaster,
        RaggedCasterOpenCoat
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

    }

    public override bool PreAI(NPC NPC)
    {
        return true;
    }

    public override void OnKill(NPC npc)
    {
        if (Main.rand.NextBool(4))
        {
            Projectile.NewProjectileDirect(
                npc.GetSource_Death(),
                npc.Center,
                Vector2.Zero,
                ProjectileType<SkeletonSpawnProjectile>(),
                0, 0, Main.myPlayer,
                ai0: Main.rand.Next(240, 420),
                ai1: npc.type
                );
        }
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
