using Microsoft.Xna.Framework.Graphics;
using NeoParacosm.Content.Items.Weapons.Magic.Spells;
using NeoParacosm.Content.Projectiles.EffectProjectiles;
using NeoParacosm.Content.Projectiles.Friendly.Special;
using NeoParacosm.Core.Systems.Assets;
using NeoParacosm.Core.Systems.Misc;
using NeoParacosm.Core.Systems.Particles;
using NeoParacosm.Core.Systems.Particles.Renderers;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameInput;
using Terraria.Graphics.Shaders;
using Terraria.Localization;

namespace NeoParacosm.Content.Items.Armor.Ranged.Martian;

[AutoloadEquip(EquipType.Head)]
public class MartianPowerHelm : ModItem
{
    static readonly float damageBoost = 15;
    static readonly float critChanceBoost = 10;
    static readonly int minionBoost = 1;
    static readonly int sentryBoost = 1;
    static readonly int minionBoostSet = 2;
    static readonly int sentryBoostSet = 2;
    static readonly int mountDamageBoostSet = 20;
    static readonly int mountCritChanceBoostSet = 10;
    public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(damageBoost, critChanceBoost, minionBoost, sentryBoost);

    public static LocalizedText setBonusText;

    public override void SetStaticDefaults()
    {
        setBonusText = this.GetLocalization("SetBonus");
    }

    public override void SetDefaults()
    {
        Item.width = 28;
        Item.height = 28;
        Item.defense = 16;
        Item.rare = ItemRarityID.Yellow;
        Item.value = Item.sellPrice(0, 3, 0, 0);
    }

    public override void UpdateEquip(Player player)
    {
        player.GetDamage(DamageClass.Ranged) += damageBoost / 100f;
        player.GetDamage(DamageClass.Summon) += damageBoost / 100f;
        player.GetCritChance(DamageClass.Ranged) += critChanceBoost;
        player.maxMinions += minionBoost;
        player.maxTurrets += sentryBoost;
    }

    public override void UpdateInventory(Player player)
    {

    }

    public override bool IsArmorSet(Item head, Item body, Item legs)
    {
        return body.type == ItemType<MartianPowerArmor>() && legs.type == ItemType<MartianHoverModule>();
    }

    public override void UpdateArmorSet(Player player)
    {
        player.setBonus = setBonusText.Value;
        player.maxMinions += minionBoostSet;
        player.maxTurrets += sentryBoostSet;

        player.GetModPlayer<MartianPowerArmorPlayer>().Active = true;

        if (player.ownedProjectileCounts[ProjectileType<MartianPowerShield>()] < 1)
        {
            SoundEngine.PlaySound(SoundID.Zombie66 with { PitchRange = (0.5f, 0.6f) }, player.Center);
            Projectile.NewProjectile(player.GetSource_Accessory(Item), player.Center, Vector2.Zero, ProjectileType<MartianPowerShield>(), 0, 0f, player.whoAmI,
                ai0: 0,
                ai1: 0,
                ai2: 0
                );
        }

        if (player.ownedProjectileCounts[ProjectileType<MartianPowerDrone>()] < 2)
        {
            SoundEngine.PlaySound(SoundID.Zombie66 with { PitchRange = (0.5f, 0.6f) }, player.Center);
            int rangedDamage = (int)(player.GetDamage(DamageClass.Ranged).ApplyTo(60));
            int summonDamage = (int)(player.GetDamage(DamageClass.Summon).ApplyTo(60));
            int finalDamage = rangedDamage + summonDamage;
            Projectile.NewProjectile(player.GetSource_Accessory(Item), player.Center, Vector2.Zero, ProjectileType<MartianPowerDrone>(), finalDamage, 8f, player.whoAmI,
                ai0: 0,
                ai1: player.ownedProjectileCounts[ProjectileType<MartianPowerDrone>()] + 1,
                ai2: 0
                );
        }
    }
}

public class MartianPowerArmorPlayer : ModPlayer
{
    public bool Active { get; set; } = false;

    public int Mode { get; set; } = 0;
    public float DR = 0f;
    public float DRTimer = 0f;
    public float maxDRTimer = 600f;

    enum DroneMode
    {
        Attack,
        Defend
    }

    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (Active && KeybindSystem.ArmorAbility.JustReleased)
        {
            SoundEngine.PlaySound(SoundID.Item66 with { PitchRange = (0.5f, 0.6f) }, Player.Center);

            if (Mode == 0)
            {
                Mode = 1;
                PopupText.NewText(
                    new AdvancedPopupRequest
                    {
                        Color = Color.LightBlue,
                        Text = "Defensive Mode Activated!",
                        DurationInFrames = 90,
                        Velocity = -Vector2.UnitY * 10
                    },
                    Player.Center
                    );
                
            }
            else
            {
                Mode = 0;
                PopupText.NewText(
                    new AdvancedPopupRequest
                    {
                        Color = Color.SlateBlue,
                        Text = "Offensive Mode Activated!",
                        DurationInFrames = 90,
                        Velocity = -Vector2.UnitY * 10
                    },
                    Player.Center
                    );
                for (int i = 0; i < 50; i++)
                {
                    ParticleSystem.SpawnParticle<AfterDustParticleRendererGlowy>(
                        ParticleID.Glowy,
                        Player.Center,
                        Vector2.UnitY.RotatedBy(Main.rand.NextRotation()) * Main.rand.NextFloat(2f, 6f),
                        Main.rand.NextFromList(Color.SlateBlue, Color.LightBlue),
                        1f,
                        Main.rand.NextFloat(0.5f, 1f),
                        data0: 30,
                        data1: 5f,
                        data2: 20f,
                        data3: 0.95f
                    );
                }
            }
        }
    }

    public override void PostUpdateEquips()
    {
        if (Active && Mode == 1)
        {
            if (DRTimer < maxDRTimer)
            {
                DRTimer++;
            }
        }
        else
        {
            DRTimer = 0;
        }
    }

    public override void ModifyHurt(ref Player.HurtModifiers modifiers)
    {
        if (Active)
        {
            float damageMul = MathHelper.Clamp(1f - (DRTimer / maxDRTimer), 0.1f, 1f);
            modifiers.FinalDamage *= damageMul;

            SoundEngine.PlaySound(SoundID.NPCHit42 with { PitchRange = (0.5f, 0.6f) }, Player.Center);

            for (int i = 0; i < DRTimer / 20; i++)
            {
                ParticleSystem.SpawnParticle<AfterDustParticleRendererGlowy>(
                    ParticleID.Glowy,
                    Player.Center,
                    Vector2.UnitY.RotatedBy(Main.rand.NextRotation()) * Main.rand.NextFloat(2f, 6f),
                    Main.rand.NextFromList(Color.SlateBlue, Color.LightBlue),
                    1f,
                    Main.rand.NextFloat(0.5f, 1f),
                    data0: 30,
                    data1: 5f,
                    data2: 20f,
                    data3: 0.95f
                );
            }

            DRTimer = 0;
        }
    }

    public override void ResetEffects()
    {
        Active = false;
    }
}

public class MartianPowerHelmDropNPC : GlobalNPC
{
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return entity.type == NPCID.MartianSaucerCore;
    }

    public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.Common(ItemType<MartianPowerHelm>(), 5, 1, 1));
    }
}