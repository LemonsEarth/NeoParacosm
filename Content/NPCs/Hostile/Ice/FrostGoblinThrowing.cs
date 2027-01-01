using NeoParacosm.Content.Items.Placeable.Tiles.Ice;
using NeoParacosm.Content.Items.Weapons.Magic;
using NeoParacosm.Content.NPCs.Hostile.Base;
using NeoParacosm.Content.Projectiles.Hostile.Ice;
using System.Collections.Generic;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;

namespace NeoParacosm.Content.NPCs.Hostile.Ice;

public class FrostGoblinThrowing : BaseFighterNPC
{
    bool throwing = false;
    int throwingTimer = 0;
    int throwCount = 0;

    public override bool SpriteFacesRight => false;

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[NPC.type] = 6;
    }

    public override void SetDefaults()
    {
        NPC.width = 28;
        NPC.height = 46;
        NPC.lifeMax = 170;
        NPC.defense = 3;
        NPC.damage = 40;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        NPC.value = 250;
        NPC.knockBackResist = 0.6f;
    }

    public override int IdleFrame => 1;
    public override int WalkingStartFrame => 0;
    public override int WalkingEndFrame => 3;
    public override int WalkingFrameDuration => 12;
    public override int JumpingFrame => 0;

    public override void FindFrame(int frameHeight)
    {
        if (throwing)
        {
            if (throwingTimer < 25)
            {
                NPC.frame.Y = 4 * frameHeight;
            }
            else if (throwingTimer < 30)
            {
                NPC.frame.Y = 5 * frameHeight;
            }
        }
        else
        {
            base.FindFrame(frameHeight);
        }
    }

    public override float SpawnChance(NPCSpawnInfo spawnInfo)
    {
        return spawnInfo.Player.ZoneSnow ? 0.05f : 0f;
    }

    public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
    {

    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>()
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,
            });
    }

    public override float AggroRange => 500;
    public override float ChaseSpeed => 3;

    public override void ChasingAction()
    {
        if (IsGrounded() && CanSeeTarget() && NPC.Center.DistanceSQ(NPC.GetTarget().Center) < 300 * 300)
        {
            throwing = true;
        }

        base.ChasingAction();
    }

    public override bool PreAI()
    {
        if (throwing)
        {
            NPC.velocity.X *= 0.9f;
            FacePosition(NPC.GetTarget().Center);
            if (throwingTimer >= 30 && throwCount < 3)
            {
                SoundEngine.PlaySound(SoundID.Item1 with { PitchRange = (-0.2f, 0.2f)}, NPC.Center);
                if (LemonUtils.NotClient())
                {
                    LemonUtils.QuickProj(
                        NPC,
                        NPC.Center,
                        NPC.Center.DirectionTo(NPC.GetTarget().Center) * 10 - Vector2.UnitY * 2,
                        ProjectileType<SpikySnowballHostile>()
                        );
                }
                throwingTimer = 0;
                throwCount++;
            }

            if (throwCount >= 3)
            {
                throwing = false;
                throwCount = 0;
                throwingTimer = 0;
            }

            throwingTimer++;
            return false;
        }
        return true;
    }

    public override void AI()
    {
        base.AI();
    }

    public override void OnKill()
    {

    }

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.Common(ItemType<FrozenFossilItem>(), 3, 2, 4));
        /*npcLoot.Add(ItemDropRule.NormalvsExpert(ItemType<IceCometStaff>(), 2, 1));
        npcLoot.Add(ItemDropRule.Common(ItemID.IceBlock, minimumDropped: 20, maximumDropped: 50));
        npcLoot.Add(ItemDropRule.Common(ItemID.FlinxFur, 4, minimumDropped: 4, maximumDropped: 8));
        npcLoot.Add(ItemDropRule.Common(ItemID.IceSkates, 5, minimumDropped: 1, maximumDropped: 1));*/
    }
}
