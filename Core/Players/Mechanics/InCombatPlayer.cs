namespace NeoParacosm.Core.Players.Mechanics;

public class InCombatPlayer : ModPlayer
{
    public bool InCombat => TimeSinceLastHit > 0 || TimeSinceLastHurt > 0 || TimeSinceLastNearbyEnemy > 0;

    public int TimeSinceLastHit { get; private set; } = 0;
    public int TimeSinceLastHitThreshold { get; private set; } = 600;

    public int TimeSinceLastHurt { get; private set; } = 0;
    public int TimeSinceLastHurtThreshold { get; private set; } = 600;

    public int TimeSinceLastNearbyEnemy { get; private set; } = 0;
    public float NearbyEnemyCheckRadius { get; private set; } = 500f;
    public int TimeSinceLastNearbyEnemyThreshold { get; private set; } = 600;

    public void NearbyEnemyCheck()
    {
        foreach (var npc in Main.ActiveNPCs)
        {
            if (npc.CanBeChasedBy() &&
                npc.DistanceSQ(Player.Center) < NearbyEnemyCheckRadius * NearbyEnemyCheckRadius &&
                npc.target == Player.whoAmI
                )
            {
                TimeSinceLastNearbyEnemy = TimeSinceLastNearbyEnemyThreshold;
                break;
            }
        }
    }

    public override void PostUpdate()
    {
        NearbyEnemyCheck();

        if (TimeSinceLastHit > 0)
        {
            TimeSinceLastHit--;
        }

        if (TimeSinceLastHurt > 0)
        {
            TimeSinceLastHurt--;
        }

        if (TimeSinceLastNearbyEnemy > 0)
        {
            TimeSinceLastNearbyEnemy--;
        }
    }

    public override void OnHitAnything(float x, float y, Entity victim)
    {
        TimeSinceLastHit = TimeSinceLastHitThreshold;
    }

    public override void PostHurt(Player.HurtInfo info)
    {
        TimeSinceLastHurt = TimeSinceLastHurtThreshold;
    }
}