using System;
using System.Collections.Generic;
using System.Linq;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Locations;
using StardewRobotics.Domain;

namespace StardewRobotics;

// Resolve only explicit native transitions; never synthesize a destination.
internal sealed class MissionTravel
{
    public readonly Dictionary<string, GameLocation> Maps = new();
    private readonly List<Passage> edges = new();
    private readonly Dictionary<Passage,TravelDoor> doors = new();
    public string? LastFailure { get; private set; }

    public static bool Supported(GameLocation? map) => map?.map is not null
        && (map is MineShaft floor ? floor.mineLevel is >= 1 and <= 120 && MineShaft.activeMines.Contains(floor) : !map.IsTemporary);

    internal static GameLocation? Resident(string id) =>
        id.Contains("#mine-",StringComparison.Ordinal) || id.StartsWith("UndergroundMine",StringComparison.Ordinal)
            ? MineShaft.activeMines.FirstOrDefault(m => ModEntry.MapId(m) == id)
            : Game1.getLocationFromName(id);

    public void Refresh()
    {
        Maps.Clear();
        edges.Clear();
        doors.Clear();
        foreach (var map in Game1.locations)
        {
            Add(map);
            foreach (var building in map.buildings) Add(building.indoors.Value);
        }
        Add(Game1.currentLocation);
        // Door destinations may not be resident yet. Loading content does not move any actor.
        var pending = new Queue<GameLocation>(Maps.Values);
        var scanned = new HashSet<string>();
        while (pending.TryDequeue(out var map))
        {
            if (map is MineShaft || !scanned.Add(map.NameOrUniqueName) || scanned.Count > 256) continue;
            foreach (var w in map.warps) Resolve(w.TargetName);
            foreach (var entry in map.doors.Pairs)
                if (TravelDoor.TryParse(map.doesTileHaveProperty(entry.Key.X,entry.Key.Y,"Action","Buildings"),out var d)) Resolve(d.Map);
            void Resolve(string name)
            {
                if (Maps.ContainsKey(name) || name.StartsWith("UndergroundMine",StringComparison.Ordinal)) return;
                var target = Game1.getLocationFromName(name);
                if (target is null || target is MineShaft || target.IsTemporary) return;
                _ = target.Map;
                Add(target);
                if (Maps.ContainsKey(target.NameOrUniqueName)) pending.Enqueue(target);
            }
        }
        if (Maps.TryGetValue("Mine",out var lobby))
        {
            var layer = lobby.Map.GetLayer("Buildings");
            Tile? stairs = null, lift = null;
            for (int y=0;y<layer.LayerHeight;y++)
                for (int x=0;x<layer.LayerWidth;x++)
                    switch (lobby.doesTileHaveProperty(x,y,"Action","Buildings"))
                    {
                        case "Mine": case "Mine 1": stairs = new Tile(x,y); break;
                        case "MineElevator": lift = new Tile(x,y); break;
                    }
            foreach (var floor in MineShaft.activeMines.Where(Supported))
            {
                Add(floor);
                var id = ModEntry.MapId(floor);
                var baseTile = floor.tileBeneathLadder;
                var foot = new Tile((int)baseTile.X,(int)baseTile.Y);
                if (foot.Y > 0 && floor.getTileIndexAt(foot.X,foot.Y-1,"Buildings","mine") == 115)
                {
                    edges.Add(new Passage(id,new Tile(foot.X,foot.Y-1),"Mine",new Tile(23,8)));
                    if (stairs is Tile down && floor.mineLevel == 1) edges.Add(new Passage("Mine",down,id,foot));
                }
                var elevator = floor.tileBeneathElevator;
                if (lift is Tile panel && NavigationSurface.ElevatorServes(floor.mineLevel,MineShaft.lowestLevelReached) &&
                    elevator.Y > 0 && floor.getTileIndexAt((int)elevator.X,(int)elevator.Y-1,"Buildings","mine") == 112)
                {
                    var landing = new Tile((int)elevator.X,(int)elevator.Y);
                    edges.Add(new Passage("Mine",panel,id,landing));
                    edges.Add(new Passage(id,new Tile(landing.X,landing.Y-1),"Mine",new Tile(17,4)));
                }
            }
        }
        foreach (var map in Maps.Values)
        {
            if (map is MineShaft) continue;
            foreach (var w in map.warps)
            {
                if (w.npcOnly.Value || !Maps.TryGetValue(w.TargetName, out var target)) continue;
                var arrival = new Tile(w.TargetX,w.TargetY);
                if (target is Farm && map.NameOrUniqueName == "FarmHouse")
                {
                    var door = Farm.getFrontDoorPositionForFarmer(Game1.player);
                    arrival = new Tile(door.X,door.Y + 1);
                    edges.Add(new Passage(target.NameOrUniqueName,new Tile(door.X,door.Y),map.NameOrUniqueName,
                        new Tile(w.X,w.Y-1)));
                }
                edges.Add(new Passage(map.NameOrUniqueName,new Tile(w.X,w.Y),target.NameOrUniqueName,arrival));
            }
            foreach (var entry in map.doors.Pairs)
            {
                var door = entry.Key;
                if (!TravelDoor.TryParse(map.doesTileHaveProperty(door.X,door.Y,"Action","Buildings"),out var data) ||
                    !Maps.TryGetValue(data.Map,out var destination)) continue;
                var passage = new Passage(map.NameOrUniqueName,new Tile(door.X,door.Y),destination.NameOrUniqueName,data.Arrival);
                edges.Add(passage);
                if (data.Locked || data.CommunityCenter) doors[passage] = data;

            }
            foreach (var building in map.buildings)
            {
                var inside = building.indoors.Value;
                if (inside is null || !Maps.ContainsKey(inside.NameOrUniqueName) || building.daysOfConstructionLeft.Value > 0) continue;
                var back = inside.warps.FirstOrDefault(w => !w.npcOnly.Value && w.TargetName == map.NameOrUniqueName);
                if (back is null) continue;
                var door = building.getPointForHumanDoor();
                edges.Add(new Passage(map.NameOrUniqueName,new Tile(door.X,door.Y),inside.NameOrUniqueName,new Tile(back.X,back.Y-1)));
            }
        }
    }

    private void Add(GameLocation? map)
    {
        if (Supported(map)) Maps[ModEntry.MapId(map!)] = map!;
    }

    public string? Access(Passage edge, Farmer owner)
    {
        if (!Supported(Maps.GetValueOrDefault(edge.From)) || !Supported(Maps.GetValueOrDefault(edge.To))) return "mineWait";
        if (!doors.TryGetValue(edge,out var d)) return null;
        if (d.CommunityCenter)
            return DoorAccess.CommunityCenterUnlocked(Game1.MasterPlayer.mailReceived.Contains("ccDoorUnlock"),
                Game1.MasterPlayer.mailReceived.Contains("JojaMember")) ? null : "doorWait";
        var map = Maps[edge.From];
        bool key = owner.HasTownKey && map.InValleyContext() && (map is not BeachNightMarket || d.Map == "FishShop");
        if (d.Map == "FishShop" && owner.mailReceived.Contains("willyHours")) d = d with { Open = 800 };
        bool wed = !owner.HasTownKey && d.Map == "SeedShop" && Game1.shortDayNameFromDayOfSeason(Game1.dayOfMonth) == "Wed" && !Utility.HasAnyPlayerSeenEvent("191393");
        int points = d.Npc is not null && owner.friendshipData.TryGetValue(d.Npc,out var friendship) ? friendship.Points : 0;
        return DoorAccess.Blocked(d,Game1.timeOfDay,points,map.IsWinterHere(),key,
            GameLocation.AreStoresClosedForFestival() && map.InValleyContext(),wed,
            map.IsGreenRainingHere() && Game1.year == 1 && map is not Beach && map is not Forest && d.Map != "AdventureGuild");
    }

    public Passage? Route(string from, string to, Farmer owner, ISet<Passage> excluded)
    {
        LastFailure = null;
        var available = new List<Passage>();
        foreach (var edge in edges)
        {
            var reason = Access(edge,owner);
            if (reason is null && !excluded.Contains(edge)) available.Add(edge);
        }
        var route = MapRoute.First(from,to,available);
        if (route is null)
        {
            var possible = MapRoute.First(from,to,edges.Where(e => !excluded.Contains(e)));
            LastFailure = possible is Passage first ? Access(first,owner) ?? "doorWait" : "noRoute";
        }
        return route;
    }

    public static bool CanOpen(GameLocation map, Tile tile, Farmer owner)
    {
        var action = map.doesTileHaveProperty(tile.X,tile.Y,"Action","Buildings");
        var p = action?.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        if (p is null || p.Length == 0 || !map.interiorDoors.ContainsKey(new Microsoft.Xna.Framework.Point(tile.X,tile.Y))) return false;
        if (p[0] == "ConditionalDoor")
            return p.Length > 1 && !Game1.eventUp && GameStateQuery.CheckConditions(string.Join(" ",p.Skip(1)),map,owner);
        if (p[0] != "Door" || Game1.eventUp) return false;
        return p.Length == 1 || p.Skip(1).Any(n => owner.getFriendshipHeartLevelForNPC(n) >= 2 || owner.mailReceived.Contains("doorUnlock"+n)
            || n == "Sebastian" && map.IsGreenRainingHere() && Game1.year == 1);
    }

    public static void OpenNearby(GameLocation map, Tile here, Farmer owner)
    {
        foreach (var tile in new[] { here, new(here.X+1,here.Y),new(here.X-1,here.Y),new(here.X,here.Y+1),new(here.X,here.Y-1) })
            if (CanOpen(map,tile,owner)) map.openDoor(new xTile.Dimensions.Location(tile.X,tile.Y),false);
    }

    public static Tile? Bin(GameLocation map, Tile here) => map.buildings.OfType<ShippingBin>()
        .Where(b => b.daysOfConstructionLeft.Value <= 0)
        .Select(b => new Tile(b.tileX.Value,b.tileY.Value + b.tilesHigh.Value - 1))
        .OrderBy(t => t.Distance(here)).Cast<Tile?>().FirstOrDefault();
}
