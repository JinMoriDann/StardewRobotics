using System;
using System.Collections.Generic;

namespace StardewRobotics.Domain;

internal enum MissionPhase { Outbound, Unloading, Returning }

internal sealed record ChestDestination(Guid Id, long Owner, string Map, int X, int Y, string Name)
{
    public string ResolveName(string input) => string.IsNullOrWhiteSpace(input) ? Name : input.Trim();
}
internal sealed record ChestOrder(Guid DestinationId, bool Withdraw, Dictionary<string,int> Quantities);

internal class RobotMission
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid Robot { get; init; }
    public ChestOrder? Logistics { get; init; }
    public ShoppingOrder? Shopping { get; init; }
    public CommunityOrder? Community { get; init; }
    public string Kind => Community is not null ? "Community" : Shopping is not null ? "Shopping" : Logistics is not null ? (Logistics.Withdraw ? "Withdraw" : "Deposit") : Gift is null ? "SellInventory" : "GiftDelivery";
    public GiftDeliveryMission? Gift { get; init; }
    public string Destination { get; set; } = "Farm";
    public MissionPhase Phase { get; set; }
    public string? Failure { get; set; }
    public int Steps { get; set; }

    // Null represents a mission already dispatched by version 0.7.0.
    public Dictionary<int,string>? Shipment { get; set; }
    public bool Deposited { get; set; }
    public bool Valid(Guid owner) => Id != Guid.Empty && Robot == owner && Enum.IsDefined(typeof(MissionPhase), Phase)
        && (!Deposited || Phase == MissionPhase.Returning)
        && (Gift is null || (!string.IsNullOrWhiteSpace(Gift.Recipient) && Gift.Slot is >= 0 and < 36 &&
            Gift.Owner != 0 && Gift.Polls >= 0 && Shipment is not null &&
            (!Gift.Delivered || (Gift.Attempted && Phase == MissionPhase.Returning))));
    public void Return()
    {
        Phase = MissionPhase.Returning;
        Failure = null;
    }
}

internal sealed class SellInventoryMission : RobotMission { }

internal sealed class GiftDeliveryMission
{
    public long Owner { get; init; }
    public string Recipient { get; init; } = "";
    public int Slot { get; init; }
    public int Polls { get; set; }
    public bool Attempted { get; set; }
    public bool Delivered { get; set; }

    public static bool WaitingForAccess(string? reason) => reason is "giftWait" or "doorWait";

    public static bool AtRecipient(string robotMap,Tile robot,string? npcMap,Tile npc) =>
        robotMap == npcMap && robot.Distance(npc) == 1;

    public static bool WithinLimit(int today,int week,bool birthday,bool spouse,bool tea = false) =>
        tea || (today == 0 && (week < 2 || birthday || spouse));
}

internal readonly record struct Passage(string From, Tile Exit, string To, Tile Entrance);

internal static class MapRoute
{
    public static Passage? First(string from, string to, IEnumerable<Passage> edges)
    {
        var graph = new Dictionary<string,List<Passage>>();
        foreach (var edge in edges)
        {
            if (!graph.TryGetValue(edge.From, out var list)) graph[edge.From] = list = new();
            list.Add(edge);
        }
        var seen = new HashSet<string> { from };
        var queue = new Queue<(string Map, Passage? First)>();
        queue.Enqueue((from,null));
        while (queue.TryDequeue(out var node))
        {
            if (!graph.TryGetValue(node.Map, out var exits)) continue;
            foreach (var edge in exits)
            {
                if (!seen.Add(edge.To)) continue;
                var first = node.First ?? edge;
                if (edge.To == to) return first;
                queue.Enqueue((edge.To,first));
            }
        }
        return null;
    }
}
