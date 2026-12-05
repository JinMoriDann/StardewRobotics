using System;
using System.Collections.Generic;
using System.Linq;

namespace StardewRobotics.Domain;

internal sealed class MapArrival
{
    private readonly HashSet<Guid> pending = new();
    public bool Pending => pending.Count > 0;
    public bool Waiting(Guid id) => pending.Contains(id);
    public void Forget(Guid id) => pending.Remove(id);
    public void Reset() => pending.Clear();

    public void Begin(IEnumerable<FarmBot> robots, Func<FarmBot,bool>? recoverHere = null)
    {
        pending.Clear();
        foreach (var bot in robots)
            if (bot.Mission is null && (!bot.Waiting || recoverHere?.Invoke(bot) == true)) pending.Add(bot.Id);
    }

    // Search the connected neighborhood once for the whole fleet.
    public bool Place(List<FarmBot> robots, string location, Tile player, Func<Tile, bool> walkable,
        Func<Tile, bool> reserved)
    {
        if (!Pending || string.IsNullOrWhiteSpace(location)) return false;
        var occupied = robots.Where(b => b.Location == location).Select(b => new Tile(b.X,b.Y)).ToHashSet();
        var candidates = new Queue<Tile>();
        var frontier = new Queue<Tile>();
        var seen = new HashSet<Tile> { player };
        frontier.Enqueue(player);
        while (frontier.TryDequeue(out var tile))
        {
            Visit(new(tile.X, tile.Y - 1));
            Visit(new(tile.X + 1, tile.Y));
            Visit(new(tile.X, tile.Y + 1));
            Visit(new(tile.X - 1, tile.Y));
        }

        void Visit(Tile next)
        {
            if (next.Distance(player) > 6 || !seen.Add(next) || !walkable(next)) return;
            frontier.Enqueue(next);
            if (!occupied.Contains(next) && !reserved(next)) candidates.Enqueue(next);
        }

        bool changed = false;
        foreach (var bot in robots)
        {
            if (!Waiting(bot.Id)) continue;
            if (bot.Mission is not null) { Forget(bot.Id); continue; }
            var old = new Tile(bot.X, bot.Y);
            if (bot.Location == location && old != player && seen.Contains(old) && walkable(old) && !reserved(old))
            {
                Forget(bot.Id);
                continue;
            }
            if (!candidates.TryDequeue(out var target)) continue;
            bot.Location = location;
            bot.X = target.X;
            bot.Y = target.Y;
            Forget(bot.Id);
            changed = true;
        }
        return changed;
    }

    public static FarmBot? Nearest(IEnumerable<FarmBot> visible, Func<FarmBot,double> distance) =>
        visible.Select(bot => (Bot: bot, Distance: distance(bot))).Where(x => x.Distance <= 3)
            .OrderBy(x => x.Distance).ThenBy(x => x.Bot.Id).Select(x => x.Bot).FirstOrDefault();

    public static bool Confirm(Guid? preview, Guid requested, FarmBot? nearest) =>
        preview == requested && nearest?.Id == requested;
}
