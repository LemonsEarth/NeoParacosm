using NeoParacosm.Content.Dusts;
using System.IO;
using Terraria.DataStructures;

namespace NeoParacosm.Content.NPCs.Hostile.Base;

public abstract partial class BaseFighterNPC : ModNPC
{
    public bool CanSeePlayer(Player player)
    {
        return Collision.CanHit(NPC, player);
    }

    public bool CanSeeTarget()
    {
        Player player = NPC.GetTarget();
        return Collision.CanHit(NPC, player) && NPC.DistanceSQ(player.Center) < MaxTargetDistance * MaxTargetDistance;
    }

    public bool IsGrounded()
    {
        if (NPC.velocity.Y < 0) return false;
        Vector2 NPCBottom = new Vector2(NPC.Bottom.X, NPC.Bottom.Y + 8);
        Point NPCBottomPoint = NPCBottom.ToTileCoordinates();
        return NPCBottomPoint.HasSolidTile();
    }

    public bool NextStepHasTile()
    {
        Vector2 NPCBottom = new Vector2(NPC.Bottom.X, NPC.Bottom.Y + 8);
        Point NPCBottomPoint = NPCBottom.ToTileCoordinates();
        NPCBottomPoint.X += 1;
        return NPCBottomPoint.HasSolidTile();
    }

    public bool IsPatrolPositionValid(ref Vector2 position)
    {
        Point posTileCoords = position.ToTileCoordinates();
        if (!WorldGen.InWorld(posTileCoords.X, posTileCoords.Y))
        {
            return false;
        }

        if (!posTileCoords.HasSolidTile())
        {
            for (int y = 1; y < 7; y++)
            {
                Point belowPos = new Point(posTileCoords.X, posTileCoords.Y + y);
                if (!WorldGen.InWorld(belowPos.X, belowPos.Y))
                {
                    return false;
                }
                if (belowPos.HasSolidTile())
                {
                    position = belowPos.ToWorldCoordinates();
                    return true;
                }
            }
            return false;
        }

        for (int y = 1; y < 7; y++)
        {
            Point abovePos = new Point(posTileCoords.X, posTileCoords.Y - y);
            if (!WorldGen.InWorld(abovePos.X, abovePos.Y))
            {
                return false;
            }
            if (!abovePos.HasSolidTile())
            {
                position = abovePos.ToWorldCoordinates();
                return true;
            }
        }
        return false;
    }

    public void FacePosition(Vector2 pos)
    {
        float toPosition = pos.X - NPC.Center.X;
        if (SpriteFacesRight)
        {
            NPC.spriteDirection = -LemonUtils.Sign(toPosition, 1);
        }
        else
        {
            NPC.spriteDirection = LemonUtils.Sign(toPosition, 1);
        }
    }

    public void MoveToPos(Vector2 position, float speed)
    {
        float dirX = LemonUtils.Sign(NPC.Center.DirectionTo(position).X, 1);
        if (dirX == 1 && NPC.velocity.X < speed)
        {
            NPC.velocity.X += dirX * Acceleration;
        }
        else if (dirX == -1 && NPC.velocity.X > -speed)
        {
            NPC.velocity.X += dirX * Acceleration;
        }

        if (LemonUtils.Sign(NPC.velocity.X, 1) != dirX)
        {
            NPC.velocity *= 0.9f;
        }

        Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);
        int tileHeight = NPC.height / 16;
        for (int j = -tileHeight / 2; j <= tileHeight / 2; j++)
        {
            int xVelSign = LemonUtils.Sign(NPC.velocity.X, 1);
            Vector2 NPCFrontPosition = NPC.Center + new Vector2(xVelSign * NPC.width, 0);
            Point npcCenterTilePoint = NPCFrontPosition.ToTileCoordinates();
            npcCenterTilePoint.Y += j;

            Point tilePointInFront = npcCenterTilePoint;
            //LemonUtils.DustPoint(tilePointInFront);
            if (tilePointInFront.HasSolidTile() && IsGrounded())
            {
                NPC.velocity.Y = -JumpHeight;
                break;
            }
        }
    }

}
