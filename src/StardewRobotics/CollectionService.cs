using System;
using System.Collections.Generic;
using System.Linq;
using StardewRobotics.Domain;
using StardewValley;
namespace StardewRobotics;
internal static class CollectionService
{
    public static int Coal(IList<Item> pack) => pack.Where(i => i?.QualifiedItemId == "(O)382").Sum(i => i.Stack);
    public static bool Pay(IList<Item> pack)
    {
        if (Coal(pack) < CollectionFuel.DailyCost) return false;
        int left = CollectionFuel.DailyCost;
        for (int i = 0; i < pack.Count && left > 0; i++)
        {
            if (pack[i]?.QualifiedItemId != "(O)382") continue;
            int take = Math.Min(left, pack[i].Stack);
            pack[i].Stack -= take;
            left -= take;
            if (pack[i].Stack == 0) pack[i] = null!;
        }
        return true;
    }
    public static bool Available(Debris debris, Chunk chunk) =>
        debris.Chunks.Contains(chunk) && debris.player.Value is null && !debris.isSinking.Value
        && !debris.isEssentialItem() && chunk.bounces > 2
        && debris.debrisType.Value is Debris.DebrisType.OBJECT or Debris.DebrisType.RESOURCE
        && (debris.item is not null || !string.IsNullOrEmpty(debris.itemId.Value));
    public static Tile At(Chunk chunk) => new((int)Math.Floor((chunk.position.X + 32) / 64f),
        (int)Math.Floor((chunk.position.Y + 32) / 64f));
    public static Item Materialize(Debris debris) => debris.item ?? ItemRegistry.Create(debris.itemId.Value, 1, debris.itemQuality);
    public static bool CanStore(IList<Item> pack, int capacity, Item item)
    {
        if (item.Stack <= 0 || !item.canBeTrashed() || item.specialItem || item.isLostItem
            || item is StardewValley.Object obj && (obj.questItem.Value || !string.IsNullOrEmpty(obj.questId.Value)
                || !string.IsNullOrEmpty(obj.orderData.Value))) return false;
        if (pack.Count < capacity || pack.Take(capacity).Any(i => i is null)) return true;
        return pack.Take(capacity).Any(i => i.Stack < i.maximumStackSize() && RobotCargo.Compatible(i,item));
    }
    // Recheck the native claim and chunk membership immediately before the transaction.
    public static int Collect(Debris debris, Chunk chunk, IList<Item> pack, int capacity)
    {
        if (!Available(debris, chunk)) return 0;
        var item = Materialize(debris);
        if (!CanStore(pack, capacity, item)) return 0;
        bool original = debris.item is not null;
        var source = new List<Item> { item };
        int moved = RobotCargo.Move(source, 0, pack, capacity, item.Stack);
        if (moved == 0) return 0;
        if (source[0] is null)
        {
            if (original) debris.item = null;
            debris.Chunks.Remove(chunk);
        }
        return moved;
    }
}
