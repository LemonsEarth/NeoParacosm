using NeoParacosm.Content.Items.Placeable.Tiles.Ice;
using NeoParacosm.Content.Items.Weapons.Magic;
using NeoParacosm.Content.NPCs.Hostile.Base;
using NeoParacosm.Content.Projectiles.Hostile.Ice;
using System.Collections.Generic;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;

namespace NeoParacosm.Content.NPCs.Hostile.Ice;

public class FrostGoblinStabby : BaseFighterNPC
{
    bool stabbing = false;
    int stabbingTimer = 0;

    public override bool SpriteFacesRight => false;

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[NPC.type] = 6;
    }

    public override void SetDefaults()
    {
        NPC.width = 28;
        NPC.height = 46;
        NPC.lifeMax = 150;
        NPC.defense = 4;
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
        if (stabbing)
        {
            if (stabbingTimer % 6 == 0)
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

    public float StabRange => 24 * 24;
    public override float AggroRange => 500;
    public override float ChaseSpeed => 3;

    public override void ChasingAction()
    {
        if (IsGrounded() && CanSeeTarget() && NPC.Center.DistanceSQ(NPC.GetTarget().Center) <= StabRange)
        {
            stabbing = true;
        }

        base.ChasingAction();
    }

    public override bool PreAI()
    {
        NPC.Opacity = MathHelper.Lerp(NPC.Opacity, 0.3f, 1 / 30f);
        if (NPC.HasValidTarget && stabbing)
        {
            if (NPC.GetTarget().immuneTime > 6) NPC.GetTarget().immuneTime = 6;
            NPC.Opacity = 1f;
            NPC.velocity.X *= 0.4f;
            FacePosition(NPC.GetTarget().Center);
            stabbingTimer++;
            if (NPC.Center.DistanceSQ(NPC.GetTarget().Center) > StabRange)
            {
                stabbing = false;
                stabbingTimer = 0;
            }
            return false;
        }
        return true;
    }

    public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
    {
        if (stabbing)
        {
            modifiers.FinalDamage *= 0.3f;
            modifiers.Knockback *= 0f;
        }
    }

    public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
    {

    }

    public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
    {
        NPC.Opacity = 1f;
    }

    public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
    {
        NPC.Opacity = 1f;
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
