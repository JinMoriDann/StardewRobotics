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
    private readonly MissionTravel network = new();
    private readonly Dictionary<string,FarmFollowers> remoteWalkers = new();
    private readonly Dictionary<Guid,Tile> goals = new();
    private readonly Dictionary<Guid,(Tile Tile,string? Map,int Tick)> progress = new();
    private readonly Dictionary<Guid,int> blockedSince = new();
    private int groupCursor;
    private bool refreshTravel = true;

    private void ClearMissions()
    {
        blockedSince.Clear();
        remoteWalkers.Clear();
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
        blockedSince.Remove(bot.Id);
        followers.Remove(bot);
        goals.Remove(bot.Id);
        progress.Remove(bot.Id);
        refreshTravel = true;
        dirty = true;
    }

    private void Block(FarmBot bot, string reason)
    {
        goals.Remove(bot.Id);
        var mission = bot.Mission!;
        if (!blockedSince.TryGetValue(bot.Id,out int since)) blockedSince[bot.Id] = Game1.ticks;
        else if (mission.Phase != MissionPhase.Returning && unchecked(Game1.ticks - since) >= (mission.Gift is null ? 600 : 3600))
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
        int budget = 64;
        for (int i = 0; i < groups.Length; i++)
        {
            var id = groups[(i + groupCursor) % groups.Length];
            bool here = id == activeId;
            GameLocation? map = here ? local : network.Maps.GetValueOrDefault(id);
            if (map?.map is null) continue;
            var fleet = here ? localFleet : robots.Where(b => b.Location == id).ToList();
            var walkers = here ? followers : Remote(id);
            dirty |= walkers.Update(fleet,player,Game1.currentGameTime.ElapsedGameTime.TotalSeconds,
                here ? speed : 4, t => CanWalk(map,t),goals,budget,here);
            budget -= walkers.LastExpansions;
        }
        groupCursor = (groupCursor + 1) % Math.Max(1,groups.Length);
    }

    private FarmFollowers Remote(string id)
    {
        if (!remoteWalkers.TryGetValue(id,out var walkers)) remoteWalkers[id] = walkers = new();
        return walkers;
    }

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
        var m = bot.Mission!;
        var from = bot.Location!;
        string to = m.Phase == MissionPhase.Returning ? activeId! : "Farm";
        NPC? recipient = null;
        if (m.Gift is { } gift)
        {
            dirty = true;
            gift.Polls++;
            if (m.Phase != MissionPhase.Returning)
            {
                if (gift.Attempted || gift.Polls >= 1080 || gift.Owner != Game1.player.UniqueMultiplayerID)
                { RecallGift(bot); return; }
                recipient = Game1.getCharacterFromName(gift.Recipient);
                if (recipient is null || recipient.IsInvisible || recipient.isSleeping.Value ||
                    !MissionTravel.Supported(recipient.currentLocation) || !recipient.currentLocation.characters.Contains(recipient))
                { Block(bot,"giftWait"); return; }
                var cargo = RobotCargo.Open(bot);
                if (gift.Slot >= cargo.Count || !GiftService.Available(Game1.player,recipient,cargo[gift.Slot])) { RecallGift(bot); return; }
                to = recipient.currentLocation.NameOrUniqueName;
            }
            else if (gift.Polls >= 2160)
            {
                goals.Remove(bot.Id);
                bot.Mission = null;
                bot.Waiting = true;
                progress.Remove(bot.Id);
                blockedSince.Remove(bot.Id);
                (from == activeId ? followers : Remote(from)).Remove(bot);
                Notice(bot,"giftParked");
                return;
            }
        }
        if (m.Destination != to) { m.Destination = to; dirty = true; }
        if (!network.Maps.TryGetValue(from,out var map) || !MissionTravel.Supported(map) ||
            !MissionTravel.Supported(network.Maps.GetValueOrDefault(to)))
        { Block(bot,"region"); return; }
        var here = new Tile(bot.X,bot.Y);
        var walkers = from == activeId ? followers : Remote(from);
        Passage? leg = null;
        Tile target;
        if (from != to)
        {
            leg = network.Route(from,to);
            if (leg is null) { Block(bot,"noRoute"); return; }
            target = leg.Value.Exit;
        }
        else if (m.Phase == MissionPhase.Returning) target = player;
        else if (recipient is not null) target = new Tile(recipient.TilePoint.X,recipient.TilePoint.Y);
        else if (MissionTravel.Bin(map,here) is Tile bin) target = bin;
        else { Block(bot,"noBin"); return; }

        if (here.Distance(target) > 1 || walkers.Get(bot.Id)?.Next is not null)
        {
            if (!progress.TryGetValue(bot.Id,out var last) || last.Tile != here || last.Map != from)
            {
                progress[bot.Id] = (here,from,Game1.ticks);
                blockedSince.Remove(bot.Id);
                m.Steps++;
                m.Failure = null;
                dirty = true;
            }
            else if (unchecked(Game1.ticks - last.Tick) >= 600) Block(bot,"blocked");
            goals[bot.Id] = target;
            return;
        }
        goals.Remove(bot.Id);
        walkers.Remove(bot);
        if (leg is Passage edge)
        {
            var nextMap = network.Maps[edge.To];
            if (!MissionTravel.Supported(nextMap)) { Block(bot,"region"); return; }
            var at = edge.Entrance;
            var destWalker = edge.To == activeId ? followers : Remote(edge.To);
            foreach (var land in new[] { at, new(at.X,at.Y+1), new(at.X,at.Y-1), new(at.X+1,at.Y), new(at.X-1,at.Y) })
            {
                if ((edge.To == activeId && land == player) ||
                    session!.Robots!.Any(b => b.Location == edge.To && ((b.X == land.X && b.Y == land.Y) || destWalker.Get(b.Id)?.Next == land)) ||
                    !CanWalk(nextMap,land)) continue;
                bot.Location = edge.To; bot.X = land.X; bot.Y = land.Y;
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
        else if (m.Gift is { } delivery && recipient is not null)
        {
            var owner = Game1.player;
            var pack = RobotCargo.Open(bot);
            if (recipient.currentLocation != map || !GiftDeliveryMission.AtRecipient(from,here,recipient.currentLocation.NameOrUniqueName,
                new Tile(recipient.TilePoint.X,recipient.TilePoint.Y)) || delivery.Slot >= pack.Count || pack[delivery.Slot] is not Item item ||
                !GiftService.Accepts(owner,recipient,item)) { RecallGift(bot); return; }
            bool tea = GiftService.IsTea(item);
            if (!RobotCargo.GiveOne(m,pack,unit => recipient.receiveGift(unit,owner,!tea,1f,false),
                () => tea ? GiftService.GiftHistory(owner,recipient.Name,item.ItemId) : owner.friendshipData[recipient.Name].GiftsToday)) { RecallGift(bot); return; }
            owner.completeQuest("25");
            Notice(bot,"giftGiven");
        }
        else
        {
            int? requested = m.Shipment?.Count;
            int stacks = RobotCargo.Deposit(m,RobotCargo.Open(bot),((Farm)map).getShippingBin(Game1.player));
            Notice(bot, stacks == 0 ? "unchanged" : stacks < requested ? "partial" : "sent");
            dirty = true;
        }
    }
}
