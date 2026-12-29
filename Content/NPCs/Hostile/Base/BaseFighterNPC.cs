using NeoParacosm.Content.Dusts;
using System.IO;
using Terraria.DataStructures;

namespace NeoParacosm.Content.NPCs.Hostile.Base;

public abstract partial class BaseFighterNPC : ModNPC
{
    public enum State
    {
        Patrolling,
        Investigating,
        Chasing
    }

    public void TryFindTarget()
    {
        foreach (var player in Main.ActivePlayers)
        {
            //Main.NewText(player.name);
            if (!player.IsAlive() || player.npcTypeNoAggro[Type])
            {
                continue;
            }
            float distanceSQ = player.DistanceSQ(NPC.Center);
            float aggroAdjustedDistanceSQ = distanceSQ + -player.aggro;
            if (aggroAdjustedDistanceSQ < AggroRange * AggroRange)
            {
                bool canHitPlayer = CanSeePlayer(player);
                if (!canHitPlayer) continue;
                NPC.target = player.whoAmI;
            }
        }
    }

    public void CheckTarget()
    {
        Player target = NPC.GetTarget();
        if (target == null)
        {
            return;
        }

        if (!target.IsAlive())
        {
            NPC.target = -1;
            return;
        }

        bool canSeeTarget = CanSeeTarget();
        if (!canSeeTarget)
        {
            CantSeeTargetTimer++;
        }
        else
        {
            LastSeenTargetPos = target.Center;
            CantSeeTargetTimer = 0;
        }

        if (CantSeeTargetTimer > InvestigatingDuration)
        {
            NPC.target = -1;
            CantSeeTargetTimer = 0;
            return;
        }
    }

    public void SetCurrentState()
    {
        Player target = NPC.GetTarget();
        if (target != null)
        {
            if (CanSeeTarget())
            {
                CurrentState = State.Chasing;
            }
            else
            {
                CurrentState = State.Investigating;
            }
        }
        else
        {
            CurrentState = State.Patrolling;
        }
    }

    public void StateControl()
    {
        switch (CurrentState)
        {
            case State.Patrolling:
                PatrollingBehavior();
                break;
            case State.Chasing:
                ChasingBehavior();
                break;
            case State.Investigating:
                InvestigatingBehavior();
                break;
        }
    }

    public virtual void PatrollingAction()
    {
        MoveToPos(CurrentPatrolPos, MovementSpeed);
        FacePosition(CurrentPatrolPos);
    }

    public void PatrollingBehavior()
    {
        //Dust.NewDustPerfect(CurrentPatrolPos, DustID.GemDiamond, Vector2.Zero).noGravity = true;
        if (DoTeleportToHome)
        {
            if (NPC.DistanceSQ(HomePosition) < 40 * 40)
            {
                DoTeleportToHome = false;
            }
            NPC.Opacity -= 1 / 60f;
            if (NPC.Opacity <= 0f)
            {
                NPC.Center = HomePosition;
                NPC.Opacity = 1f;
                LemonUtils.DustBurst(10, NPC.Center, DustID.GemDiamond, 5, 5, 1.2f, 2f);
            }
        }
        InvestigatingTimer = 0;
        if (PatrolTimer >= SwitchPatrolPositionInterval || AITimer == 0)
        {
            Vector2 patrolPos = HomePosition + new Vector2(Main.rand.NextFloat(-PatrolDistance, PatrolDistance), 0);
            if (IsPatrolPositionValid(ref patrolPos))
            {
                CurrentPatrolPos = patrolPos;
                PatrolTimer = 0;
            }
            else
            {
                NPC.velocity = Vector2.Zero;
            }
        }

        if (MathF.Abs(NPC.Center.X - CurrentPatrolPos.X) > 16)
        {
            if (!Collision.CanHitLine(NPC.Center, 2, 2, CurrentPatrolPos, 2, 2))
            {
                if (CantReachPatrolPositionTimer >= CantReachPatrolPositionDuration)
                {
                    DoTeleportToHome = true;
                    CantReachPatrolPositionTimer = 0;
                }
                CantReachPatrolPositionTimer++;
            }
            PatrollingAction();
        }
        else
        {
            CantReachPatrolPositionTimer = 0;
            NPC.velocity.X = 0f;
        }

        if (PatrolTimer < SwitchPatrolPositionInterval)
        {
            PatrolTimer++;
        }
    }

    public virtual void ChasingAction()
    {
        MoveToPos(LastSeenTargetPos, ChaseSpeed);
        FacePosition(LastSeenTargetPos);

        if (LastSeenTargetPos.Y < NPC.Top.Y && IsGrounded() && !NextStepHasTile())
        {
            NPC.velocity.Y = -JumpHeight;
        }

        if (LastSeenTargetPos.Y < NPC.Top.Y && IsGrounded() && MathF.Abs(LastSeenTargetPos.X - NPC.Center.X) < JumpHeight * JumpHeight)
        {
            NPC.velocity.Y = -JumpHeight;
        }
    }

    public void ChasingBehavior()
    {
        //Dust.NewDustPerfect(LastSeenTargetPos, DustID.GemDiamond, Vector2.Zero).noGravity = true;
        CantReachPatrolPositionTimer = 0;
        InvestigatingTimer = 0;
        ChasingAction();
    }

    public virtual void InvestigatingAction()
    {
        MoveToPos(LastSeenTargetPos, ChaseSpeed);
        FacePosition(LastSeenTargetPos);

        if (LastSeenTargetPos.Y < NPC.Top.Y && IsGrounded() && !NextStepHasTile())
        {
            NPC.velocity.Y = -JumpHeight;
        }
    }

    public void InvestigatingBehavior()
    {
        //Dust.NewDustPerfect(LastSeenTargetPos, DustID.GemDiamond, Vector2.Zero).noGravity = true;
        CantReachPatrolPositionTimer = 0;
        InvestigatingAction();

        if (InvestigatingTimer < InvestigatingDuration)
        {
            InvestigatingTimer++;
        }
    }

    public override void OnSpawn(IEntitySource source)
    {
        OriginalHomePosition = NPC.Center.ToTileCoordinates().ToWorldCoordinates();
        HomePosition = NPC.Center.ToTileCoordinates().ToWorldCoordinates();
        CurrentPatrolPos = HomePosition;
    }

    public override void AI()
    {
        if (!WorldGen.SolidTile(HomePosition.ToTileCoordinates()))
        {
            HomePosition = new Vector2(HomePosition.X, HomePosition.Y + 16);
            CurrentPatrolPos = HomePosition;
        }
        if (NPC.target == -1)
        {
            TryFindTarget();
        }

        CheckTarget();
        SetCurrentState();

        if (IsGrounded())
        {
            CanJump = true;
        }

        StateControl();
        AITimer++;
    }

    public override void FindFrame(int frameHeight)
    {
        if (NPC.collideY)
        {
            if (NPC.velocity.X != 0)
            {
                NPC.frameCounter++;
                if (NPC.frameCounter > WalkingFrameDuration)
                {
                    NPC.frame.Y += frameHeight;
                    NPC.frameCounter = 0;
                    if (NPC.frame.Y > WalkingEndFrame * frameHeight)
                    {
                        NPC.frame.Y = WalkingStartFrame * frameHeight;
                    }
                }
            }
            else
            {
                NPC.frame.Y = IdleFrame * frameHeight;
            }
        }
        else
        {
            NPC.frame.Y = JumpingFrame * frameHeight;
        }

    }

    public override void HitEffect(NPC.HitInfo hit)
    {
        if (NPC.life <= 0)
        {
            LemonUtils.DustBurst(10, NPC.Center, DeathDust, 3, 3, 0.6f, 2f);
        }
        else
        {
            Dust.NewDustDirect(NPC.RandomPos(-8, -8), 2, 2, HurtDust);
        }
    }

    public override bool CheckActive()
    {
        return false;
    }

    public override bool? CanFallThroughPlatforms()
    {
        return NPC.ShouldFallThroughPlatforms(8);
    }
}
