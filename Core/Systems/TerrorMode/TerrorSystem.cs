using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader.IO;

namespace NeoParacosm.Core.Systems.TerrorMode;

public class TerrorSystem : ModSystem
{
    public static bool TerrorModeActive { get; set; } = false;

    public override void ClearWorld()
    {
        TerrorModeActive = false;
    }

    public override void SaveWorldData(TagCompound tag)
    {
        if (TerrorModeActive)
        {
            tag[nameof(TerrorModeActive)] = true;
        }
    }

    public override void LoadWorldData(TagCompound tag)
    {
        TerrorModeActive = tag.ContainsKey(nameof(TerrorModeActive));
    }

    public override void NetSend(BinaryWriter writer)
    {
        BitsByte flags = new BitsByte();
        flags[0] = TerrorModeActive;
        writer.Write(flags);
    }

    public override void NetReceive(BinaryReader reader)
    {
        BitsByte flags = reader.ReadByte();
        TerrorModeActive = flags[0];
    }
}
