using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using Newtonsoft.Json;
using StardewRobotics.Domain;

internal static class FollowChecks
{
    public static void Run(Action<bool, string> check)
    {
        var bots = new List<FarmBot>();
        FarmBot Add(int x, int y)
        {
            var bot = new FarmBot { Id = Guid.NewGuid(), X = x, Y = y, Name = "Lata", Model = FarmBot.Mk1, Battery = 100 };
            bots.Add(bot);
            return bot;
        }
        var followers = new FarmFollowers();
        var blocked = new HashSet<Tile>();
        bool Open(Tile t) => t.X >= 0 && t.X < 32 && t.Y >= 0 && t.Y < 20 && !blocked.Contains(t);
        void Tick(Tile goal) => followers.Update(bots, goal, 1d / 60, 4, Open);
        var first = Add(2, 5);
        for (int i = 0; i < 300; i++) Tick(new(5,5));
        check(first.X == 2 && followers.LastExpansions == 0, "three tiles: idle for 300 ticks");
        Tick(new(6,5));
        var state = followers.Get(first.Id)!;
        check(state.Progress is > 0 and < 1 && first.X == 2 && state.Facing == 1, "four tiles starts smooth east step");
        var next = state.Next!.Value;
        blocked.Add(next);
        Tick(new(6,5));
        check(first.X == 2 && state.Progress == 0, "dynamic obstacle retreats to reserved origin");
        for (int y = 0; y < 20; y++) blocked.Add(new(3,y));
        for (int i = 0; i < 220; i++) Tick(new(8,5));
        check(first.X < 3, "unreachable target stays behind wall");
        blocked.Remove(new(3,8));
        bool crossedGap = false;
        var directions = new HashSet<int>();
        bool stayedClear = true;
        for (int i = 0; i < 800; i++)
        {
            Tick(new(8,5));
            crossedGap |= first.X == 3 && first.Y == 8;
            stayedClear &= Open(new(first.X, first.Y));
            if (state.Next.HasValue) directions.Add(state.Facing);
        }
        check(crossedGap && stayedClear && new Tile(first.X,first.Y).Distance(new(8,5)) == 1,
            "reopened gap resumes and settles adjacent");
        check(directions.Contains(0) && directions.Contains(1) && directions.Contains(2), "direction follows detour");
        for (int i = 0; i < 300; i++) Tick(new(8,5));
        check(state.Next is null && followers.LastExpansions == 0, "arrival stays at rest");
        var data = new RobotSave(1, bots);
        check(data.IsValid(), "completed tiles preserve schema 1");
        followers.Clear();
        check(followers.Get(first.Id) is null && !followers.Reserved(next), "map change drops transient state");

        bots.Clear();
        blocked.Clear();
        for (int i = 0; i < 8; i++) Add(1, i + 1);
        bool unique = true;
        int peak = 0;
        var goal = new Tile(25,10);
        for (int i = 0; i < 1400; i++)
        {
            Tick(goal);
            peak = Math.Max(peak, followers.LastExpansions);
            var claimed = new HashSet<Tile>();
            foreach (var bot in bots)
            {
                unique &= claimed.Add(new(bot.X, bot.Y));
                if (followers.Get(bot.Id)?.Next is Tile movingTo) unique &= claimed.Add(movingTo);
            }
        }
        check(peak == 64 && unique, "eight followers share budget and never share origin or destination");
        check(bots.All(bot => new Tile(bot.X,bot.Y).Distance(goal) <= 2), "crowded companions settle in nearby rings");
        var removed = bots[0];
        followers.Remove(removed);
        check(!followers.Reserved(new(removed.X,removed.Y)), "removal releases occupancy");
        double Simulate(int fps)
        {
            var fleet = new FarmFollowers();
            var robot = new FarmBot { Id = Guid.NewGuid(), X = 1, Y = 1 };
            var one = new List<FarmBot> { robot };
            for (int i = 0; i < fps; i++) fleet.Update(one, new(12,1), 1d/fps, 4, Open);
            return fleet.Get(robot.Id)!.Position(robot).X;
        }
        check(Math.Abs(Simulate(30) - Simulate(60)) < .01, "same distance after one second at 30 and 60 Hz");
        var oldSave = JsonConvert.DeserializeObject<RobotSave>(
            "{\"Schema\":1,\"Robots\":[{\"Id\":\"a78aa288-a7ae-41f6-84b3-2b22d4434c42\",\"Name\":\"Lata\",\"Model\":\"FarmBot MK1\",\"Battery\":100,\"X\":10,\"Y\":2}]}")!;
        var legacy = oldSave.Robots!.Single();
        var walker = new FarmFollowers();
        for (int i = 0; i < 5; i++) walker.Update(oldSave.Robots!, new(2,2), 1d/60, 4, Open);
        check(oldSave.IsValid() && walker.Get(legacy.Id)!.Facing == 3 && legacy.X == 10,
            "0.2.2 record walks west and saves last completed tile mid-step");
        walker.Update(oldSave.Robots!, new(2,2), 1d/60, 4, t => t != new Tile(9,2) && Open(t));
        check(walker.Get(legacy.Id)!.Progress is > 0 and < .33 && walker.Reserved(new(9,2)),
            "mid-step obstacle reverses gradually with reservation held");

        foreach (int count in new[] { 0, 1, 5 })
            foreach (bool wall in new[] { false, true })
                Measure(count, wall);
    }

    private static void Measure(int count, bool wall)
    {
        var followers = new FarmFollowers();
        var fleet = Enumerable.Range(0, count).Select(i => new FarmBot { Id = Guid.NewGuid(), X = 2, Y = 2+i }).ToList();
        var samples = new double[3600];
        int peak = 0;
        bool Open(Tile t) => t.X >= 0 && t.X < 64 && t.Y >= 0 && t.Y < 32 && (!wall || t.X != 16);
        for (int i = 0; i < samples.Length; i++)
        {
            var goal = new Tile(36, 2 + (i / 60) % 24);
            long start = Stopwatch.GetTimestamp();
            followers.Update(fleet, goal, 1d/60, 4, Open);
            samples[i] = (Stopwatch.GetTimestamp() - start) * 1000d / Stopwatch.Frequency;
            peak = Math.Max(peak, followers.LastExpansions);
        }
        Array.Sort(samples);
        Console.WriteLine($"BENCH bots={count} wall={wall} p95={samples[3419]:F4}ms max={samples[^1]:F4}ms peak={peak}");
    }
}
