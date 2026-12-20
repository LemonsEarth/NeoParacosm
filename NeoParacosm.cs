global using Microsoft.Xna.Framework;
global using System;
global using Terraria;
global using Terraria.GameContent;
global using Terraria.ID;
global using Terraria.ModLoader;
global using ReLogic.Content;
global using NeoParacosm.Common.Utils;
global using NeoParacosm.Core.Systems.Assets;
global using static Terraria.ModLoader.ModContent;

global using Microsoft.Xna.Framework.Graphics;

namespace NeoParacosm;

// Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
public partial class NeoParacosm : Mod
{
    public static NeoParacosm Instance { get; private set; }

    public NeoParacosm()
    {
        MusicAutoloadingEnabled = false;
        MusicSkipsVolumeRemap = true;
    }

    public override void Load()
    {
        Instance = this;

    }
}
