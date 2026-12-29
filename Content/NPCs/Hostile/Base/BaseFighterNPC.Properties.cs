using NeoParacosm.Content.Dusts;
using System.IO;
using Terraria.DataStructures;

namespace NeoParacosm.Content.NPCs.Hostile.Base;

public abstract partial class BaseFighterNPC : ModNPC
{
    public int AITimer = 0;

    public virtual bool SpriteFacesRight => true;

    public virtual float MovementSpeed => 2f;
    public virtual float ChaseSpeed => 5f;
    public virtual float Acceleration => 0.05f;
    public virtual float JumpHeight => 6f;
    public virtual float AggroRange => 400f;
    public virtual float MaxTargetDistance => 800f;

    public State CurrentState { get; set; } = State.Patrolling;
    public Vector2 OriginalHomePosition { get; set; }
    public Vector2 HomePosition { get; set; }
    public int CantSeeTargetTimer { get; set; } = 0;
    public Vector2 LastSeenTargetPos { get; set; }
    public Vector2 TargetPos { get; set; }
    public Vector2 DirToTargetPos => NPC.Center.DirectionTo(LastSeenTargetPos);

    public bool CanJump { get; set; } = false;

    public int PatrolTimer { get; set; } = 0;
    public virtual int PatrolDistance => 160;
    public virtual float MaxHomePositionDistance => 160;
    public float TooFarFromHomeTimer { get; set; } = 0;
    public float SwitchHomePositionInterval { get; set; } = 300;
    public int SwitchPatrolPositionInterval { get; set; } = 180;
    public int CantReachPatrolPositionTimer { get; set; } = 0;
    public virtual int CantReachPatrolPositionDuration => 300;
    public Vector2 CurrentPatrolPos { get; set; }

    public bool DoTeleportToHome { get; set; }

    public int InvestigatingTimer { get; set; } = 0;
    public virtual int InvestigatingDuration => 300;

    public virtual int IdleFrame => 0;
    public virtual int WalkingStartFrame => 0;
    public virtual int WalkingEndFrame => 0;
    public virtual int WalkingFrameDuration => 0;
    public virtual int JumpingFrame => 0;

    public virtual int HurtDust => DustID.Stone;
    public virtual int DeathDust => DustID.Stone;
}
