using System;
using System.Collections.Generic;
using System.Linq;
using StardewRobotics.Domain;
using StardewValley;
namespace StardewRobotics;
internal sealed partial class ModEntry
{
    private readonly Dictionary<Guid, Tile> collectionGoals = new();
    private void RenewCollectionFuel()
    {
        if (!Ready) return;
        foreach (var bot in session!.Robots!)
        {
            int before = bot.CollectionPaidDay;
            CollectionFuel.Renew(bot, Game1.Date.TotalDays, () => CollectionService.Pay(RobotCargo.Open(bot)));
            dirty |= before != bot.CollectionPaidDay;
        }
    }
    private void PlanCollection(GameLocation map, Tile player)
    {
        collectionGoals.Clear();
        var claimed = new HashSet<Chunk>();
        foreach (var bot in localFleet)
        {
            if (!bot.AutoCollect || bot.CollectionPaidDay != Game1.Date.TotalDays || bot.Waiting || bot.Mission is not null
                || new Tile(bot.X,bot.Y).Distance(player) > 3) continue;
            var pack = RobotCargo.Open(bot);
            var here = new Tile(bot.X,bot.Y);
            Debris? best = null;
            Chunk? target = null;
            int distance = 5;
            foreach (var debris in map.debris)
            foreach (var chunk in debris.Chunks)
            {
                var tile = CollectionService.At(chunk);
                int next = here.Distance(tile);
                // Leave the owner's pickup range and all native attraction claims alone.
                if (claimed.Contains(chunk) || next >= distance || tile.Distance(player) <= 1
                    || tile.Distance(player) > 3 || !CollectionService.Available(debris,chunk)
                    || !CollectionService.CanStore(pack,bot.Capacity,CollectionService.Materialize(debris))) continue;
                best = debris; target = chunk; distance = next;
            }
            if (target is null || best is null) continue;
            claimed.Add(target);
            var goal = CollectionService.At(target);
            if (here == goal && followers.Get(bot.Id)?.Next is null)
            {
                if (CollectionService.Collect(best,target,pack,bot.Capacity) > 0) dirty = true;
            }
            else collectionGoals[bot.Id] = goal;
        }
    }
}
