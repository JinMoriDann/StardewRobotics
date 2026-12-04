using System;
using System.Collections.Generic;
using System.Linq;
using StardewValley;
using StardewValley.Objects;

namespace StardewRobotics;

internal static class RobotHat
{
    public static string Key(Guid id) => $"CaioPariz.StardewRobotics/equipment/{id:D}";
    public static Hat? Get(FarmerTeam team,Guid id) =>
        team.globalInventories.TryGetValue(Key(id),out var slot) && slot.Count > 0 ? slot[0] as Hat : null;

    public static bool Occupied(FarmerTeam team,Guid id) =>
        team.globalInventories.TryGetValue(Key(id),out var slot) && slot.Any(item => item is not null);

    // A negative index requests removal. A swap returns the old hat to the vacated slot.
    public static bool Exchange(FarmerTeam team,Guid id,IList<Item> pack,int capacity,int index)
    {
        var old = Get(team,id);
        if (index < 0)
        {
            if (old is null) return false;
            index = 0;
            while (index < capacity && index < pack.Count && pack[index] is not null) index++;
            if (index >= capacity) return false;
        }
        else if (index >= capacity || index >= pack.Count || pack[index] is not Hat { Stack: 1 }) return false;
        var slot = team.GetOrCreateGlobalInventory(Key(id));
        if (slot.Any(i => i is not null && !ReferenceEquals(i,old))) return false;
        if (index == pack.Count) pack.Add(null!);
        if (slot.Count == 0) slot.Add(null!);
        var incoming = pack[index];
        pack[index] = old!;
        try { slot[0] = incoming; }
        catch
        {
            if (!ReferenceEquals(slot[0],old)) slot[0] = old!;
            pack[index] = incoming;
            throw;
        }
        return true;
    }
}
