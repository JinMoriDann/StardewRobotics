using System;
using System.Collections.Generic;
using System.Linq;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewRobotics.Domain;
using StardewValley;

namespace StardewRobotics;

internal sealed partial class ModEntry
{
    private readonly Dictionary<Guid,(double Start,RobotGesture Kind,Item Item)> gestures = new();
    private readonly MissionTravel network = new();
    private readonly MapWalkers mapWalkers = new();
    private readonly Dictionary<Guid,Tile> goals = new();
    private readonly Dictionary<Guid,(Tile Tile,string? Map,int Tick)> progress = new();
    private readonly Dictionary<Guid,int> blockedSince = new();
    private readonly Dictionary<Guid,HashSet<Passage>> rejectedPassages = new();
    private readonly Dictionary<Guid,(string Destination, Passage Edge)> legs = new();
    private readonly Dictionary<Guid,int> returnMapChanged = new();
    private int groupCursor;
    private bool refreshTravel = true;

    private void ClearMissions()
    {
        gestures.Clear();
        blockedSince.Clear();
        rejectedPassages.Clear();
        legs.Clear();
        returnMapChanged.Clear();
        mapWalkers.Clear();
        goals.Clear();
        progress.Clear();
        refreshTravel = true;
    }

    private void Notice(FarmBot bot, string key) =>
        Game1.addHUDMessage(new HUDMessage(T("mission." + key, new { name = bot.Name }), HUDMessage.newQuest_type));

    private void DispatchGift(FarmBot bot,NPC npc,int slot,string signature)
    {
        var pack = RobotCargo.Open(bot);
        if (bot.Mission is not null || !MissionTravel.Supported(activeMap) || slot < 0 || slot >= pack.Count ||
            pack[slot] is not Item item || !GiftService.Accepts(Game1.player,npc,item))
        { Notice(bot,"giftDenied"); return; }
        var gift = new GiftDeliveryMission { Owner = Game1.player.UniqueMultiplayerID, Recipient = npc.Name, Slot = slot };
        bot.Mission = RobotCargo.ReserveGift(bot.Id,gift,pack,signature);
        StartTravel(bot);
        Notice(bot,"giftStarted");
    }

    private void Dispatch(FarmBot bot, IReadOnlyDictionary<int,string> selected)
    {
        if (bot.Mission is { } active)
        {
            RobotCargo.Release(active,RobotCargo.Open(bot));
            active.Return();
            active.Destination = activeId!;
        }
        else
        {
            if (!MissionTravel.Supported(activeMap)) { Notice(bot,"region"); return; }
            if (RobotCargo.EligibleCount(RobotCargo.Open(bot)) == 0) { Notice(bot,"empty"); return; }
            bot.Mission = RobotCargo.Reserve(bot.Id,RobotCargo.Open(bot),selected);
            Notice(bot,"started");
        }
        StartTravel(bot);
    }

    private void StartTravel(FarmBot bot)
    {
        returnMapChanged.Remove(bot.Id);
        rejectedPassages.Remove(bot.Id);
        blockedSince.Remove(bot.Id);
        legs.Remove(bot.Id);
        arrivals.Forget(bot.Id);
        if (bot.Location is string location) mapWalkers.For(location).Remove(bot);
        goals.Remove(bot.Id);
        progress.Remove(bot.Id);
        refreshTravel = true;
        dirty = true;
    }

    private void Block(FarmBot bot, string reason)
    {
        goals.Remove(bot.Id);
        progress.Remove(bot.Id);
        var mission = bot.Mission!;
        bool Waiting(string? failure) => failure == "doorWait" || mission.Gift is not null && GiftDeliveryMission.WaitingForAccess(failure);
        if (!blockedSince.TryGetValue(bot.Id,out int since) || Waiting(mission.Failure) && !Waiting(reason)) blockedSince[bot.Id] = Game1.ticks;
        else if (mission.Phase != MissionPhase.Returning && !Waiting(reason) && unchecked(Game1.ticks - since) >= (mission.Gift is null ? 600 : 3600))
        {
            RobotCargo.Release(mission,RobotCargo.Open(bot));
            mission.Return();
            mission.Destination = activeId!;
            blockedSince.Remove(bot.Id);
            progress.Remove(bot.Id);
            dirty = true;
            return;
        }
        if (mission.Failure == reason) return;
        Monitor.Log($"Mission navigation: robot={bot.Id}, map={bot.Location}, tile=({bot.X},{bot.Y}), water={network.Maps.GetValueOrDefault(bot.Location!)?.isWaterTile(bot.X,bot.Y)}, destination={mission.Destination}, recipient={mission.Gift?.Recipient}, phase={mission.Phase}, owner={Game1.player.UniqueMultiplayerID}, time={Game1.timeOfDay}, reason={reason}",LogLevel.Debug);
        mission.Failure = reason;
        Notice(bot,reason);
        dirty = true;
    }

    private void RunMissions(GameLocation local, Tile player, double speed, UpdateTickedEventArgs tick)
    {
        var robots = session!.Robots!;
        bool refresh = refreshTravel || tick.IsMultipleOf(120);
        if (refresh) { network.Refresh(); refreshTravel = false; }
        if (refresh || tick.IsMultipleOf(10))
        {
            foreach (var bot in robots.Where(b => b.Mission is not null))
            {
                try { Plan(bot, player); }
                catch (Exception ex)
                {
                    if (bot.Mission?.Failure != "failure") Monitor.Log(ex.ToString(),LogLevel.Error);
                    Block(bot,"failure");
                }
            }
        }
        localFleet.Clear();
        foreach (var bot in robots)
            if (Visible(bot)) localFleet.Add(bot);
        var groups = robots.Where(b => b.Location == activeId || b.Mission is not null)
            .Select(b => b.Location!).Distinct().ToArray();
        var view = Game1.viewport;
        var camera = new MissionNavigation(view.X, view.Y, view.Width, view.Height, Game1.tileSize);
        int budget = 64;
        for (int i = 0; i < groups.Length; i++)
        {
            var id = groups[(i + groupCursor) % groups.Length];
            bool here = id == activeId;
            GameLocation? map = here ? local : network.Maps.GetValueOrDefault(id);
            if (map?.map is null) continue;
            var fleet = here ? localFleet : robots.Where(b => b.Location == id).ToList();
            var walkers = mapWalkers.For(id);
            foreach (var bot in fleet.Where(b => b.Mission is not null))
                MissionTravel.OpenNearby(map,new Tile(bot.X,bot.Y),Game1.player);
            dirty |= walkers.Update(fleet,player,Game1.currentGameTime.ElapsedGameTime.TotalSeconds,
                here ? speed : 4, t => CanWalk(map,t),goals,budget,here,t => MissionCanWalk(map,t), here ? collectionGoals : null, camera);
            budget -= walkers.LastExpansions;
        }
        groupCursor = (groupCursor + 1) % Math.Max(1,groups.Length);
    }

    private static bool MissionCanWalk(GameLocation map, Tile tile) => CanWalk(map,tile) ||
        MissionTravel.CanOpen(map,tile,Game1.player) &&
        !map.objects.ContainsKey(new Microsoft.Xna.Framework.Vector2(tile.X,tile.Y)) &&
        !map.terrainFeatures.ContainsKey(new Microsoft.Xna.Framework.Vector2(tile.X,tile.Y)) &&
        !map.characters.Any(n => n.TilePoint.X == tile.X && n.TilePoint.Y == tile.Y);

    private void RecallGift(FarmBot bot)
    {
        var mission = bot.Mission!;
        RobotCargo.Release(mission,RobotCargo.Open(bot));
        mission.Return();
        StartTravel(bot);
        Notice(bot,"giftInterrupted");
    }

    private void Plan(FarmBot bot, Tile player)
    {
        if (gestures.TryGetValue(bot.Id,out var gesture))
        {
            if (RobotTransactionAnimation.Sample(animationTime-gesture.Start,gesture.Kind).Active)
            { goals.Remove(bot.Id); return; }
            gestures.Remove(bot.Id);
        }
        var m = bot.Mission!;
        var from = bot.Location!;
        string to = m.Phase == MissionPhase.Returning ? activeId! : "Farm";
        var destination = m.Logistics is null ? null : session!.Chests.Find(d => d.Id == m.Logistics.DestinationId && d.Owner == Game1.player.UniqueMultiplayerID);
        if (m.Logistics is not null && m.Phase != MissionPhase.Returning)
        {
            if (destination is null || ChestLogistics.Resolve(destination) is null)
            { m.Return(); StartTravel(bot); Notice(bot,"chestMissing"); return; }
            to = destination.Map;
        }
        var community = m.Community;
        var donation = community?.Next();
        var center = community != null && m.Phase != MissionPhase.Returning ? CommunityDonations.Center() : null;
        if (community != null && m.Phase != MissionPhase.Returning)
        {
            if (donation == null || center == null || community.Owner != Game1.player.UniqueMultiplayerID)
            {
                RobotCargo.Release(m,RobotCargo.Open(bot));
                m.Return(); StartTravel(bot); return;
            }
            to = MapId(center);
        }
        var purchase = m.Shopping;
        var shop = purchase == null ? null : Array.Find(ShopCounter.All,s=>s.Id==purchase.Shop);
        if (purchase != null && m.Phase != MissionPhase.Returning)
        {
            if (shop == null || !shop.Available() || purchase.Settled || purchase.Owner!=Game1.player.UniqueMultiplayerID)
            { m.Return(); StartTravel(bot); return; }
            to=shop.Map;
        }
        NPC? recipient = null;
        if (m.Gift is { } gift)
        {
            if (m.Phase != MissionPhase.Returning)
            {
                if (gift.Attempted || gift.Owner != Game1.player.UniqueMultiplayerID)
                { RecallGift(bot); return; }
                recipient = Game1.getCharacterFromName(gift.Recipient);
                if (recipient is null || recipient.IsInvisible || recipient.isSleeping.Value ||
                    !MissionTravel.Supported(recipient.currentLocation) || !recipient.currentLocation.characters.Contains(recipient))
                { Block(bot,"giftWait"); return; }
                var cargo = RobotCargo.Open(bot);
                if (gift.Slot >= cargo.Count || !GiftService.Available(Game1.player,recipient,cargo[gift.Slot])) { RecallGift(bot); return; }
                to = MapId(recipient.currentLocation);
            }

        }
        if (m.Phase == MissionPhase.Returning && activeMap is StardewValley.Locations.MineShaft mine && from != to &&
            (!MissionTravel.Supported(mine) || network.Route(from,to,Game1.player,new HashSet<Passage>()) == null))
        {
            to = NavigationSurface.MineEntrance(mine.mineLevel);
            if (from == to) { Block(bot,mine.mineLevel > 120 ? "skullWait" : "mineWait"); return; }
        }
        if (m.Destination != to)
        {
            if (m.Phase == MissionPhase.Returning) returnMapChanged[bot.Id] = Game1.ticks;
            Monitor.Log($"Mission route recalculated: robot={bot.Id}, from={from}, destination={to}",LogLevel.Trace);
            m.Destination = to; goals.Remove(bot.Id); progress.Remove(bot.Id); rejectedPassages.Remove(bot.Id);
            legs.Remove(bot.Id); blockedSince.Remove(bot.Id);
            mapWalkers.For(from).Remove(bot); dirty = true;
        }
        if (!network.Maps.TryGetValue(from,out var map) || !MissionTravel.Supported(map) ||
            !MissionTravel.Supported(network.Maps.GetValueOrDefault(to)))
        { Block(bot,"region"); return; }
        var here = new Tile(bot.X,bot.Y);
        var walkers = mapWalkers.For(from);
        Passage? leg = null;
        Tile target;
        if (from != to)
        {
            if (!rejectedPassages.TryGetValue(bot.Id,out var rejected)) rejectedPassages[bot.Id] = rejected = new();
            if (legs.TryGetValue(bot.Id,out var cached) && cached.Destination == to && cached.Edge.From == from &&
                !rejected.Contains(cached.Edge) && network.Access(cached.Edge,Game1.player) is null)
                leg = cached.Edge;
            else
            {
                leg = network.Route(from,to,Game1.player,rejected);
                if (leg is Passage valid) legs[bot.Id] = (to,valid);
                else legs.Remove(bot.Id);
            }
            if (leg is null) { progress.Remove(bot.Id); rejected.Clear(); Block(bot,network.LastFailure ?? "noRoute"); return; }
            target = leg.Value.Exit;
        }
        else if (m.Phase == MissionPhase.Returning) target = player;
        else if (donation != null && center != null)
        {
            if (CommunityDonations.Note(center,donation.Area) is not Tile note) { Block(bot,"blocked"); return; }
            target = note;
        }
        else if (shop != null)
        {
            if (shop.Counter(map) is not Tile counter) { Block(bot,"blocked"); return; }
            target=counter;
        }
        else if (destination is not null) target = new Tile(destination.X,destination.Y);
        else if (recipient is not null) target = new Tile(recipient.TilePoint.X,recipient.TilePoint.Y);
        else if (MissionTravel.Bin(map,here) is Tile bin) target = bin;
        else { Block(bot,"noBin"); return; }

        if (recipient is not null && m.Gift is { } travellingGift)
        {
            if (travellingGift.Polls >= 1080) { RecallGift(bot); return; }
            travellingGift.Polls++;
            dirty = true;
        }

        if (here.Distance(target) > 1 || walkers.Get(bot.Id)?.Next is not null)
        {
            if (!progress.TryGetValue(bot.Id,out var last))
                progress[bot.Id] = (here,from,Game1.ticks);
            else if (last.Tile != here || last.Map != from)
            {
                progress[bot.Id] = (here,from,Game1.ticks);
                blockedSince.Remove(bot.Id);
                m.Steps++;
                m.Failure = null;
                dirty = true;
            }
            else if (unchecked(Game1.ticks - last.Tick) >= 600)
            {
                if (leg is Passage failed)
                {
                    rejectedPassages[bot.Id].Add(failed);
                    Monitor.Log($"Mission passage unreachable: robot={bot.Id}, map={from}, exit={failed.Exit}, destination={failed.To}",LogLevel.Debug);
                    walkers.Remove(bot); progress.Remove(bot.Id); goals.Remove(bot.Id);
                    return;
                }
                walkers.Remove(bot);
                progress.Remove(bot.Id);
                Block(bot,"blocked");
                return;
            }
            goals[bot.Id] = target;
            return;
        }
        goals.Remove(bot.Id);
        progress.Remove(bot.Id);
        walkers.Remove(bot);
        if (leg is Passage edge)
        {
            if (m.Phase == MissionPhase.Returning && returnMapChanged.TryGetValue(bot.Id,out int changed))
            {
                if (!MissionNavigation.ReturnDestinationStable(Game1.ticks,changed)) return;
                returnMapChanged.Remove(bot.Id);
            }
            if (network.Access(edge,Game1.player) is string denial) { Block(bot,denial); return; }
            var nextMap = network.Maps[edge.To];
            if (!MissionTravel.Supported(nextMap)) { Block(bot,"region"); return; }
            var at = edge.Entrance;
            var destWalker = mapWalkers.For(edge.To);
            foreach (var land in new[] { at, new(at.X,at.Y+1), new(at.X,at.Y-1), new(at.X+1,at.Y), new(at.X-1,at.Y) })
            {
                if ((edge.To == activeId && land == player) ||
                    session!.Robots!.Any(b => b.Location == edge.To && ((b.X == land.X && b.Y == land.Y) || destWalker.Get(b.Id)?.Next == land)) ||
                    !CanWalk(nextMap,land)) continue;
                bot.Location = edge.To; bot.X = land.X; bot.Y = land.Y;
                legs.Remove(bot.Id);
                rejectedPassages.Remove(bot.Id);
                m.Failure = null;
                progress.Remove(bot.Id);
                blockedSince.Remove(bot.Id);
                dirty = true;
                return;
            }
            Block(bot,"blocked");
        }
        else if (m.Phase == MissionPhase.Returning)
        {
            returnMapChanged.Remove(bot.Id);
            if (purchase != null)
            {
                string details=string.Join(", ",purchase.Requested.Select(p=>
                    $"{purchase.Names.GetValueOrDefault(p.Key,p.Key)} {purchase.Bought.GetValueOrDefault(p.Key)}/{p.Value}"));
                Game1.addHUDMessage(new HUDMessage($"{T("shop.receipt")} {details} | {T("shop.spent")} {purchase.Spent}g"));
            }
            if (community != null)
                {
                    Game1.addHUDMessage(new HUDMessage($"{T("community.receipt")} {community.Lines.Count(line=>line.Donated>0)}/{community.Lines.Count}"));
                    foreach (var line in community.Lines.Where(line => line.Donated > 0))
                        Game1.addHUDMessage(new HUDMessage($"{line.Name} x{line.Donated}"));
                }
            bot.Mission = null;
            bot.Waiting = false;
            progress.Remove(bot.Id);
            blockedSince.Remove(bot.Id);
            Notice(bot,m.Gift is null ? "home" : m.Gift.Delivered ? "giftComplete" : "giftInterrupted");
            dirty = true;
        }
        else if (here.Distance(target) != 1 || !CanWalk(map,here)) Block(bot,"blocked");
        else if (m.Phase == MissionPhase.Outbound)
        {
            m.Phase = MissionPhase.Unloading;
            dirty = true;
        }
        else if (donation != null && center != null && ReferenceEquals(map,center))
        {
            if (!CommunityDonations.Settle(center,m,donation,RobotCargo.Open(bot))) { Block(bot,"doorWait"); return; }
            m.Phase = MissionPhase.Outbound;
            StartTravel(bot);
        }
        else if (purchase != null && shop != null)
        {
            if (!shop.Serving(map,target)) { Block(bot,"doorWait"); return; }
            var offers=shop.Stock();
            var cargo=RobotCargo.Open(bot);
            try
            {
                purchase.Settle(m.Phase,id=>offers.TryGetValue(id,out var line) ? (line.Price,int.MaxValue) : (0,0),
                    ()=>Game1.player.Money,(id,n)=>
                    {
                        var item=offers[id].Item.getOne();
                        item.Stack=Math.Min(n,item.maximumStackSize());
                        return RobotCargo.Move(new List<Item>{item},0,cargo,bot.Capacity,item.Stack);
                    },cost=>Game1.player.Money-=cost);
            }
            finally { m.Return(); StartTravel(bot); }
        }
        else if (m.Logistics is { } order && destination is not null)
        {
            var chest = ChestLogistics.Resolve(destination);
            if (chest is null) { m.Return(); StartTravel(bot); return; }
            if (chest.GetMutex().IsLocked()) { Block(bot,"blocked"); return; }
            var stock = chest.GetItemsForPlayer(destination.Owner);
            var pack = RobotCargo.Open(bot);
            RobotCargo.TransferOrder(m, order.Withdraw ? stock : pack, order.Withdraw ? pack : stock,
                order.Withdraw ? bot.Capacity : chest.GetActualCapacity());
            StartTravel(bot);
        }
        else if (m.Gift is { } delivery && recipient is not null)
        {
            var owner = Game1.player;
            var pack = RobotCargo.Open(bot);
            if (recipient.currentLocation != map || !GiftDeliveryMission.AtRecipient(from,here,MapId(recipient.currentLocation),
                new Tile(recipient.TilePoint.X,recipient.TilePoint.Y))) { Block(bot,"giftWait"); return; }
            if (delivery.Slot >= pack.Count || pack[delivery.Slot] is not Item item ||
                !GiftService.Accepts(owner,recipient,item)) { RecallGift(bot); return; }
            var shownGift = item.getOne();
            bool tea = GiftService.IsTea(item);
            if (!RobotCargo.GiveOne(m,pack,unit => GiftService.Deliver(owner,recipient,unit),
                () => tea ? GiftService.GiftHistory(owner,recipient.Name,item.ItemId) : owner.friendshipData[recipient.Name].GiftsToday)) { RecallGift(bot); return; }
            owner.completeQuest("25");
            gestures[bot.Id] = (animationTime,RobotGesture.Gift,shownGift);
            Notice(bot,"giftGiven");
        }
        else
        {
            int? requested = m.Shipment?.Count;
            int stacks = RobotCargo.Deposit(m,RobotCargo.Open(bot),((Farm)map).getShippingBin(Game1.player));
            if (stacks > 0 && ((Farm)map).getShippingBin(Game1.player).LastOrDefault() is Item sold)
                gestures[bot.Id] = (animationTime,RobotGesture.Sale,sold.getOne());
            Notice(bot, stacks == 0 ? "unchanged" : stacks < requested ? "partial" : "sent");
            dirty = true;
        }
    }
}
