using System.Collections.Generic;
using System.Linq;
using NeoParacosm.Content.Items.Misc;
using NeoParacosm.Content.Items.Tools;
using NeoParacosm.Core.Systems.TerrorMode;

namespace NeoParacosm.Core.Players.Changes;

public class StartingInventoryPlayer : ModPlayer
{
    public override void ModifyStartingInventory(IReadOnlyDictionary<string, List<Item>> itemsByMod, bool mediumCoreDeath)
    {
        if (TerrorSystem.TerrorModeActive)
        {
            itemsByMod["Terraria"].Clear();
        }
    }

    public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath)
    {
        if (TerrorSystem.TerrorModeActive)
        {
            return [
                new Item(ItemType<TheRock>(), 1, 1),
            new Item(ItemType<LootToken>(), 1, 1)
            ];
        }
        return Enumerable.Empty<Item>();
    }
}