using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using StardewRobotics.Domain;

static void Check(bool pass, string label)
{
    if (!pass) throw new Exception(label);
    Console.WriteLine("PASS " + label);
}

var a = RobotSave.Empty();
var b = RobotSave.Empty();
var first = a.Spawn("Lata", 10, 10, 2, (_, _) => true)!;
Check(first.Y == 11 && first.X == 10 && first.Battery == 100 && first.Model == FarmBot.Mk1, "front tile and MK1 defaults");
var second = a.Spawn("B", 10, 10, 2, (x, y) => y == 11)!;
Check(first.Id != second.Id && second.Y == 11 && second.X != 10, "robot and map occupancy");
var tried = new HashSet<(int, int)>();
Check(b.Spawn("C", 9, 12, 0, (x, y) => { tried.Add((x, y)); return false; }) is null
    && tried.Count == 8 && !tried.Contains((9, 12)) && b.Robots!.Count == 0, "all neighbors blocked");
var json = JsonConvert.SerializeObject(a);
var loaded = JsonConvert.DeserializeObject<RobotSave>(json)!;
Check(loaded.IsValid() && json == JsonConvert.SerializeObject(loaded), "save round trip with all fields");
Check(!b.Remove(first.Id) && loaded.Remove(first.Id) && loaded.Robots!.Single().Id == second.Id && a.Robots!.Count == 2, "targeted removal and session isolation");
Check(!(loaded with { Schema = 4 }).IsValid() && !(loaded with { Robots = null }).IsValid(), "unknown and incomplete envelope");
var invalid = JObject.Parse(json);
((JObject)invalid["Robots"]![0]!).Remove("X");
Check(!invalid.ToObject<RobotSave>()!.IsValid(), "missing coordinate");
loaded.Robots!.Add(loaded.Robots[0]);
Check(!loaded.IsValid(), "duplicate entry");
Check(RobotSave.IsValidName("Robô 01") && !RobotSave.IsValidName(" ") && !RobotSave.IsValidName("a^b"), "dialog-safe names");

var playable = new SpawnContext(true, true, false, true, true, false, true, false, false, false, true);
var inConsole = playable with { WindowActive = false, Paused = true };
Check(SpawnContext.CanWait(inConsole.Blocker()) && playable.Blocker() is null, "console focus returns to a playable tick");
Check(SpawnContext.CanWait((playable with { Paused = true }).Blocker()), "focused pause defers");
Check((inConsole with { IsFarm = false }).Blocker() == "farm", "interior cannot queue");
Check((inConsole with { Multiplayer = true }).Blocker() == "multiplayer"
    && (inConsole with { MainPlayer = false }).Blocker() == "player", "single-player authority");
Check((inConsole with { SessionLoaded = false }).Blocker() == "session"
    && (inConsole with { WorldReady = false }).Blocker() == "world", "save boundaries precede focus");
Check((playable with { HasMenu = true, Paused = true }).Blocker() == "menu"
    && (playable with { DialogueUp = true }).Blocker() == "dialogue", "menu and dialogue block on resume");
Check((inConsole with { EventUp = true }).Blocker() == "event"
    && (playable with { PlayerFree = false }).Blocker() == "busy", "event and player safety");

var queue = new SpawnQueue();
Check(queue.TryEnqueue("Lata", 100) && !queue.TryEnqueue("Outro", 5000), "pending slot keeps original request");
var menu = playable with { HasMenu = true, PlayerFree = false };
Check(queue.TakeResolved(inConsole.Blocker()) is null && queue.TakeResolved(menu.Blocker()) is null
    && queue.TakeResolved(menu.Blocker()) is null && queue.HasRequest, "focus then GameMenu preserves request across ticks");
Check(new[] { "busy", "pause", "dialogue", "event" }.All(blocker => queue.TakeResolved(blocker) is null)
    && queue.HasRequest, "transient blockers preserve pending request");
Check(!queue.Expire(60099) && queue.TakeResolved(playable.Blocker()) == "Lata"
    && queue.TakeResolved(null) is null, "eligible before deadline and consumed exactly once");
queue.TryEnqueue("Timeout", 100);
queue.TryEnqueue("Duplicate", 59000);
Check(!queue.Expire(60099) && queue.Expire(60100) && !queue.Expire(60101)
    && queue.TakeResolved(null) is null, "60s deadline survives duplicate submit and reports only once");
queue.TryEnqueue("Cancel", 70000);
Check(queue.Cancel() && !queue.Cancel() && queue.TakeResolved(null) is null, "cancel prevents later spawn");
foreach (string hardBlock in new[] { "world", "player", "multiplayer", "session", "farm" })
{
    queue.TryEnqueue("Reject", 0);
    Check(queue.TakeResolved(hardBlock) == "Reject" && !queue.HasRequest, "terminal rejection: " + hardBlock);
}
queue.TryEnqueue("Blocked", 0);
queue.TakeResolved("menu");
var resolvedName = queue.TakeResolved(null)!;
Check(RobotSave.Empty().Spawn(resolvedName, 10, 10, 0, (_, _) => false) is null && !queue.HasRequest,
    "occupied tiles on resume cannot produce a robot or a retry");

FollowChecks.Run(Check);

var migrated = JsonConvert.DeserializeObject<RobotSave>(@"{""Schema"":1,""Robots"":[{""Id"":""aa000000-0000-0000-0000-000000000001"",""Name"":""Lata"",""Model"":""FarmBot MK1"",""Battery"":100,""X"":5,""Y"":6}]}")!.Upgrade();
var fleet = migrated.Robots!;
var lata = fleet.Single();
var other = migrated.Spawn("Beto", 8, 8, 1, (_,_) => true)!;
Check(migrated.IsValid() && migrated.Schema == 3 && lata.Location == "Farm" && lata.X == 5, "schema 1 migrates to Farm");
var arrivals = new MapArrival();
var entrance = new Tile(7,7);
arrivals.Begin(fleet);
Check(!arrivals.Place(fleet, "", entrance, _ => true, _ => false) && arrivals.Pending, "invalid destination preserves queue");
Check(!arrivals.Place(fleet, "Town", entrance, _ => false, _ => false) && fleet.All(b => b.Location == "Farm"), "blocked arrival keeps origins");
Check(arrivals.Place(fleet, "Town", entrance, t => t == new Tile(8,7), _ => false)
    && lata.Location == "Town" && other.Location == "Farm" && arrivals.Pending, "partial arrival preserves both records");
var ids = fleet.Select(b => b.Id).ToArray();
arrivals.Begin(fleet);
Check(arrivals.Place(fleet, "UndergroundMine10#mine-10", entrance, _ => true, t => t == new Tile(7,6))
    && !arrivals.Pending && fleet.All(b => b.Location!.EndsWith("-10") && new Tile(b.X,b.Y) != new Tile(7,6))
    && migrated.IsValid(), "rapid warp redirects pending and active robots without overlap");
arrivals.Begin(fleet);
arrivals.Place(fleet, "UndergroundMine11#mine-11", entrance, _ => true, _ => false);
Check(fleet.Select(b => b.Id).SequenceEqual(ids) && !arrivals.Place(fleet, "Town", entrance, _=>true,_=>false)
    && fleet.All(b => b.Location!.EndsWith("-11")), "floor transition and repeated tick preserve identities");
var restored = JsonConvert.DeserializeObject<RobotSave>(JsonConvert.SerializeObject(migrated))!;
Check(restored.IsValid() && restored.Robots!.First().Location == lata.Location, "location round trip");
other.X=lata.X; other.Y=lata.Y; other.Location="Beach";
Check(migrated.IsValid(), "same coordinates valid across maps");
other.Location=null;
Check(!migrated.IsValid(), "current schema rejects missing map");
var nearest = MapArrival.Nearest(fleet.Where(b => b.Location == lata.Location), b => 3);
Check(nearest == lata && MapArrival.Nearest(fleet,b => 3.1) is null, "nearest scoped to local candidates and range");
Check(MapArrival.Confirm(lata.Id,lata.Id,lata) && !MapArrival.Confirm(null,lata.Id,lata)
    && !MapArrival.Confirm(lata.Id,lata.Id,other), "confirmation binds preview to current nearest");
arrivals.Begin(fleet);
arrivals.Forget(other.Id);
migrated.Remove(other.Id);
arrivals.Place(fleet,"FarmHouse",entrance,_=>true,_=>false);
Check(!arrivals.Pending && fleet.Count==1 && lata.Location=="FarmHouse", "remote removal while pending has no resurrection");

#if !PORTABLE_CHECKS
CargoChecks.Run(Check);
#endif

var contact = new PushContact();
Check(Enumerable.Range(0, 30).All(i => contact.Blocks(first.Id, i * 17, i)), "continuous contact initially blocks");
Check(!contact.Blocks(first.Id, 510, 30) && contact.Blocks(second.Id, 510, 30), "release only the pushed robot");
Check(contact.Blocks(first.Id, 590, 34), "interrupted push starts again");
contact.Clear();
Check(contact.Blocks(first.Id, 600, 35), "warp resets contact");
Check(Enumerable.Range(0,4).Select(i => RobotControls.Ahead(new Tile(0,0),i)).SequenceEqual(
    new[] {new Tile(0,-1),new Tile(1,0),new Tile(0,1),new Tile(-1,0)}), "action targets each facing direction");
foreach (int count in new[] {48,60,72})
{
    Check(RobotControls.Neighbors(35,count).Down == 47 && RobotControls.Neighbors(36,count).Up == 24
        && RobotControls.Neighbors(count-1,count).Down == -1 && RobotControls.Neighbors(11,count).Right == -1
        && RobotControls.Neighbors(0,count).Up == RobotControls.Edit && RobotControls.Neighbors(11,count).Up == RobotControls.Mode,
        "controller neighbors, headers and unlocked backpack slots: " + count);
}
var originalId = first.Id;
Check(!first.TryRename("  ") && !first.TryRename(new string('x',25)) && first.Name == "Lata", "invalid draft leaves original name");
Check(first.TryRename(new string('z',24)) && first.Id == originalId && second.Name == "B" &&
    JsonConvert.DeserializeObject<RobotSave>(JsonConvert.SerializeObject(a))!.Robots!.First().Name == first.Name,
    "rename limit, isolation and save identity");

var passage = new Passage("Town", new Tile(3,3), "BusStop", new Tile(1,1));
var toFarm = new Passage("BusStop", new Tile(2,2), "Farm", new Tile(5,5));
var ways = new[] {passage, new Passage("BusStop",default,"Town",default),toFarm};
Check(MapRoute.First("Town","Farm",ways) == passage && MapRoute.First("Town","Mine",ways) is null,
    "bounded route handles cycles and disconnected maps");
var runner = RobotSave.Empty().Spawn("Courier",0,1,1,(_,_)=>true)!;
runner.Mission = new SellInventoryMission { Robot = runner.Id };
var movers = new FarmFollowers();
var tasks = new Dictionary<Guid,Tile> { [runner.Id] = new Tile(8,1) };
var team = new List<FarmBot> {runner};
for (int i = 0; i < 200; i++)
{
    movers.Update(team,new Tile(50,50),.05,4,t => t.X >= 0 && t.X <= 9 && t.Y >= 0 && t.Y <= 3 &&
        t != new Tile(4,1),tasks,4,false);
    if (movers.LastExpansions > 4 || new Tile(runner.X,runner.Y) == new Tile(4,1)) throw new Exception("mission path budget/obstacle");
}
Check(new Tile(runner.X,runner.Y).Distance(tasks[runner.Id]) == 1, "mission walks offscreen to target within allocated budget");
var warp = new MapArrival();
warp.Begin(team,_=>true);
Check(!warp.Pending,"player warp never relocates an active mission");

foreach (PanelTab tab in Enum.GetValues<PanelTab>())
foreach (PanelDialog dialog in Enum.GetValues<PanelDialog>())
{
    var nav = new PanelNavigation(tab,dialog,24,false);
    var componentIds = nav.Rows.SelectMany(row=>row).ToHashSet();
    var seen = new HashSet<int>();
    var visit = new Queue<int>();
    visit.Enqueue(dialog == PanelDialog.None ? nav.Rows[1][0] : PanelNavigation.Cancel);
    while (visit.TryDequeue(out int id))
        if (seen.Add(id))
            foreach (int d in Enumerable.Range(0,4)) visit.Enqueue(nav.Neighbor(id,d));
    Check(seen.SetEquals(componentIds), $"all focus components reachable within {tab}/{dialog}");
}
var inventoryFocus = new PanelNavigation(PanelTab.Inventory,PanelDialog.None,12,false);
Check(Enumerable.Range(24,12).All(id=>inventoryFocus.Neighbor(id,2)==id+12 && inventoryFocus.Neighbor(id+12,0)==id),
    "crossing robot/backpack preserves all twelve columns");
