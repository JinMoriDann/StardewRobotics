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

var chestName = new ChestDestination(Guid.NewGuid(), 2, "Farm", 4, 8, "Chest");
Check(chestName.ResolveName("  ") == "Chest", "blank chest name retains automatic or saved name");
Check(chestName.ResolveName("  Tools  ") == "Tools", "explicit chest name trims whitespace");
var workshop = RobotSave.Empty();
var original = workshop.Spawn("Legacy", 3, 3, 2, (_,_) => true);
int charges = 0;
FarmBot? Create() => workshop.Spawn("Mk1", 4, 4, 2, (_,_) => true, "Workshop");
Check(workshop.WorkshopStage == 0 && workshop.Robots!.Single() == original, "legacy robot survives undiscovered workshop");
Check(!workshop.CanOfferRepair && workshop.DiscoverWorkshop() && !workshop.DiscoverWorkshop(), "one discovery per save");
workshop = JsonConvert.DeserializeObject<RobotSave>(JsonConvert.SerializeObject(workshop))!.Upgrade();
Check(workshop.CanOfferRepair, "discovery unlocks Robin across reload");
Check(!workshop.BeginRepair(5, () => false, () => charges++), "unfunded repair refused");
Check(workshop.BeginRepair(5, () => true, () => charges++) && !workshop.BeginRepair(5, () => true, () => charges++), "repair paid once");
Check(!workshop.RepairReady(5) && workshop.RepairReady(6), "repair takes one day");
workshop.WorkshopStage = 3;
Check(workshop.BuildWorkshopRobot(true, () => false, () => charges++, () => null) == null && workshop.WorkshopStage == 3, "blocked rescue retry");
Check(workshop.BuildWorkshopRobot(true, () => false, () => charges++, Create) != null && charges == 1, "free rescue");
workshop = JsonConvert.DeserializeObject<RobotSave>(JsonConvert.SerializeObject(workshop))!.Upgrade();
Check(workshop.BuildWorkshopRobot(true, () => true, () => charges++, Create) == null, "reload prevents duplicate rescue");
Check(workshop.BuildWorkshopRobot(false, () => false, () => charges++, Create) == null, "craft requires materials");
Check(workshop.BuildWorkshopRobot(false, () => true, () => charges++, Create) != null && charges == 2, "craft charges once after placement");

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
var order = new CommunityOrder(1, new() { new(0, 1, 0, 2, 5), new(0, 1, 1, 3, 1) });
Check(CommunityOrder.HasQuantity(5, 5) && !CommunityOrder.HasQuantity(4, 5) &&
    !CommunityOrder.HasQuantity(5, 0), "community: full positive quantity required");
Check(CommunityOrder.CanSubmit(1, false) && CommunityOrder.CanSubmit(2, true) &&
    !CommunityOrder.CanSubmit(1, true) && !CommunityOrder.CanSubmit(0, false),
    "community: bundle quota and manual last room donation");
order.Lines[0].Processed = true;
order.Lines[0].Donated = 5;
var reloadedOrder = JsonConvert.DeserializeObject<CommunityOrder>(JsonConvert.SerializeObject(order))!;
Check(reloadedOrder.Next()?.Slot == 3 && reloadedOrder.Lines[0].Donated == 5,
    "community: reload never selects settled donation again");
reloadedOrder.Lines[1].Processed = true;
Check(reloadedOrder.Next() == null, "community: invalidated line finishes without retry");
#endif

var contact = new PushContact();
Check(Enumerable.Range(0, 30).All(i => contact.Blocks(first, i * 17, i)), "continuous contact initially blocks");
Check(!contact.Blocks(first, 510, 30) && contact.Blocks(second, 510, 30), "release only the pushed robot");
Check(contact.Blocks(first, 590, 34), "interrupted push starts again");
contact.Clear();
Check(contact.Blocks(first, 600, 35), "warp resets contact");
Check(new FarmBot().PlayerCollision && lata.PlayerCollision, "player collision defaults on for new robots and legacy saves");
first.PlayerCollision = false;
Check(!contact.Blocks(first, 601, 35) && contact.Blocks(second, 601, 35), "toggle allows immediate passage for only the selected robot");
var collisionReload = JsonConvert.DeserializeObject<RobotSave>(JsonConvert.SerializeObject(a))!.Robots!;
Check(!collisionReload.Single(bot => bot.Id == first.Id).PlayerCollision
    && collisionReload.Single(bot => bot.Id == second.Id).PlayerCollision, "player collision round trips independently per robot");
first.PlayerCollision = true;
Check(contact.Blocks(first, 602, 35) && contact.Blocks(first, 618, 36), "reenabling starts a fresh push");
Check(PanelScroll.Clamp(8, 4, 6) == 0 && PanelScroll.Clamp(30, 11, 6) == 5,
    "scroll clamps short lists and stops at the final row");
Check(PanelScroll.Reveal(0, 6, 15, 6) == 1 && PanelScroll.Reveal(7, 2, 15, 6) == 2,
    "focus reveals rows above and below the viewport");
Check(PanelScroll.Reveal(4, 5, 15, 6) == 4 && PanelScroll.Reveal(4, 5, 5, 6) == 0,
    "focus preserves visible rows and clamps when contents shrink");

var settingsNav = new PanelNavigation(PanelTab.Settings, PanelDialog.None, 24, false);
Check(settingsNav.Neighbor(PanelNavigation.TabStart + (int)PanelTab.Settings, 2) == PanelNavigation.Collision
    && settingsNav.Neighbor(PanelNavigation.Collision, 2) == PanelNavigation.Mode, "collision button is reachable from the settings tab");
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

// Native events can start after a warp, finish on another map, or be skipped in place.
foreach (var (eventMap, finalMap) in new[] { ("Town", "Town"), ("Farm", "Farm"), ("Town", "Beach") })
{
    var save = RobotSave.Empty();
    var firstFollower = save.Spawn("First", 1, 1, 0, (_, _) => true)!;
    var secondFollower = save.Spawn("Second", 3, 1, 0, (_, _) => true)!;
    var worker = save.Spawn("Worker", 5, 1, 0, (_, _) => true)!;
    worker.Mission = new SellInventoryMission { Robot = worker.Id };
    firstFollower.PlayerCollision = false;
    var missionState = JsonConvert.SerializeObject(worker);
    var fleetBefore = save.Robots!.Select(b => b.Id).ToArray();
    var pending = new MapArrival();
    var scene = new EventRecovery();
    if (eventMap != "Farm") pending.Begin(save.Robots!);
    Check(scene.Observe(true) && scene.Observe(true) && firstFollower.Location == "Farm" && secondFollower.Location == "Farm",
        "event pauses all followers before placement");
    Check(!scene.Observe(false) && scene.Pending, "scene end or skip retains recovery through input locks");
    if (scene.Take())
    {
        pending.Begin(save.Robots!);
        pending.Place(save.Robots!, finalMap, new Tile(15, 15), _ => true, _ => false);
    }
    Check(!scene.Take() && !pending.Pending && firstFollower.Location == finalMap && secondFollower.Location == finalMap
        && (firstFollower.X, firstFollower.Y) != (secondFollower.X, secondFollower.Y) && !firstFollower.PlayerCollision
        && save.Robots!.Select(b => b.Id).SequenceEqual(fleetBefore)
        && JsonConvert.SerializeObject(worker) == missionState,
        "final-map recovery preserves fleet identity, settings, and exact mission state");
}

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
var activeMissionNav = new PanelNavigation(PanelTab.Missions,PanelDialog.None,24,true);
Check(activeMissionNav.Rows.Last().Contains(PanelNavigation.RecallMission), "active mission exposes cancellation");
foreach (var page in new[] { PanelTab.Deposit, PanelTab.Withdraw, PanelTab.Shopping, PanelTab.Community })
{
    var itemPreviewNav = new PanelNavigation(page,PanelDialog.None,24,false,3);
    var previewRow = itemPreviewNav.Rows.Last();
    Check(previewRow.Length == 3 &&
        itemPreviewNav.Neighbor(previewRow[0],1) == previewRow[1] &&
        itemPreviewNav.Neighbor(previewRow[0],0) != previewRow[0],
        $"preview slots participate in controller focus for {page}");
}
var inventoryFocus = new PanelNavigation(PanelTab.Inventory,PanelDialog.None,12,false);
Check(Enumerable.Range(24,12).All(id=>inventoryFocus.Neighbor(id,2)==id+12 && inventoryFocus.Neighbor(id+12,0)==id),
    "crossing robot/backpack preserves all twelve columns");

// Interior navigation regression: native door access and alternate map routes.
Check(TravelDoor.TryParse("LockedDoorWarp 3 8 HaleyHouse 900 2000 Haley 500",out var house), "parse native friendship door");
Check(TravelDoor.TryParse("WarpCommunityCenter",out var communityDoor) && communityDoor.CommunityCenter &&
    communityDoor.Map == "CommunityCenter" && communityDoor.Arrival == new Tile(32,23), "parse native Community Center transition");
Check(!DoorAccess.CommunityCenterUnlocked(false,false) && DoorAccess.CommunityCenterUnlocked(true,false) &&
    DoorAccess.CommunityCenterUnlocked(false,true), "Community Center door follows host progression");
var farmTown = new Passage("Farm",new Tile(1,1),"Town",new Tile(2,2));
var townCenter = new Passage("Town",new Tile(3,3),communityDoor.Map,communityDoor.Arrival);
Check(MapRoute.First("Farm","CommunityCenter",new[] { farmTown,townCenter }) == farmTown &&
    MapRoute.First("Town","CommunityCenter",new[] { farmTown,townCenter }) == townCenter &&
    MapRoute.First("Farm","CommunityCenter",new[] { farmTown }) is null, "Farm routes through Town only when Center access is available");
Check(!TravelDoor.TryParse("LockedDoorWarp x 8 House 900 2000",out _) && !TravelDoor.TryParse("MagicWarp 1 2 House",out _), "reject malformed and unknown doors");
Check(DoorAccess.Blocked(house,859,500,false,false,false,false,false) == "doorWait", "wait before opening");
Check(DoorAccess.Blocked(house,900,500,false,false,false,false,false) is null, "enter at opening with owner friendship");
Check(DoorAccess.Blocked(house,2000,500,false,false,false,false,false) == "doorWait", "closing boundary respected");
Check(DoorAccess.Blocked(house,1000,499,false,false,false,false,false) == "doorFriendship", "friendship restriction respected");
Check(DoorAccess.Blocked(house,1000,0,true,false,false,false,false) is null, "native winter exception");
Check(DoorAccess.Blocked(house,2100,500,false,true,false,false,false) is null, "native town key hours exception");
Check(DoorAccess.Blocked(house,2100,0,false,true,false,false,false) == "doorFriendship", "town key does not bypass friendship");
Check(DoorAccess.Blocked(house,1000,500,false,true,true,false,true) == "doorWait", "festival precedes native green rain exception");
Check(DoorAccess.Blocked(house,1000,500,false,false,false,true,false) == "doorWait", "Wednesday closure respected");
var direct = new Passage("Town",new Tile(1,1),"House",new Tile(2,2));
var alternative = new Passage("Town",new Tile(4,4),"Back",new Tile(2,2));
var backDoor = new Passage("Back",new Tile(3,3),"House",new Tile(3,4));
Check(MapRoute.First("Town","House",new[]{alternative,backDoor}) == alternative, "alternate route after inaccessible door excluded");
Check(MapRoute.First("Town","Back",new[]{direct,alternative,backDoor}) == alternative, "recipient moved: new destination replanned");

var doorMissionBot = new FarmBot { Id = Guid.NewGuid(), X = 0, Y = 0, Mission = new SellInventoryMission() };
var doorFollowerBot = new FarmBot { Id = Guid.NewGuid(), X = 0, Y = 2 };
var doorWalker = new FarmFollowers();
var doorGoals = new Dictionary<Guid,Tile> { [doorMissionBot.Id] = new(4,0) };
for (int i=0;i<300;i++) doorWalker.Update(new(){doorMissionBot,doorFollowerBot},new(4,2),1d/60,4,
    t => t.X >= 0 && t.X <= 4 && t.Y >= 0 && t.Y <= 2 && t.X != 1,doorGoals,64,true,
    t => t.X >= 0 && t.X <= 4 && t.Y == 0);
Check(doorMissionBot.X == 3 && doorFollowerBot.X == 0, "authorized mission door path preserves ordinary follower collision");

// Presentation stays deterministic, distance-driven and independent of navigation.
Check(Enumerable.Range(0,8).Select(i=>RobotAnimation.Sample(i/8d,true,0,0).Frame).SequenceEqual(new[]{0,1,1,1,0,2,2,2}), "animation planted stance between alternating feet");
Check(RobotAnimation.Sample(.25,true,0,0) == RobotAnimation.Sample(.25,true,100,999), "walking pose depends on distance not clock or identity");
Check(RobotAnimation.Sample(.25,true,0,0).BodyY == 0 && RobotAnimation.Sample(0,true,0,0).BodyY == 0, "walking body stays grounded");
Check(Enumerable.Range(0,900).All(i=>RobotAnimation.Sample(1,false,i/100d,0).Frame == 0), "idle never cycles walking frames");
Check(RobotAnimation.Sample(0,false,6.3,0).HeadX == 1 && RobotAnimation.Sample(0,false,6.3,1).HeadX == -1, "individual curious glance direction");
Check(RobotAnimation.Sample(0,false,6.3,0) != RobotAnimation.Sample(0,false,6.3,2048), "individual idle phase avoids synchronized fleet");
Check(RobotAnimation.Sample(0,false,6.3,0) == RobotAnimation.Sample(0,false,15.3,0), "idle cycle repeats deterministically");
Check(Enumerable.Range(0,900).All(i=> { var p=RobotAnimation.Sample(0,false,i/100d,123); return p.BodyY==0 && Math.Abs(p.HeadX)<=1 && p.HeadY is -1 or 0; }), "idle keeps body anchored and head within one pixel");
Check(RobotAnimation.Sample(0,false,0,0) == new RobotPose(0,0,0,0), "rest pose preserves original silhouette");

Check(!RobotTransactionAnimation.Sample(-.1,RobotGesture.Gift).Active && !RobotTransactionAnimation.Sample(1.2,RobotGesture.Gift).Active,"transaction gesture bounded lifetime");
Check(RobotTransactionAnimation.Sample(.6,RobotGesture.Gift).Lift > RobotTransactionAnimation.Sample(.6,RobotGesture.Sale).Lift,"gift presentation distinct from shipping toss");
Check(RobotTransactionAnimation.Sample(.6,RobotGesture.Gift).HeadY == 1,"successful transaction nod");
Check(RobotTransactionAnimation.Sample(1.19,RobotGesture.Sale).Alpha < .1f,"transaction item fades before return");

var basket = new ShoppingOrder { Budget=220, Requested=new() { ["a"]=5,["b"]=4,["gone"]=1 } };
int wallet=400, remainingStock=2;
void BuyBasket(ShoppingOrder order, MissionPhase phase) =>
    order.Settle(phase,id=>id=="a"?(30,remainingStock):id=="b"?(25,8):(0,0),()=>wallet,
        (id,n)=>{ if(id=="a") remainingStock-=n; return n; },cost=>wallet-=cost);
BuyBasket(basket,MissionPhase.Returning);
Check(wallet==400 && !basket.Settled,"shopping recall before counter leaves wallet untouched");
BuyBasket(basket,MissionPhase.Unloading);
Check(basket.Bought["a"]==2 && basket.Bought["b"]==2 && !basket.Bought.ContainsKey("gone"),"shopping honors current stock and repriced basket");
Check(basket.Spent==210 && wallet==190,"shopping confirmed budget and single service fee");
var restoredBasket=JsonConvert.DeserializeObject<ShoppingOrder>(JsonConvert.SerializeObject(basket))!;
BuyBasket(restoredBasket,MissionPhase.Unloading);
Check(restoredBasket.Settled && restoredBasket.Spent==210 && wallet==190,"saved shopping receipt cannot replay");
var secondBasket=new ShoppingOrder { Budget=400, Requested=new(){["a"]=5,["b"]=8} };
BuyBasket(secondBasket,MissionPhase.Unloading);
Check(!secondBasket.Bought.ContainsKey("a") && secondBasket.Bought["b"]==3 && wallet==15,"two robots revalidate common stock and wallet");
var poorBasket=new ShoppingOrder { Budget=int.MaxValue, Requested=new(){["b"]=int.MaxValue} };
BuyBasket(poorBasket,MissionPhase.Unloading);
Check(wallet==15 && poorBasket.Spent==0,"insufficient money charges no fee");
foreach(int space in new[]{0,1}) {
    var limited=new ShoppingOrder { Budget=500, Requested=new(){["a"]=5} };
    int coins=500;
    limited.Settle(MissionPhase.Unloading,_=>(20,5),()=>coins,(_,n)=>Math.Min(n,space),cost=>coins-=cost);
    Check(coins==(space==0?500:380),"shopping charges only delivered cargo, free slots "+space);
}

Check(NavigationSurface.Allows(true,true,true) && !NavigationSurface.Allows(true,false,false) && !NavigationSurface.Allows(true,true,false),"bridge deck, open water and broken deck");
Check(NavigationSurface.MineEntrance(120) == "Mine" && NavigationSurface.MineEntrance(121) == "SkullCave", "safe mine return entrances");
Check(NavigationSurface.ElevatorServes(5,5) && !NavigationSurface.ElevatorServes(10,9) && !NavigationSurface.ElevatorServes(9,20) && !NavigationSurface.ElevatorServes(125,150),"mine elevator access");
