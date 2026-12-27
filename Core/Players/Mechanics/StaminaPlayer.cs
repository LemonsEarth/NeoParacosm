using NeoParacosm.Core.Systems.TerrorMode;
using System.IO;
using Terraria.ModLoader.IO;

namespace NeoParacosm.Core.Players.Mechanics;

public class StaminaPlayer : ModPlayer
{
    public float Stamina { get; set; } = 100;
    public float DefaultMaxStamina { get; set; } = 100;
    public float MaxStamina { get; set; } = 100;

    public int StaminaRegenTimer { get; set; } = 0;
    public int StaminaRegenDelay { get; set; } = 30;
    public int DefaultStaminaRegenDelay { get; set; } = 30;
    public float DefaultStaminaRegenAmount { get; set; } = 1f;
    public float StaminaRegenAmount { get; set; } = 1f;
    public int TimeSinceStaminaRegened { get; set; } = 0;

    public float LastConsumedStaminaAmount { get; set; } = 0;

    public float RunningStaminaCost = 0.1f;
    public float DefaultRunningStaminaCost = 0.1f;
    public float JumpingStaminaCost = 10f;
    public float DefaultJumpingStaminaCost = 10f;
    public float DashingStaminaCost = 50f;
    public float DefaultDashingStaminaCost = 50f;

    public int ConsumedEnergyCrystals { get; set; } = 0;
    public int MaxConsumedEnergyCrystals { get; set; } = 10;
    public float EnergyCrystalStaminaBonus { get; set; } = 10f;

    bool InCombat => Player.GetModPlayer<InCombatPlayer>().InCombat;

    public override void ResetEffects()
    {
        MaxStamina = DefaultMaxStamina;
        StaminaRegenDelay = DefaultStaminaRegenDelay;
        StaminaRegenAmount = DefaultStaminaRegenAmount;
        RunningStaminaCost = DefaultRunningStaminaCost;
        JumpingStaminaCost = DefaultJumpingStaminaCost;
        DashingStaminaCost = DefaultDashingStaminaCost;
    }

    public void ConsumeStamina(float amount)
    {
        Stamina -= amount;
        LastConsumedStaminaAmount = amount;
        if (Stamina < 0)
        {
            Stamina = 0;
        }
        StaminaRegenTimer = StaminaRegenDelay;
    }

    public override void OnRespawn()
    {
        Stamina = MaxStamina;
    }

    public override void PreUpdateMovement()
    {
        StaminaRegenDelay = 60;
    }

    public override void UpdateEquips()
    {

        //Stamina = MaxStamina;
        MaxStamina += ConsumedEnergyCrystals * EnergyCrystalStaminaBonus;
    }

    public override void PostUpdateRunSpeeds()
    {

    }

    public override void PostUpdateMiscEffects()
    {

    }

    public override void PostUpdateEquips()
    {
        if (!TerrorSystem.TerrorModeActive) return;
        if (StaminaRegenTimer > 0)
        {
            StaminaRegenTimer--;
        }

        if (InCombat)
        {
            RunningStaminaConsumption();
            //JumpingStaminaConsumption();
            DashingStaminaConsumption();
        }

        RegenStamina();

        Stamina = MathHelper.Clamp(Stamina, 0, MaxStamina);
    }

    public void RunningStaminaConsumption()
    {
        if (MathF.Abs(Player.velocity.X) > Player.accRunSpeed - 1)
        {
            ConsumeStamina(RunningStaminaCost);
        }
    }

    public void JumpingStaminaConsumption()
    {
        if (Player.justJumped)
        {
            ConsumeStamina(JumpingStaminaCost);
        }
    }

    public int dashDelayFrameCount = 0;
    public bool DashJustStarted => dashDelayFrameCount == 1;

    public void DashDelayFrameCounter()
    {
        if (Player.dashDelay == -1)
        {
            dashDelayFrameCount++;
        }
        else
        {
            dashDelayFrameCount = 0;
        }
    }

    public void DashingStaminaConsumption()
    {
        DashDelayFrameCounter();
        if (Stamina < DashingStaminaCost)
        {
            Player.dashDelay = 2;
        }
        if (DashJustStarted)
        {
            ConsumeStamina(DashingStaminaCost);
        }
    }

    public void RegenStamina()
    {
        TimeSinceStaminaRegened++;
        if (StaminaRegenTimer == 0)
        {
            if (Stamina < MaxStamina)
            {
                Stamina += StaminaRegenAmount;
            }
            TimeSinceStaminaRegened = 0;
        }
    }

    public override void Initialize()
    {
        ConsumedEnergyCrystals = 0;
    }

    public override void SaveData(TagCompound tag)
    {
        tag["ConsumedEnergyCrystals"] = ConsumedEnergyCrystals;
    }

    public override void LoadData(TagCompound tag)
    {
        ConsumedEnergyCrystals = tag.GetInt("ConsumedEnergyCrystals");
    }

    public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
    {
        ModPacket packet = Mod.GetPacket();
        packet.Write((byte)NeoParacosm.MessageType.EnergyCrystalSync);
        packet.Write((byte)Player.whoAmI);
        packet.Write((byte)ConsumedEnergyCrystals);
        packet.Send(toWho, fromWho);
    }

    public void ReceivePlayerSync(BinaryReader reader)
    {
        ConsumedEnergyCrystals = reader.ReadByte();
    }

    public override void CopyClientState(ModPlayer targetCopy)
    {
        StaminaPlayer clone = (StaminaPlayer)targetCopy;
        clone.ConsumedEnergyCrystals = ConsumedEnergyCrystals;
    }

    public override void SendClientChanges(ModPlayer clientPlayer)
    {
        StaminaPlayer clone = (StaminaPlayer)clientPlayer;

        if (clone.ConsumedEnergyCrystals != ConsumedEnergyCrystals)
        {
            SyncPlayer(-1, Main.myPlayer, false);
        }
    }
}

public class StaminaConsumingItem : TerrorItem
{
    public static int GetStaminaCost(Item item)
    {
        if (item.useStyle != ItemUseStyleID.Swing &&
            item.useStyle != ItemUseStyleID.Thrust &&
            item.useStyle != ItemUseStyleID.Rapier)
        {
            return 0;
        }

        if (item.damage == -1)
        {
            return 0;
        }

        int cost = 0;

        cost += item.useTime;

        return cost;
    }

    public override bool CanUseItem(Item item, Player player)
    {
        return player.GetStamina() > GetStaminaCost(item);
    }

    public override bool? UseItem(Item item, Player player)
    {
        if (player.GetModPlayer<InCombatPlayer>().InCombat && player.ItemTimeIsZero && GetStaminaCost(item) > 0)
        {
            player.GetModPlayer<StaminaPlayer>().ConsumeStamina(GetStaminaCost(item));
            return true;
        }
        return null;
    }
}
