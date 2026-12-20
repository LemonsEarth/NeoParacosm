using NeoParacosm.Core.Systems.Data;
using NeoParacosm.Core.Systems.TerrorMode;
using NeoParacosm.Core.Systems.World;

namespace NeoParacosm.Core.Commands;

public class DayCountCommand : ModCommand
{
    public override string Command => "setDayCount";
    public override bool IsCaseSensitive => false;
    public override CommandType Type => CommandType.World;

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (!ModLoader.TryGetMod("DragonLens", out Mod DragonLens))
        {
            Main.NewText("DragonLens must be enabled for this command!");
            return;
        }

        DayCountSystem.DayCount = args.Length > 0 && int.TryParse(args[0], out int dayCount) ? dayCount : 0;
        Main.NewText("Day Count is now " + DayCountSystem.DayCount + ".");
    }
}
