using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;
using StardewValley;
using StardewRobotics.Domain;

namespace StardewRobotics;

internal static class RobotCargo
{
    internal static void TransferOrder(RobotMission mission, IList<Item> source, IList<Item> target, int capacity)
    {
        if (mission.Phase != MissionPhase.Unloading || mission.Logistics is not { } order) return;
        for (int slot = 0; slot < source.Count; slot++)
        {
            if (source[slot] is not Item item) continue;
            string key = RobotCargo.StackKey(item);
            if (!order.Quantities.TryGetValue(key,out int requested) || requested <= 0) continue;
            order.Quantities[key] -= RobotCargo.Move(source,slot,target,capacity,requested);
        }
        mission.Return();
    }

    private static readonly Dictionary<Type, XmlSerializer> serializers = new();

    private static XmlSerializer Serializer(Item item)
    {
        var type = item.GetType();
        if (!serializers.TryGetValue(type, out var serializer))
            serializers[type] = serializer = new XmlSerializer(type);
        return serializer;
    }

    public static string Key(Guid id) => $"CaioPariz.StardewRobotics/{id:D}";

    // Do not create an empty replacement to answer the removal guard.
    public static bool HasItems(FarmerTeam team, Guid id) =>
        team.globalInventories.TryGetValue(Key(id), out var inventory)
        && inventory.Any(item => item is not null);

    public static bool TryRemove(FarmerTeam team, RobotSave save, Guid id)
    {
        if (save.Robots!.Any(b => b.Id == id && b.Mission is not null) || HasItems(team,id) || RobotHat.Occupied(team,id) || !save.Remove(id)) return false;
        team.globalInventories.Remove(Key(id));
        team.globalInventories.Remove(RobotHat.Key(id));
        return true;
    }

    public static IList<Item> Open(FarmBot bot) =>
        Game1.player.team.GetOrCreateGlobalInventory(Key(bot.Id));

    public static bool Eligible(Item? item) => item is StardewValley.Object obj
        && item is not StardewValley.Objects.Trinkets.Trinket && !item.specialItem && !item.isLostItem && !obj.questItem.Value && string.IsNullOrEmpty(obj.orderData.Value) && string.IsNullOrEmpty(obj.questId.Value)
        && item.Stack > 0 && item.canBeShipped();

    public static long EligibleCount(IList<Item> cargo) => cargo.Where(Eligible).Sum(i => (long)i.Stack);

    private const string Tag = "CaioPariz.StardewRobotics/Shipment";

    private static string Token(RobotMission m, int slot) => $"{m.Id:N}/{slot}";

    public static string Signature(Item item)
    {
        using var stream = new System.IO.MemoryStream();
        Serializer(item).Serialize(stream,item);
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream.ToArray()));
    }

    public static SellInventoryMission Reserve(Guid owner, IList<Item> cargo, IReadOnlyDictionary<int,string> selected)
    {
        var m = new SellInventoryMission { Robot = owner, Shipment = new() };
        Bind(m,cargo,selected,Eligible);
        return m;
    }

    public static RobotMission ReserveGift(Guid robot,GiftDeliveryMission gift,IList<Item> cargo,string signature)
    {
        var m = new RobotMission { Robot = robot, Gift = gift, Shipment = new(), Destination = gift.Recipient };
        Bind(m,cargo,new Dictionary<int,string> { [gift.Slot] = signature },GiftService.ItemAllowed);
        return m;
    }

    public static RobotMission ReserveCommunity(Guid robot,CommunityOrder order,IList<Item> cargo,IReadOnlyDictionary<int,string> selected)
    {
        var mission = new RobotMission { Robot = robot, Community = order, Shipment = new() };
        Bind(mission,cargo,selected,item=>item is StardewValley.Object);
        return mission;
    }

    public static bool ConsumeCommunity(RobotMission mission,IList<Item> cargo,CommunityLine line)
    {
        int slot = line.Slot;
        if (slot < 0 || slot >= cargo.Count || cargo[slot] is not { } item) return false;
        if (mission.Phase != MissionPhase.Unloading || line.Processed ||
            !CommunityOrder.HasQuantity(item.Stack,line.Quantity) ||
            mission.Shipment is null || !mission.Shipment.TryGetValue(slot,out var signature) ||
            !item.modData.TryGetValue(Tag,out var token) || token != Token(mission,slot) || Signature(item)!=signature)
            return false;
        item.modData.Remove(Tag);
        if (item.Stack == line.Quantity) cargo[slot] = null!;
        else item.Stack -= line.Quantity;
        return true;
    }

    private static void Bind(RobotMission m,IList<Item> cargo,IReadOnlyDictionary<int,string> selected,Func<Item?,bool> eligible)
    {
        if (selected.Count == 0 || selected.Any(p => p.Key < 0 || p.Key >= cargo.Count ||
            !eligible(cargo[p.Key]) || cargo[p.Key].modData.ContainsKey(Tag) || Signature(cargo[p.Key]) != p.Value))
            throw new InvalidOperationException("Shipment selection changed.");
        try
        {
            foreach (int slot in selected.Keys)
            {
                var item = cargo[slot];
                item.modData[Tag] = Token(m,slot);
                m.Shipment!.Add(slot,Signature(item));
            }
        }
        catch { Release(m,cargo); throw; }
    }

    public static bool GiveOne(RobotMission m,IList<Item> cargo,Action<StardewValley.Object> give,Func<int> receiptCount)
    {
        if (m.Gift is not { Attempted:false } g || m.Phase != MissionPhase.Unloading) return false;
        int i = g.Slot;
        if (i < 0 || i >= cargo.Count || cargo[i] is not StardewValley.Object item ||
            !GiftService.ItemAllowed(item) || m.Shipment is null || !m.Shipment.TryGetValue(i,out var signature) ||
            !item.modData.TryGetValue(Tag,out var token) || token != Token(m,i) || Signature(item) != signature) return false;
        var unit = (StardewValley.Object)item.getOne();
        unit.Stack = 1;
        unit.modData.Remove(Tag);
        int before = receiptCount();
        g.Attempted = true;
        bool completed = false;
        try
        {
            give(unit);
            completed = true;
        }
        finally
        {
            // If another mod throws mid-call, retain the unit and never repeat this attempt.
            if (completed && receiptCount() > before)
            {
                g.Delivered = true;
                item.modData.Remove(Tag);
                if (item.Stack == 1) cargo[i] = null!;
                else item.Stack--;
            }
            Release(m,cargo);
            m.Return();
        }
        return g.Delivered;
    }

    public static void Release(RobotMission m, IList<Item> cargo)
    {
        if (m.Shipment is null) return;
        string prefix = $"{m.Id:N}/";
        foreach (var item in cargo)
            if (item is not null && item.modData.TryGetValue(Tag,out var token) && token.StartsWith(prefix,StringComparison.Ordinal))
                item.modData.Remove(Tag);
    }

    public static bool ReservedSlot(RobotMission m, int slot, Item? item) =>
        Eligible(item) && (m.Shipment is null || (m.Shipment.ContainsKey(slot) &&
            item!.modData.TryGetValue(Tag,out string? token) && token == Token(m,slot)));

    public static int Deposit(RobotMission mission, IList<Item> cargo, IList<Item> bin)
    {
        if (mission.Gift is not null || mission.Phase != MissionPhase.Unloading || mission.Deposited) return 0;
        int stacks = 0;
        for (int i = 0; i < cargo.Count; i++)
        {
            var item = cargo[i];
            if (!Eligible(item)) continue;
            if (mission.Shipment is { } picks)
            {
                if (!picks.TryGetValue(i,out var signature) || !item.modData.TryGetValue(Tag,out var token)
                    || token != Token(mission,i) || Signature(item) != signature) continue;
                item.modData.Remove(Tag);
            }
            int insertion = bin.Count;
            try
            {
                bin.Add(item);
                cargo[i] = null!;
                mission.Shipment?.Remove(i);
                stacks++;
            }
            catch
            {
                if (bin.Count > insertion && ReferenceEquals(bin[insertion],item)) bin.RemoveAt(insertion);
                if (mission.Shipment is not null) item.modData[Tag] = Token(mission,i);
                if (cargo[i] is null) cargo[i] = item;
                throw;
            }
        }
        Release(mission,cargo);
        mission.Deposited = true;
        mission.Return();
        return stacks;
    }

    // Some native item types have persisted properties beyond those checked by canStackWith.
    // Compare the save representation with only the root stack count normalized.
    private static XElement StackData(Item item)
    {
        var doc = new XDocument();
        using (var writer = doc.CreateWriter()) Serializer(item).Serialize(writer, item);
        var root = doc.Root!;
        foreach (var element in root.Elements().Where(e => string.Equals(e.Name.LocalName, "Stack", StringComparison.OrdinalIgnoreCase)))
            element.Value = "1";
        return root;
    }

    // The original item stays in its source slot until a destination has accepted it.
    public static string StackKey(Item item) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(StackData(item).ToString(SaveOptions.DisableFormatting))));

    public static bool Compatible(Item a, Item b) => a.canStackWith(b) && XNode.DeepEquals(StackData(a), StackData(b));

    public static int Move(IList<Item> source, int slot, IList<Item> target, int capacity, int requested)
    {
        if (ReferenceEquals(source, target) || slot < 0 || slot >= source.Count || source[slot] is not Item item)
            return 0;
        int amount = Math.Min(item.Stack, requested);
        if (amount <= 0) return 0;
        int remaining = amount;
        var merges = new List<(Item Stack, int Before, int Add)>();
        int empty = -1;
        XElement? sourceData = null;
        for (int i = 0; i < capacity && remaining > 0; i++)
        {
            var existing = i < target.Count ? target[i] : null;
            if (existing is null)
            {
                if (empty < 0) empty = i;
                continue;
            }
            if (ReferenceEquals(existing, item) || !existing.canStackWith(item)) continue;
            int add = Math.Min(remaining, existing.maximumStackSize() - existing.Stack);
            if (add <= 0 || !XNode.DeepEquals(sourceData ??= StackData(item), StackData(existing))) continue;
            merges.Add((existing, existing.Stack, add));
            remaining -= add;
        }
        int toEmpty = empty < 0 ? 0 : Math.Min(remaining, Math.Max(1, item.maximumStackSize()));
        int moved = amount - remaining + toEmpty;
        if (moved == 0) return 0;
        int original = item.Stack;
        Item? insert = null;
        if (toEmpty > 0)
        {
            if (moved == original) insert = item;
            else
            {
                using var reader = (sourceData ?? StackData(item)).CreateReader();
                insert = (Item?)Serializer(item).Deserialize(reader)
                    ?? throw new InvalidOperationException("Missing item after deserialization.");
            }
            // Allocate the destination before changing either stack.
            while (target.Count <= empty) target.Add(null!);
        }
        try
        {
            foreach (var merge in merges) merge.Stack.Stack = merge.Before + merge.Add;
            if (moved == original) source[slot] = null!;
            else item.Stack = original - moved;
            if (insert is not null)
            {
                insert.Stack = toEmpty;
                target[empty] = insert;
            }
            return moved;
        }
        catch
        {
            if (insert is not null && ReferenceEquals(target[empty], insert)) target[empty] = null!;
            foreach (var merge in merges) merge.Stack.Stack = merge.Before;
            item.Stack = original;
            source[slot] = item;
            throw;
        }
    }
}
