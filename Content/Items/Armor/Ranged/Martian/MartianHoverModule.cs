using NeoParacosm.Core.Systems.Particles;
using NeoParacosm.Core.Systems.Particles.Renderers;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace NeoParacosm.Content.Items.Armor.Ranged.Martian;

[AutoloadEquip(EquipType.Legs)]
public class MartianHoverModule : ModItem
{
    static readonly float moveSpeedBoost = 20;
    static readonly float critChanceBoost = 6;
    static readonly int sentryBoost = 1;
    static readonly float flightTimeBoost = 50;
    public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(moveSpeedBoost, critChanceBoost, sentryBoost, flightTimeBoost);

    public override void SetStaticDefaults()
    {
        ArmorIDs.Legs.Sets.HidesBottomSkin[Item.legSlot] = true;
        ArmorIDs.Legs.Sets.OverridesLegs[Item.legSlot] = true;
        ArmorIDs.Legs.Sets.IncompatibleWithFrogLeg[Item.legSlot] = true;
    }

    public override void SetDefaults()
    {
        Item.width = 38;
        Item.height = 28;
        Item.defense = 2;
        Item.rare = ItemRarityID.Yellow;
        Item.value = Item.sellPrice(0, 2, 0, 0);
    }

    public override void UpdateEquip(Player player)
    {
        player.moveSpeed += moveSpeedBoost / 100f;
        player.GetCritChance(DamageClass.Ranged) += critChanceBoost;
        player.maxTurrets += sentryBoost;
        player.wingTimeMax = (int)(player.wingTimeMax * (1 + flightTimeBoost / 100f));
    }

    public override void EquipFrameEffects(Player player, EquipType type)
    {
        if (player.mount.Active)
        {
            return;
        }
        ParticleSystem.SpawnParticle<AfterDustParticleRendererGlowy>(
            ParticleID.Glowy,
            player.Center + new Vector2(Main.rand.NextFloat(-player.width / 2f, player.width / 2f), 0),
            Vector2.UnitY * 5,
            Main.rand.NextFromList(Color.SlateBlue, Color.DarkSlateBlue),
            1f,
            scale: Main.rand.NextFloat(0.5f, 1f),
            data0: 30,
            data1: 10f,
            data2: 15f,
            data3: 0.95f
            );
        for (int i = 0; i < 5; i++)
        {
            ParticleSystem.SpawnParticle<AfterDustParticleRendererGlowy>(
                ParticleID.Glowy,
                player.Center + new Vector2(Main.rand.NextFloat(-player.width / 2f, player.width / 2f), 16),
                player.velocity,
                Main.rand.NextFromList(Color.SlateBlue, Color.DarkSlateBlue),
                1f,
                scale: Main.rand.NextFloat(0.3f, 0.5f),
                data0: 30,
                data1: 2f,
                data2: 5f,
                data3: 0.95f
                );
        }
    }

    public override void AddRecipes()
    {

    }
}

public class MartianHoverModuleDropNPC : GlobalNPC
{
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return entity.type == NPCID.MartianWalker;
    }

    public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.Common(ItemType<MartianHoverModule>(), 10, 1, 1));
    }
}
