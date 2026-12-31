using NeoParacosm.Content.Items.Materials;
using NeoParacosm.Content.Projectiles.Friendly.Special;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics;
using Terraria.Localization;

namespace NeoParacosm.Content.Items.Armor.Generic;

[AutoloadEquip(EquipType.Head)]
public class IceBlockHead : ModItem
{
    static readonly float drBoost = 6;
    public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(drBoost);

    public override void SetStaticDefaults()
    {
        ArmorIDs.Head.Sets.PreventBeardDraw[Item.headSlot] = true;
    }

    public override void SetDefaults()
    {
        Item.width = 38;
        Item.height = 22;
        Item.defense = 6;
        Item.rare = ItemRarityID.Green;
        Item.value = Item.sellPrice(0, 1, 0, 0);
    }

    public override void UpdateEquip(Player player)
    {
        player.endurance += drBoost / 100f;
        player.GetModPlayer<IceBlockHeadPlayer>().Active = true;
    }

    public override void UpdateInventory(Player player)
    {

    }

    public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
    {
        drawData.color *= 0.9f;
        return base.ModifyEquipTextureDraw(ref drawInfo, ref drawData, equipTexture, methodName);
    }
}

public class IceBlockHeadPlayer : ModPlayer
{
    public bool Active { get; set; } = false;
    int retaliateCooldown = 0;

    public override void ResetEffects()
    {
        Active = false;
    }

    public override void UpdateEquips()
    {
        if (retaliateCooldown > 0)
        {
            retaliateCooldown--;
        }
    }

    public override void OnHurt(Player.HurtInfo info)
    {
        if (!Active)
        {
            return;
        }
        SoundEngine.PlaySound(SoundID.Item28, Player.Center);
        foreach (var npc in Main.ActiveNPCs)
        {
            if (npc.CanBeChasedBy() && npc.DistanceSQ(Player.Center) < 300 * 300)
            {
                npc.AddBuff(BuffID.Frostburn, 300);
            }
        }

        if (retaliateCooldown <= 0)
        {
            retaliateCooldown = 180;
            SoundEngine.PlaySound(SoundID.Item46 with { PitchRange = (0.4f, 0.6f) }, Player.Center);
            SoundEngine.PlaySound(SoundID.Item28 with { PitchRange = (0.2f, 0.4f), Volume = 0.5f }, Player.Center);
            for (int i = 0; i < 3 * LemonUtils.GetDifficulty(); i++)
            {
                Projectile.NewProjectileDirect(
                    Player.GetSource_FromThis(),
                    Player.Center,
                    Player.DirectionTo(Main.MouseWorld)
                    .RotatedBy(Main.rand.NextFloat(-MathHelper.Pi / 8f, MathHelper.Pi / 8f)) * Main.rand.NextFloat(8f, 12f),
                    ProjectileType<IceSpikeFriendly>(),
                    20,
                    8,
                    Main.myPlayer,
                    ai0: 600
                    );
            }
        }
    }
}

