using System;
using System.Collections.Generic;
using System.Linq;

namespace StardewRobotics.Domain;

internal sealed class FarmBot
{
    public const string Mk1 = "FarmBot MK1";
    public const int Mk1Capacity = 36;
    [System.Runtime.Serialization.IgnoreDataMember]
    public int Capacity => Mk1Capacity;
    public RobotMission? Mission { get; set; }
    public bool Waiting { get; set; }
    public bool AutoCollect { get; set; }
    public bool PlayerCollision { get; set; } = true;
    public int CollectionPaidDay { get; set; } = -1;
    public Guid Id { get; init; }
    public string Name { get; set; } = "";
    public bool TryRename(string draft)
    {
        string name = draft.Trim();
        if (name.Length > 24 || !RobotSave.IsValidName(name)) return false;
        Name = name;
        return true;
    }
    public string Model { get; init; } = "";
    public int Battery { get; init; } = -1;
    public string? Location { get; set; }
    public int X { get; set; } = -1;
    public int Y { get; set; } = -1;
}

// Nullable fields distinguish an incomplete envelope from a new farm.
internal sealed record RobotSave(int? Schema, List<FarmBot>? Robots)
{
    public int WorkshopStage { get; set; }
    public int WorkshopDueDay { get; set; }
    public List<ChestDestination> Chests { get; init; } = new();
    public static RobotSave Empty() => new(3, new List<FarmBot>());

    public bool IsValid()
    {
        return Schema is 1 or 2 or 3 && Robots is not null
            && Robots.All(bot => bot is not null && bot.Id != Guid.Empty && IsValidName(bot.Name)
                && (Schema == 1 || !string.IsNullOrWhiteSpace(bot.Location))
                && (bot.Mission is null || bot.Mission.Valid(bot.Id))
                && bot.Model == FarmBot.Mk1 && bot.Battery == 100 && bot.X >= 0 && bot.Y >= 0)
            && Robots.Select(bot => bot.Id).Distinct().Count() == Robots.Count
            && Robots.Select(bot => (Schema == 1 ? "Farm" : bot.Location, bot.X, bot.Y)).Distinct().Count() == Robots.Count;
    }

    public RobotSave Upgrade()
    {
        if (Schema == 1)
            foreach (var bot in Robots!) bot.Location = "Farm";
        return Schema is 1 or 2 ? this with { Schema = 3 } : this;
    }

    public static bool IsValidName(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name.Length <= 32
        && name.All(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '_');

    [System.Runtime.Serialization.IgnoreDataMember]
    public bool CanOfferRepair => WorkshopStage == 1;
    public bool DiscoverWorkshop()
    {
        if (WorkshopStage != 0) return false;
        WorkshopStage = 1;
        return true;
    }

    public bool BeginRepair(int day, Func<bool> canPay, Action pay)
    {
        if (!CanOfferRepair || !canPay()) return false;
        pay();
        WorkshopDueDay = day + 1;
        WorkshopStage = 2;
        return true;
    }

    public bool RepairReady(int day) => WorkshopStage == 2 && day >= WorkshopDueDay;

    public FarmBot? BuildWorkshopRobot(bool rescue, Func<bool> canPay, Action pay, Func<FarmBot?> spawn)
    {
        if (WorkshopStage != (rescue ? 3 : 4) || (!rescue && !canPay())) return null;
        var robot = spawn();
        if (robot == null) return null;
        if (rescue) WorkshopStage = 4;
        else pay();
        return robot;
    }

    public FarmBot? Spawn(string name, int x, int y, int facing, Func<int, int, bool> canPlace, string location = "Farm")
    {
        (int X, int Y)[] offsets = { (0,-1), (1,0), (0,1), (-1,0), (1,-1), (1,1), (-1,1), (-1,-1) };
        for (int i = 0; i < offsets.Length; i++)
        {
            var offset = offsets[i < 4 ? (facing + i) % 4 : i];
            int tileX = x + offset.X;
            int tileY = y + offset.Y;
            if (Robots!.Any(bot => bot.Location == location && bot.X == tileX && bot.Y == tileY) || !canPlace(tileX, tileY))
                continue;

            var bot = new FarmBot
            {
                Id = Guid.NewGuid(), Name = name, Location = location, Model = FarmBot.Mk1,
                Battery = 100, X = tileX, Y = tileY
            };
            Robots!.Add(bot);
            return bot;
        }
        return null;
    }

    public bool Remove(Guid id) => Robots!.RemoveAll(bot => bot.Id == id) > 0;
}
