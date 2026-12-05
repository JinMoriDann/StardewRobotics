using System;
using System.Collections.Generic;

namespace StardewRobotics.Domain;

internal sealed class WalkState
{
    public int Facing = 2;
    public Tile? Next;
    public double Progress;
    public double Gait;
    public double Carry;
    public bool Retreating;
    public bool Following;
    public bool Collecting;
    public FarmRoute? Search;
    public Stack<Tile>? Path;
    public Tile Target;
    public double RetryAt;
    public double RetryDelay = .25;

    public (double X, double Y) Position(FarmBot bot) => Next is Tile next
        ? (bot.X + (next.X - bot.X) * Progress, bot.Y + (next.Y - bot.Y) * Progress)
        : (bot.X, bot.Y);

    public void Block(double now)
    {
        Search = null;
        Path = null;
        Carry = 0;
        RetryAt = now + RetryDelay;
        RetryDelay = Math.Min(2, RetryDelay * 2);
    }
}

internal sealed class FarmFollowers
{
    private readonly Dictionary<Guid, WalkState> states = new();
    private readonly HashSet<Tile> occupied = new();
    private int cursor;
    private double time;
    public int LastExpansions { get; private set; }
    public WalkState? Get(Guid id) => states.GetValueOrDefault(id);
    public bool Reserved(Tile tile) => occupied.Contains(tile);

    public void Clear()
    {
        states.Clear();
        occupied.Clear();
        cursor = 0;
    }

    public void Remove(FarmBot bot)
    {
        occupied.Remove(new Tile(bot.X, bot.Y));
        if (states.Remove(bot.Id, out var state) && state.Next is Tile next) occupied.Remove(next);
    }

    public bool Update(List<FarmBot> bots, Tile player, double dt, double speed, Func<Tile, bool> walkable,
        IReadOnlyDictionary<Guid, Tile>? goals = null, int budget = 64, bool localPlayer = true, Func<Tile,bool>? missionWalkable = null, IReadOnlyDictionary<Guid, Tile>? collectionGoals = null)
    {
        dt = Math.Clamp(dt, 0, .1);
        time += dt;
        LastExpansions = 0;
        if (bots.Count == 0) return false;
        occupied.Clear();
        foreach (var bot in bots)
        {
            occupied.Add(new Tile(bot.X, bot.Y));
            if (Get(bot.Id)?.Next is Tile next) occupied.Add(next);
        }

        bool moved = false;
        for (int i = 0; i < bots.Count; i++)
        {
            var bot = bots[(cursor + i) % bots.Count];
            bool mission = bot.Mission is not null;
            Tile target = player;
            if (mission && (goals is null || !goals.TryGetValue(bot.Id, out target))) continue;
            bool collecting = !mission && collectionGoals is not null && collectionGoals.TryGetValue(bot.Id, out target);
            if (!mission && !collecting) target = player;
            if (!mission && (bot.Waiting || !localPlayer)) continue;
            if (!states.TryGetValue(bot.Id, out var s)) states[bot.Id] = s = new WalkState();
            if (s.Collecting != collecting || (collecting && s.Target != target))
            { s.Path = null; s.Search = null; s.RetryAt = 0; s.Target = target; }
            s.Collecting = collecting;
            var here = new Tile(bot.X, bot.Y);
            var canWalk = mission ? missionWalkable ?? walkable : walkable;
            bool Free(Tile t) => (!localPlayer || t != player) && !occupied.Contains(t) && canWalk(t);

            if (s.Next is null)
            {
                int distance = here.Distance(target);
                if (distance <= 1) s.Following = false;
                if (distance > 3) s.Following = true;
                if (mission) s.Following = distance > 1;
                if (collecting) s.Following = distance > 0;
                if (!s.Following)
                {
                    s.Path = null;
                    s.Search = null;
                    s.Carry = 0;
                    continue;
                }

                if (s.Path is not null && s.Target.Distance(target) > (mission || collecting ? 0 : 2) && time >= s.RetryAt)
                    s.Path = null;
                if (s.Path is null)
                {
                    if (LastExpansions >= budget) continue;
                    if (s.Search is null)
                    {
                        if (time < s.RetryAt) continue;
                        // If the four adjacent slots are occupied, settle in the second ring.
                        int radius = collecting ? 0 : mission ? 1 : Free(new(player.X,player.Y-1)) || Free(new(player.X+1,player.Y))
                            || Free(new(player.X,player.Y+1)) || Free(new(player.X-1,player.Y)) ? 1 : 2;
                        if (distance <= radius) { s.RetryAt = time + .5; continue; }
                        s.Search = new FarmRoute(here, target, radius);
                        s.RetryAt = time + .25;
                    }
                    LastExpansions += s.Search.Advance(Math.Min(16, budget - LastExpansions), Free);
                    if (!s.Search.Finished) continue;
                    s.Target = s.Search.Target;
                    s.Path = s.Search.Steps;
                    s.Search = null;
                    if (s.Path is null) { s.Block(time); continue; }
                }
                if (!s.Path.TryPop(out var step) || !Free(step))
                {
                    s.Block(time);
                    continue;
                }
                if (s.Path.Count == 0) s.Path = null;
                occupied.Add(step);
                s.Next = step;
                s.Facing = step.Y < here.Y ? 0 : step.X > here.X ? 1 : step.Y > here.Y ? 2 : 3;
            }

            var destination = s.Next.Value;
            if (!s.Retreating && ((localPlayer && destination == player) || !canWalk(destination)))
            {
                s.Retreating = true;
                s.Block(time);
            }
            double advance = Math.Min(1, dt * speed) + s.Carry;
            s.Carry = 0;
            s.Gait += advance;
            if (s.Retreating)
            {
                s.Progress = Math.Max(0, s.Progress - advance);
                if (s.Progress > 0) continue;
                occupied.Remove(destination);
                s.Retreating = false;
            }
            else
            {
                s.Progress += advance;
                if (s.Progress < 1) continue;
                s.Carry = s.Progress - 1;
                occupied.Remove(here);
                bot.X = destination.X;
                bot.Y = destination.Y;
                moved = true;
                s.RetryDelay = .25;
            }
            s.Progress = 0;
            s.Next = null;
        }
        cursor = (cursor + 1) % bots.Count;
        return moved;
    }
}
