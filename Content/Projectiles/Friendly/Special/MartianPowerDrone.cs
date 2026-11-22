using NeoParacosm.Content.Dusts;
using NeoParacosm.Content.Items.Armor.Ranged.Martian;
using NeoParacosm.Content.Projectiles.Friendly.Ranged;
using NeoParacosm.Core.Systems.Particles;
using NeoParacosm.Core.Systems.Particles.Renderers;
using System.IO;
using Terraria.Audio;

namespace NeoParacosm.Content.Projectiles.Friendly.Special;

public class MartianPowerDrone : ModProjectile
{
    int AITimer = 0;
    ref float Mode => ref Projectile.ai[0];
    ref float DroneIndex => ref Projectile.ai[1];
    ref float AttackTimer => ref Projectile.ai[2];

    NPC currentTarget = null;
    Vector2 targetPos;

    Player player;

    int DronePosOffset => DroneIndex == 1 ? -1 : 1;

    enum DroneMode
    {
        Attack,
        Defend
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        writer.WriteVector2(targetPos);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        targetPos = reader.ReadVector2();
    }

    public override void SetStaticDefaults()
    {
        Main.projFrames[Projectile.type] = 1;
        Main.projPet[Projectile.type] = true;
    }

    public override void SetDefaults()
    {
        Projectile.width = 28;
        Projectile.height = 28;
        Projectile.tileCollide = false;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.minion = false;
        Projectile.DamageType = DamageClass.Summon;
        Projectile.penetrate = -1;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 30;
    }

    public override bool MinionContactDamage()
    {
        return false;
    }

    public override void OnKill(int timeLeft)
    {
        SoundEngine.PlaySound(SoundID.NPCHit42 with { PitchRange = (0.5f, 0.6f) }, player.Center);

        LemonUtils.DustBurst(8, Projectile.Center, DustID.Electric, 5, 5, 1f, 2f);
    }

    public override bool? CanCutTiles()
    {
        return false;
    }

    public override void AI()
    {
        player = Projectile.GetOwner();
        if (!player.IsAlive() || !player.GetModPlayer<MartianPowerArmorPlayer>().Active)
        {
            Projectile.Kill();
            return;
        }
        Mode = player.GetModPlayer<MartianPowerArmorPlayer>().Mode;
        Projectile.timeLeft = 2;

        if (AITimer == 0)
        {
            LemonUtils.DustBurst(8, Projectile.Center, DustID.Electric, 5, 5, 1f, 2f);
        }

        currentTarget = LemonUtils.GetClosestNPC(player.Center, 1000);

        ParticleSystem.SpawnParticle<BeforeProjectilesParticleRenderer>(
            ParticleID.Glowy,
            Projectile.Center + new Vector2(Projectile.width / 2, Main.rand.NextFloat(-Projectile.height / 5, Projectile.height / 5)).RotatedBy(Projectile.rotation),
            -Vector2.UnitX.RotatedBy(Projectile.rotation) * 5 + player.velocity,
            Main.rand.NextFromList(Color.SlateBlue, Color.DarkSlateBlue) with { A = 0 },
            1f,
            scale: Main.rand.NextFloat(0.1f, 0.4f),
            data0: 30,
            data1: 10f,
            data2: 15f,
            data3: 0.95f
            );

        if (currentTarget != null)
        {
            AttackBehavior();
            AttackTimer++;
        }
        else
        {
            PassiveBehavior();
            AttackTimer = 0;
        }

        AITimer++;
    }

    void AttackBehavior()
    {
        if (Mode == (int)DroneMode.Attack)
        {
            Vector2 playerToTarget = currentTarget.Center - player.Center;
            Vector2 targetPos = player.Center + playerToTarget * 0.5f;
            targetPos += playerToTarget.RotatedBy(DronePosOffset * MathHelper.PiOver2).SafeNormalize(Vector2.Zero) * 200;
            Projectile.MoveToPos(targetPos, 0.2f, 0.2f, 0.1f, 0.1f);
            Projectile.rotation = Projectile.DirectionTo(currentTarget.Center).ToRotation();

            if (AttackTimer % 20 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item91 with { PitchRange = (0.8f, 1f), Volume = 0.25f, MaxInstances = 10 }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item91 with { PitchRange = (-0.8f, -0.7f), Volume = 0.2f, MaxInstances = 10 }, Projectile.Center);
                if (Main.myPlayer == Projectile.owner)
                {
                    LemonUtils.QuickProj(
                        Projectile,
                        Projectile.Center,
                        Projectile.DirectionTo(currentTarget.Center) * 5,
                        ProjectileType<MartianPowerDroneProjectile>()
                        );
                }

            }
        }
        else if (Mode == (int)DroneMode.Defend)
        {
            int posOffset = DronePosOffset * 50;
            Vector2 targetPos = player.Center + new Vector2(posOffset, -50);
            if (Projectile.DistanceSQ(targetPos) > 16 * 16)
            {
                Projectile.MoveToPos(targetPos, 0.1f, 0.1f, 0.1f, 0.1f);
            }
            else
            {
                Projectile.velocity = Vector2.Zero;
            }
            Projectile.rotation = Projectile.DirectionTo(player.Center).ToRotation();
        }
    }

    void PassiveBehavior()
    {
        int posOffset = DronePosOffset * 50;
        Vector2 targetPos = player.Center + new Vector2(posOffset, -50);
        if (Projectile.DistanceSQ(targetPos) > 16 * 16)
        {
            Projectile.MoveToPos(targetPos, 0.25f, 0.25f, 0.15f, 0.15f);
        }
        else
        {
            Projectile.velocity = Vector2.Zero;
        }

        if (Mode == (int)DroneMode.Attack)
        {
            Projectile.rotation = player.direction == 1 ? 0f : MathHelper.Pi;
        }
        else if (Mode == (int)DroneMode.Defend)
        {
            Projectile.rotation = Projectile.DirectionTo(player.Center).ToRotation();
        }
    }
}
