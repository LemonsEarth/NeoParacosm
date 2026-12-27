using NeoParacosm.Core.Globals.GlobalNPCs;
using Terraria.DataStructures;

namespace NeoParacosm.Common.Utils;

/// <summary>
/// Contains a lot of utillities and global usings
/// </summary>
public static partial class LemonUtils
{
    /// <summary>
    /// Checks if either master mode or FTW are enabled.
    /// </summary>
    /// <returns></returns>
    public static bool IsHard() => Main.masterMode || Main.getGoodWorld;

    public static void PrintAI(this NPC npc)
    {
        Main.NewText("ai0: " + npc.ai[0]);
        Main.NewText("ai1: " + npc.ai[1]);
        Main.NewText("ai2: " + npc.ai[2]);
        Main.NewText("ai3: " + npc.ai[3]);
    }

    public static void PrintLocalAI(this NPC npc)
    {
        Main.NewText("localAI0: " + npc.localAI[0]);
        Main.NewText("localAI1: " + npc.localAI[1]);
        Main.NewText("localAI2: " + npc.localAI[2]);
        Main.NewText("localAI3: " + npc.localAI[3]);
    }

    public static NPGlobalNPC NP(this NPC npc)
    {
        return npc.GetGlobalNPC<NPGlobalNPC>();
    }

    public static bool IsAlive(this NPC npc)
    {
        return npc.life > 0;
    }

    public static Point GetCenterTile(this NPC npc)
    {
        return npc.Center.ToTileCoordinates();
    }

    public static void StandardAnimation(this NPC NPC, int frameDuration, int frameHeight, int maxFrame = -1)
    {
        if (maxFrame == -1) maxFrame = Main.npcFrameCount[NPC.type];
        NPC.frameCounter += 1;
        if (NPC.frameCounter > frameDuration)
        {
            NPC.frame.Y += frameHeight;
            NPC.frameCounter = 0;
            if (NPC.frame.Y >= maxFrame * frameHeight)
            {
                NPC.frame.Y = 0;
            }
        }
    }

    /// <summary>
    /// Prevents the NPC from dropping anything.
    /// Should be used in SetStaticDefaults().
    /// </summary>
    /// <param name="npc"></param>
    public static void DontDropAnything(this NPC npc)
    {
        NPCID.Sets.CantTakeLunchMoney[npc.type] = true;
        NPCID.Sets.CannotDropSouls[npc.type] = true;
        NPCID.Sets.NeverDropsResourcePickups[npc.type] = true;
    }

    public static void HideFromBestiary(this NPC npc)
    {
        NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers()
        {
            Hide = true
        };
        NPCID.Sets.NPCBestiaryDrawOffset.Add(npc.type, value);
    }

    /// <summary>
    /// Returns true if the NPC's target is below the NPC's bottom point + bottomMargin, false if not. Returns null if the NPC has no target.
    /// </summary>
    /// <returns></returns>
    public static bool? ShouldFallThroughPlatforms(this NPC NPC, float bottomMargin = 8)
    {
        if (NPC.HasValidTarget)
        {
            if (NPC.GetTarget().Top.Y > NPC.Bottom.Y + bottomMargin)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        return null;
    }

    /// <summary>
    /// Attempts to find a safe position to teleport.
    /// </summary>
    /// <returns>Chosen position. Returns Vector2.Zero if no safe position is found.</returns>
    public static Vector2 FindSafeTeleportPosition(this NPC npc, Vector2 target, float maxDistanceToTarget, float minDistanceToTarget, int maxAttemptCount = 100)
    {
        int attemptCount = 0;
        while (attemptCount < maxAttemptCount)
        {
            Vector2 chosenPos = Vector2.Zero;
            chosenPos = target + RandomVector2Rectangular(maxDistanceToTarget, maxDistanceToTarget, minDistanceToTarget, minDistanceToTarget);

            Point16 topLeftTile = chosenPos.ToTileCoordinates16();
            Point16 bottomRightTile = (chosenPos + new Vector2(npc.width, npc.height)).ToTileCoordinates16();
            bool badPos = false;
            for (int x = topLeftTile.X; x < bottomRightTile.X; x++)
            {
                for (int y = topLeftTile.Y; y < bottomRightTile.Y; y++)
                {
                    Tile tile = Main.tile[x, y];
                    if (tile.HasTile || tile.LiquidAmount >= 200)
                    {
                        badPos = true;
                        break;
                    }

                }
                if (badPos)
                {
                    break;
                }
            }

            if (!badPos)
            {
                return chosenPos;
            }

            attemptCount++;
        }

        return Vector2.Zero;
    }

    public static Player GetTarget(this NPC npc)
    {
        if (npc.target == -1)
        {
            return null;
        }
        return Main.player[npc.target];
    }

    /// <summary>
    /// Basic DOT debuff effect.
    /// Should be called in ModNPC.UpdateLifeRegen().
    /// </summary>
    /// <param name="npc"></param>
    /// <param name="damagePerSecond"></param>
    /// <param name="damage"></param>
    public static void DOTDebuff(this NPC npc, float damagePerSecond, ref int damage)
    {
        if (npc.lifeRegen > 0) npc.lifeRegen = 0;
        npc.lifeRegen -= (int)(damagePerSecond * 2);
        if (damage < damagePerSecond)
        {
            damage = (int)damagePerSecond;
        }
    }

    /// <summary>
    /// Gets random position on the NPC's hitbox.
    /// Increase fluffX and fluffY to expand the range.
    /// Useful for spawning dusts on the NPC.
    /// </summary>
    /// <param name="npc"></param>
    /// <param name="fluffX"></param>
    /// <param name="fluffY"></param>
    /// <returns></returns>
    public static Vector2 RandomPos(this NPC npc, float fluffX = 0, float fluffY = 0)
    {
        Vector2 pos = npc.position + new Vector2(Main.rand.NextFloat(-fluffX, npc.width + fluffX), Main.rand.NextFloat(-fluffY, npc.height + fluffY));
        return pos;
    }

    /// <summary>
    /// Used by custom NPCs such as the Researcher which don't use normal NPC interact behavior.
    /// </summary>
    /// <returns>Whether the *local player* can talk to the NPC or not.</returns>
    public static bool CanTalkToNPC(NPC npc, float maxTalkDistance)
    {
        return Main.LocalPlayer.IsAlive()
        && npc.Hitbox.Contains(Main.MouseWorld.ToPoint())
        && Main.LocalPlayer.Distance(npc.Center) < maxTalkDistance
        && Main.mouseRight && Main.mouseRightRelease;
    }

    /// <summary>
    /// Draw basic afterimages.
    /// Should be used in PreDraw() or PostDraw().
    /// </summary>
    /// <param name="npc"></param>
    /// <param name="lightColor"></param>
    /// <param name="opacityMultiplier"></param>
    public static void DrawAfterimages(this NPC npc, Color lightColor, float opacityMultiplier = 1f)
    {
        Texture2D texture = TextureAssets.Npc[npc.type].Value;
        Rectangle sourceRect = npc.frame;
        Vector2 drawOrigin = sourceRect.Size() * 0.5f;
        for (int k = npc.oldPos.Length - 1; k > 0; k--)
        {
            Vector2 drawPos = (npc.oldPos[k] - Main.screenPosition) + drawOrigin;
            Color color = (npc.GetAlpha(lightColor) * ((npc.oldPos.Length - k) / (float)npc.oldPos.Length)) * opacityMultiplier;
            Main.EntitySpriteDraw(texture, drawPos, sourceRect, color, npc.rotation, drawOrigin, npc.scale, SpriteEffects.None, 0);
        }
    }

    /// <summary>
    /// If the NPC has a valid target, despawn when the distance between them is > hasValidTargetDistance.
    /// Else, despawn when the distance between them is > doesntHaveValidTargetDistance.
    /// </summary>
    /// <param name="NPC"></param>
    /// <param name="hasValidTargetDistance"></param>
    /// <param name="doesntHaveValidTargetDistance"></param>
    /// <returns>Whether the NPC despawned or not</returns>
    public static bool CheckAndDespawn(this NPC NPC, float hasValidTargetDistance = 2000, float doesntHaveValidTargetDistance = 1000)
    {
        if (NPC.GetTarget() != null)
        {
            float distance = 0;
            distance = NPC.HasValidTarget ? hasValidTargetDistance : doesntHaveValidTargetDistance;

            if (NPC.GetTarget().Distance(NPC.Center) > distance)
            {
                NPC.active = false;
                return true;
            }
        }

        return false;
    }

    public static string GetLocKey(this NPC npc)
    {
        return $"Mods.NeoParacosm.NPCs.{npc.ModNPC.Name}";
    }
}
