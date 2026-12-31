using NeoParacosm.Content.Items.Armor.Generic;
using NeoParacosm.Content.Items.Placeable.Tiles.Ice;
using NeoParacosm.Content.Items.Weapons.Magic;
using NeoParacosm.Content.NPCs.Hostile.Base;
using NeoParacosm.Content.Projectiles.Hostile.Ice;
using System.Collections.Generic;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;

namespace NeoParacosm.Content.NPCs.Hostile.Ice;

public class FrostGoblinIceBlock : BaseFighterNPC
{
    int retaliateCooldown = 0;

    public override bool SpriteFacesRight => false;

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[NPC.type] = 4;
    }

    public override void SetDefaults()
    {
        NPC.width = 28;
        NPC.height = 46;
        NPC.lifeMax = 200;
        NPC.defense = 8;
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

    public override float MovementSpeed => 1;
    public override float AggroRange => 500;
    public override float ChaseSpeed => 2;


    public override void AI()
    {
        if (retaliateCooldown > 0)
        {
            retaliateCooldown--;
        }
        base.AI();
    }

    public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
    {
        if (retaliateCooldown <= 0 && NPC.HasValidTarget)
        {
            retaliateCooldown = 180;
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

    public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
    {
        player.AddBuff(BuffID.Chilled, 600);
        player.AddBuff(BuffID.Weak, 600);
    }

    public override void OnKill()
    {

    }

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.NormalvsExpert(ItemType<IceBlockHead>(), 50, 20));
        npcLoot.Add(ItemDropRule.Common(ItemType<FrozenFossilItem>(), 3, 2, 4));
    }
}
