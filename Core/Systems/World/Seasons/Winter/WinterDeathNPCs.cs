using System.Collections.Generic;
using static Terraria.ID.NPCID;

namespace NeoParacosm.Core.Systems.World.Seasons.Winter;

public class WinterDeathNPCs : GlobalNPC
{
    public override bool InstancePerEntity => true;

    public static HashSet<int> CrittersThatDieDuringWinter { get; private set; } = new HashSet<int>
    {
        Snail,
        Bird,
        Grasshopper,
        Butterfly,
        Buggy,
        Sluggy,
        Worm,
        Grubby,
    };

    public static HashSet<int> NPCsThatDieDuringWinter { get; private set; } = new HashSet<int>
    {
        BloodCrawler,
        BlackRecluse,
        WallCreeper,
        JungleCreeper,

        Hornet,
        MossHornet,
        Derpling,
        Moth,
        ManEater,
        Snatcher,
        AngryTrapper,

        Dandelion
    };

    public override bool AppliesToEntity(NPC NPC, bool lateInstantiation)
    {
        return CrittersThatDieDuringWinter.Contains(NPC.type) || NPCsThatDieDuringWinter.Contains(NPC.type);
    }

    public override void UpdateLifeRegen(NPC npc, ref int damage)
    {
        if (SeasonSystem.CurrentSeason is EarlyWinter or LateWinter && (npc.Center.Y / 16) < Main.worldSurface)
        {
            if (CrittersThatDieDuringWinter.Contains(npc.type))
            {
                npc.DOTDebuff(2, ref damage);
            }
            else if (NPCsThatDieDuringWinter.Contains(npc.type))
            {
                npc.DOTDebuff(10, ref damage);
            }
        }
    }
}
