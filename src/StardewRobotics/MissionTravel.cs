using System;
using System.Collections.Generic;
using System.Linq;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Locations;
using StardewRobotics.Domain;

namespace StardewRobotics;

// Keep only already-resident maps. Accessing GameLocation.Map can load a map.
internal sealed class MissionTravel
{
    public readonly Dictionary<string, GameLocation> Maps = new();
    private readonly List<Passage> edges = new();
    private readonly Dictionary<(string,string),Passage?> routes = new();

    public static bool Supported(GameLocation? map) => map?.map is not null
        && map is not MineShaft && !map.IsTemporary;

    public void Refresh()
    {
        Maps.Clear();
        edges.Clear();
        routes.Clear();
        foreach (var map in Game1.locations)
        {
            Add(map);
            foreach (var building in map.buildings) Add(building.indoors.Value);
        }
        Add(Game1.currentLocation);
        foreach (var map in Maps.Values)
        {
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
                // Conditional doors have their own progression, schedule or friendship rules.
                string? action = map.doesTileHaveProperty(door.X,door.Y,"Action","Buildings");
                var parts = action?.Split(' ',StringSplitOptions.RemoveEmptyEntries);
                if (parts is not { Length: 4 } || parts[0] != "Warp" ||
                    !int.TryParse(parts[1],out int x) || !int.TryParse(parts[2],out int y) ||
                    !Maps.ContainsKey(parts[3])) continue;
                edges.Add(new Passage(map.NameOrUniqueName,new Tile(door.X,door.Y),parts[3],new Tile(x,y)));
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
        if (Supported(map)) Maps[map!.NameOrUniqueName] = map;
    }

    public Passage? Route(string from, string to)
    {
        if (!routes.TryGetValue((from,to),out var edge)) routes[(from,to)] = edge = MapRoute.First(from,to,edges);
        return edge;
    }

    public static Tile? Bin(GameLocation map, Tile here) => map.buildings.OfType<ShippingBin>()
        .Where(b => b.daysOfConstructionLeft.Value <= 0)
        .Select(b => new Tile(b.tileX.Value,b.tileY.Value + b.tilesHigh.Value - 1))
        .OrderBy(t => t.Distance(here)).Cast<Tile?>().FirstOrDefault();
}
