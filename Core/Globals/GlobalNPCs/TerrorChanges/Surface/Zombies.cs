using NeoParacosm.Core.Systems.TerrorMode;
using Terraria.Audio;
using Terraria.DataStructures;

namespace NeoParacosm.Core.Globals.GlobalNPCs.TerrorChanges.Surface;

public class Zombies : TerrorNPC
{
    public override bool InstancePerEntity => true;

    public override bool Applies(NPC NPC, bool lateInstantiation)
    {
        return NPC.type == NPCID.Zombie;
    }

    public override void SetDefaults(NPC NPC)
    {

    }

    public override void OnSpawn(NPC npc, IEntitySource source)
    {
        if (Main.rand.NextBool(10))
        {
            npc.aiStyle = NPCAIStyleID.Herpling;
        }
        else if (source != null && source is EntitySource_SpawnNPC)
        {
            int extraNPCCount = Main.rand.Next(0, 3);
            for (int i = 0; i < extraNPCCount; i++)
            {
                var newZombie = NPC.NewNPCDirect(
                    npc.GetSource_FromThis("ZombieHordeSpawn"),
                    npc.position,
                    NPCID.Zombie
                    );

                newZombie.velocity = Main.rand.NextVector2Circular(2, 2);
                NetMessage.SendData(MessageID.SyncNPC, number: newZombie.whoAmI);
            }
        }
    }

    public override bool PreAI(NPC NPC)
    {
        return true;
    }

    void Dash(NPC NPC)
    {
        SoundEngine.PlaySound(SoundID.ZombieMoan with { PitchRange = (0.6f, 0.8f) }, NPC.Center);
        SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { PitchRange = (0.6f, 0.8f) }, NPC.Center);
        NPC.velocity.X += NPC.direction * 12;
        breakBlocksTimer = 10;
    }

    int breakBlocksTimer = 0;
    public override void AI(NPC NPC)
    {
        var npcCenterTile = NPC.GetCenterTile();
        var tilePosInFront = new Point(npcCenterTile.X + NPC.direction, npcCenterTile.Y);
        Point? farDoorTilePos = null;
        for (int i = 2; i < 5; i++)
        {
            var doorTestPos = new Point(npcCenterTile.X + NPC.direction * i, npcCenterTile.Y);
            var doorTest = Framing.GetTileSafely(doorTestPos);
            if (doorTest.HasTile && doorTest.TileType == TileID.ClosedDoor)
            {
                farDoorTilePos = doorTestPos;
                break;
            }
        }
        var tileInFront = Framing.GetTileSafely(tilePosInFront);
        if (tileInFront.HasUnactuatedTile)
        {
            if (tileInFront.TileType == TileID.ClosedDoor)
            {
                if (NPC.ai[1] == 5)
                {
                    Dash(NPC);
                }
            }
            else if (farDoorTilePos != null)
            {
                var farDoorTile = Framing.GetTileSafely(farDoorTilePos.Value);
                if (farDoorTile.HasUnactuatedTile && farDoorTile.TileType == TileID.ClosedDoor)
                {
                    Dash(NPC);
                }
            }
        }

        if (breakBlocksTimer > 0)
        {
            WorldGen.KillTile(tilePosInFront.X, tilePosInFront.Y - 1);
            WorldGen.KillTile(tilePosInFront.X, tilePosInFront.Y);
            WorldGen.KillTile(tilePosInFront.X, tilePosInFront.Y + 1);
            breakBlocksTimer--;
        }

        if (NPC.ai[3] > 300) NPC.ai[3] = 0;
    }

    public override void PostAI(NPC NPC)
    {

    }

    public override void OnHitPlayer(NPC NPC, Player target, Player.HurtInfo hurtInfo)
    {

    }
}
