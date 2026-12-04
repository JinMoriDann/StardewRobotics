using System;
using System.Collections.Generic;

namespace StardewRobotics.Domain;

internal readonly record struct Tile(int X, int Y)
{
    public int Distance(Tile other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
}

internal sealed class FarmRoute
{
    private static readonly Tile[] Directions = { new(0,-1), new(1,0), new(0,1), new(-1,0) };
    private readonly PriorityQueue<(Tile Tile, int Cost), (int Total, int Remaining)> open = new();
    private readonly Dictionary<Tile, (Tile Parent, int Cost)> visited = new();
    private readonly Tile start;
    public Tile Target { get; }
    public int Radius { get; }
    private int expansions;
    public bool Finished { get; private set; }
    public Stack<Tile>? Steps { get; private set; }

    public FarmRoute(Tile start, Tile target, int radius)
    {
        this.start = start;
        Target = target;
        Radius = radius;
        visited[start] = (start, 0);
        open.Enqueue((start, 0), (0, 0));
    }

    // Charge even stale entries against the per-update budget.
    public int Advance(int budget, Func<Tile, bool> passable)
    {
        int used = 0;
        while (used < budget && expansions < 2048 && open.TryDequeue(out var entry, out _))
        {
            used++;
            expansions++;
            var tile = entry.Tile;
            if (visited[tile].Cost != entry.Cost || (tile != start && !passable(tile))) continue;
            if (tile.Distance(Target) <= Radius)
            {
                Steps = new Stack<Tile>();
                while (tile != start)
                {
                    Steps.Push(tile);
                    tile = visited[tile].Parent;
                }
                Finished = true;
                break;
            }
            foreach (var offset in Directions)
            {
                var next = new Tile(tile.X + offset.X, tile.Y + offset.Y);
                int cost = entry.Cost + 1;
                if ((Radius > 0 && next == Target) || (visited.TryGetValue(next, out var seen) && seen.Cost <= cost)
                    || !passable(next)) continue;
                visited[next] = (tile, cost);
                int remaining = Math.Max(0, next.Distance(Target) - Radius);
                open.Enqueue((next, cost), (cost + remaining, remaining));
            }
        }
        Finished |= open.Count == 0 || expansions >= 2048;
        return used;
    }
}
