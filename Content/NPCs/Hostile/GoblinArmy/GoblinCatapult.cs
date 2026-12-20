using NeoParacosm.Content.Projectiles.Hostile.Misc;
using System.Collections.Generic;
using System.IO;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;

namespace NeoParacosm.Content.NPCs.Hostile.GoblinArmy;

public class GoblinCatapult : ModNPC
{
    float AITimer = 0;

    bool targetFound = false;
    int hasTargetTimer = 0;

    public override void SendExtraAI(BinaryWriter writer)
    {

    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {

    }

    static Asset<Texture2D> launcherTexture;
    static Asset<Texture2D> boulderTexture;

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[NPC.type] = 4;
        launcherTexture = Request<Texture2D>(Texture + "Launcher");
        boulderTexture = Request<Texture2D>(Texture + "Boulder");
    }

    public override void SetDefaults()
    {
        NPC.width = 100;
        NPC.height = 50;
        NPC.lifeMax = 120;
        NPC.defense = 15;
        NPC.damage = 80;
        NPC.HitSound = SoundID.NPCHit4;
        NPC.DeathSound = SoundID.Item14;
        NPC.value = 1000;
        NPC.knockBackResist = 0f;
    }

    public override bool CanHitPlayer(Player target, ref int cooldownSlot)
    {
        return false;
    }

    public override void FindFrame(int frameHeight)
    {
        if (NPC.velocity.X != 0)
        {
            NPC.StandardAnimation(6, frameHeight);
        }
    }

    public override float SpawnChance(NPCSpawnInfo spawnInfo)
    {
        return Main.invasionType == InvasionID.GoblinArmy ? 0.05f : 0f;
    }

    public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
    {

    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>()
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Invasions.Goblins,
            });
    }

    Player player => NPC.GetTarget();

    int launchTimer = 0;
    float catapultRot = 0;
    float catapultStartRot = MathHelper.Pi / 6;
    float catapultTargetRot = -MathHelper.PiOver2;
    bool doDrawBoulder = true;

    Vector2 BoulderPos;

    public void Launch()
    {
        if (NPC.spriteDirection == -1)
        {
            catapultStartRot = MathHelper.Pi / 6;
            catapultTargetRot = -MathHelper.PiOver2;
        }
        else
        {
            catapultStartRot = -MathHelper.Pi / 6;
            catapultTargetRot = MathHelper.PiOver2;
        }

        switch (launchTimer)
        {
            case 0:
                doDrawBoulder = true;
                SoundEngine.PlaySound(SoundID.Item69 with { PitchRange = (-0.2f, 0.2f) }, NPC.Center);
                LemonUtils.DustBurst(12, BoulderPos, DustID.Stone, 2, 4, 1.5f, 1.75f);
                break;
            case < 60:
                catapultRot = MathHelper.Lerp(catapultRot, catapultStartRot, 1 / 20f);
                break;
            case < 120:
                break;
            case 120:
                SoundEngine.PlaySound(SoundID.DD2_WyvernDiveDown with { PitchRange = (0.4f, 0.8f) }, NPC.Center);
                break;
            case < 125:
                catapultRot = MathHelper.Lerp(catapultRot, catapultTargetRot, 1 / 5f);
                break;
            case < 210:
                catapultRot = MathHelper.Lerp(catapultRot, catapultTargetRot, 1 / 5f);

                float maxAngle = MathHelper.Pi / 12f;

                Vector2 boulderDirection = NPC.spriteDirection == -1 ?
                    -Vector2.UnitX.RotatedBy(Main.rand.NextFloat(-maxAngle * 0.5f, maxAngle * 1.5f)) :
                    Vector2.UnitX.RotatedBy(Main.rand.NextFloat(-maxAngle * 1.5f, maxAngle * 0.5f));

                Vector2 boulderVelocity = boulderDirection * Main.rand.NextFloat(14, 19);

                if (doDrawBoulder)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        Dust.NewDustPerfect(
                            BoulderPos + Main.rand.NextVector2Circular(22, 22),
                            DustID.Stone,
                            boulderVelocity * Main.rand.NextFloat(0.8f, 1.5f),
                            Scale: Main.rand.NextFloat(1f, 1.5f));
                    }

                    if (LemonUtils.NotClient())
                    {
                        LemonUtils.QuickProj(
                            NPC,
                            BoulderPos,
                            boulderVelocity,
                            ProjectileType<GoblinCatapultBoulder>()
                            );
                    }
                }

                doDrawBoulder = false;
                break;
            case < 240:
                catapultRot = MathHelper.Lerp(catapultRot, catapultStartRot, 1 / 10f);
                break;
            case >= 240:
                targetFound = false;
                return;
        }
        launchTimer++;
    }

    public override bool PreAI()
    {
        NPC.TargetClosest(true);

        if (NPC.HasValidTarget && NPC.DistanceSQ(player.Center) < 500f * 500f)
        {
            targetFound = true;
        }

        if (targetFound)
        {
            NPC.velocity.X = 0;
            Launch();
            if (targetFound)
            {
                return false;
            }
            else
            {
                launchTimer = 0;
                return true;
            }
        }

        return true;
    }

    public override void AI()
    {
        if (AITimer == 0)
        {
            NPC.velocity.X = -3;
        }

        launchTimer = 0;
        NPC.spriteDirection = NPC.direction;
        NPC.velocity.Y += 0.1f;

        if (NPC.HasValidTarget)
        {
            float signToPlayer = LemonUtils.Sign(NPC.DirectionTo(player.Center).X, 1);
            if (MathF.Abs(NPC.velocity.X) < 3)
            {
                NPC.velocity.X += signToPlayer * 0.1f;
            }
        }

        Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);

        if (NPC.velocity.Y < 0f)
        {
            NPC.velocity.Y = 0f;
        }
        AITimer++;
    }

    public override void HitEffect(NPC.HitInfo hit)
    {
        if (Main.dedServ) return;
        Dust.NewDustDirect(NPC.RandomPos(), 2, 2, DustID.Iron, 2, 2).noGravity = true;
        if (NPC.life <= 0)
        {
            LemonUtils.SmokeGore(NPC.GetSource_FromAI(), NPC.RandomPos(), 2, 2);
            LemonUtils.SmokeGore(NPC.GetSource_FromAI(), NPC.RandomPos(), 2, 2);
            LemonUtils.SmokeGore(NPC.GetSource_FromAI(), NPC.RandomPos(), 2, 2);
        }
    }

    public override void OnKill()
    {

    }

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.Common(ItemID.Wood, minimumDropped: 20, maximumDropped: 40));
        npcLoot.Add(ItemDropRule.Common(ItemID.IronBar, 3, minimumDropped: 1, maximumDropped: 3));
    }

    public override bool? CanFallThroughPlatforms()
    {
        return false;
    }

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        Texture2D launcherTex = launcherTexture.Value;
        Vector2 launcherOrigin = NPC.spriteDirection == -1 ? new Vector2(4, 3) : new Vector2(launcherTex.Width - 4, 3);
        SpriteEffects spriteEffects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

        Vector2 launcherDrawPosition = NPC.spriteDirection == -1 ?
            NPC.position + new Vector2(44, 13) :
            NPC.TopRight + new Vector2(-44, 13);

        Texture2D boulderTex = boulderTexture.Value;
        Vector2 boulderOrigin = boulderTexture.Size() * 0.5f;
        Vector2 boulderDrawPosOffset = NPC.spriteDirection == -1 ? new Vector2(43, 0) : new Vector2(-43, 0);
        Vector2 boulderDrawPos = launcherDrawPosition + boulderDrawPosOffset.RotatedBy(catapultRot);
        BoulderPos = boulderDrawPos;

        if (doDrawBoulder)
        {
            Main.EntitySpriteDraw(
                boulderTex,
                boulderDrawPos - screenPos,
                null,
                drawColor,
                catapultRot,
                boulderOrigin,
                NPC.scale,
                SpriteEffects.None
                );
        }

        Main.EntitySpriteDraw(
            launcherTex,
            launcherDrawPosition - screenPos,
            null,
            drawColor,
            catapultRot,
            launcherOrigin,
            NPC.scale,
            spriteEffects
            );

        return true;
    }

    public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {

    }
}
