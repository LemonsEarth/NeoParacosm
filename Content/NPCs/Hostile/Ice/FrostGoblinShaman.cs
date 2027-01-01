using NeoParacosm.Content.Items.Placeable.Tiles.Ice;
using NeoParacosm.Content.Items.Weapons.Magic;
using NeoParacosm.Content.NPCs.Hostile.Base;
using NeoParacosm.Content.Projectiles.Hostile.Ice;
using System.Collections.Generic;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;

namespace NeoParacosm.Content.NPCs.Hostile.Ice;

public class FrostGoblinShaman : BaseFighterNPC
{
    bool conjuring = false;
    int conjuringTimer = 0;
    int conjuringCooldown = 0;

    public override bool SpriteFacesRight => false;

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[NPC.type] = 6;
    }

    public override void SetDefaults()
    {
        NPC.width = 28;
        NPC.height = 46;
        NPC.lifeMax = 140;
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
        if (conjuring)
        {
            if (conjuringTimer % 24 == 0)
            {
                if (NPC.frame.Y == 4 * frameHeight)
                {
                    NPC.frame.Y = 5 * frameHeight;
                }
                else
                {
                    NPC.frame.Y = 4 * frameHeight;
                }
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
    public override float MovementSpeed => 0.5f;
    public override float ChaseSpeed => 1;
    public override int InvestigatingDuration => 600;

    public override void ChasingAction()
    {
        if (IsGrounded() && NPC.Center.DistanceSQ(NPC.GetTarget().Center) < 400 * 400 && conjuringCooldown <= 0)
        {

            conjuring = true;
        }

        base.ChasingAction();
    }

    public override void InvestigatingAction()
    {
        if (IsGrounded() && NPC.Center.DistanceSQ(NPC.GetTarget().Center) < 400 * 400 && conjuringCooldown <= 0)
        {
            conjuring = true;
        }

        FacePosition(LastSeenTargetPos);
        MoveToPos(LastSeenTargetPos, ChaseSpeed);
    }

    public override bool PreAI()
    {
        if (conjuringCooldown > 0)
        {
            conjuringCooldown--;
        }
        if (conjuring && NPC.HasValidTarget)
        {
            NPC.velocity.X *= 0.9f;
            FacePosition(NPC.GetTarget().Center);
            if (conjuringTimer >= 180)
            {
                if (CanSeeTarget())
                {
                    if (LemonUtils.NotClient())
                    {
                        for (int i = -3; i <= 3; i++)
                        {
                            for (int j = -3; j <= 3; j++)
                            {
                                if (i > -3 && i < 3 && j > -3 && j < 3) continue;
                                var playerTile = NPC.GetTarget().Center.ToTileCoordinates();
                                var targetTile = playerTile + new Point(i, j);
                                var targetTileWorld = targetTile.ToWorldCoordinates();
                                LemonUtils.QuickProj(
                                    NPC,
                                    targetTileWorld,
                                    Vector2.Zero,
                                    ProjectileType<IceBlockProjHostile>(),
                                    0,
                                    ai0: Main.rand.Next(600, 900),
                                    ai1: targetTileWorld.X,
                                    ai2: targetTileWorld.Y
                                    );
                            }
                        }
                    }
                }
                else
                {
                    if (LemonUtils.NotClient())
                    {
                        for (int i = 0; i < 3 * LemonUtils.GetDifficulty(); i++)
                        {
                            LemonUtils.QuickProj(
                                NPC,
                                NPC.Center,
                                NPC.DirectionTo(NPC.GetTarget().Center)
                                .RotatedBy(Main.rand.NextFloat(-MathHelper.Pi / 8f, MathHelper.Pi / 8f)) * Main.rand.NextFloat(8f, 12f),
                                ProjectileType<IceSpike>(),
                                ai0: 600
                                );
                        }
                    }
                }
                conjuringTimer = 0;
                conjuring = false;
                conjuringCooldown = 180;
            }

            conjuringTimer++;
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
