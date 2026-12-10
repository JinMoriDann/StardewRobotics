using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Xml.Serialization;
using Newtonsoft.Json;
using StardewRobotics;
using StardewRobotics.Domain;
using StardewValley;
using StardewValley.Inventories;
using SObject = StardewValley.Object;

internal static class CargoChecks
{
    private sealed class RejectSecondStack : Collection<Item>
    {
        protected override void InsertItem(int index,Item item)
        {
            if (index == 1) throw new InvalidOperationException("destination unavailable");
            base.InsertItem(index,item);
        }
    }

    private sealed class Unserializable : SObject { }

    public static void Run(Action<bool,string> check)
    {
        var closed = WorkshopBuilding.Create(false, "", "", "aged", "interior", "discover");
        var open = WorkshopBuilding.Create(true, "", "", "restored", "interior", "discover");
        check(closed.ActionTiles.Count == 2 && closed.ActionTiles.All(t => t.Action == "discover")
            && closed.ActionTiles.Select(t => t.Tile.X).OrderBy(x => x).SequenceEqual(new[]{0,1})
            && closed.ActionTiles.All(t => t.Tile.Y == 1), "both abandoned facade tiles discover");
        check(open.Texture != closed.Texture && open.Size == closed.Size && open.HumanDoor.X == 1
            && open.HumanDoor.Y == 1 && open.IndoorMap == "interior" && closed.IndoorMap == null, "restoration changes sprite and unlocks native door in place");
        var map = WorkshopInterior.CreateWorkshopMap();
        check(map.Properties["Warp"].ToString() == "5 9 Farm 0 0"
            && map.GetLayer("Buildings").Tiles[5,9] == null, "restored interior has accessible native exit");
        var a = RobotSave.Empty();
        var bot = a.Spawn("Lata", 5,5,0,(_,_) => true)!;
        check(bot.Capacity == 36 && !bot.Waiting, "36 slots and follow by default");
        bot.Waiting = true;
        var restored = JsonConvert.DeserializeObject<RobotSave>(JsonConvert.SerializeObject(a))!;
        var parked = restored.Robots!.Single();
        var fleet = new FarmFollowers();
        fleet.Update(restored.Robots!, new Tile(15,15), .05, 4, _=>true);
        var arrival = new MapArrival();
        arrival.Begin(restored.Robots!);
        check(parked.Waiting && fleet.LastExpansions == 0 && !arrival.Pending && parked.Location == "Farm", "wait survives save, movement and warp");
        parked.Waiting = false;
        arrival.Begin(restored.Robots!);
        check(arrival.Pending, "re-enabled follow joins next warp");

        // FarmerTeam's normal constructor loads icon textures. Initialize only the
        // native inventory dictionary needed by GetOrCreateGlobalInventory in this headless test.
        static FarmerTeam Team()
        {
            var team = (FarmerTeam)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(FarmerTeam));
            var field = typeof(FarmerTeam).GetField("globalInventories")!;
            field.SetValue(team, Activator.CreateInstance(field.FieldType));
            return team;
        }
        var teamA = Team();
        var teamB = Team();
        ItemRegistry.AddTypeDefinition(new StardewValley.ItemTypeDefinitions.ObjectDataDefinition());
        Game1.objectData = new Dictionary<string, StardewValley.GameData.Objects.ObjectData>
        {
            ["388"] = new() { Name = "Wood", Type = "Basic", Category = -16 }
        };
        var storage = teamA.GetOrCreateGlobalInventory(RobotCargo.Key(bot.Id));
        var pack = new Inventory();
        SObject Item(int count, string tag = "A")
        {
            var item = new SObject { ItemId = "388", Name = "Wood", Type = "Basic", Quality = 2, Stack = count };
            item.modData["sample/tag"] = tag;
            return item;
        }
        {
            var chest = new Inventory { Item(7), Item(3,"B") };
            var first = new Inventory { Item(998) };
            var destination = new ChestDestination(Guid.NewGuid(),12,"Farm",8,4,"Wood");
            var save = RobotSave.Empty();
            save.Chests.Add(destination);
            var key = RobotCargo.StackKey(chest[0]);
            RobotMission Order() => new() { Logistics = new(destination.Id,true,new() { [key] = 9 }) };
            var mission = Order();
            RobotCargo.TransferOrder(mission,chest,first,1);
            check(chest[0].Stack == 7, "outbound logistics cannot transfer");
            mission.Phase = MissionPhase.Unloading;
            RobotCargo.TransferOrder(mission,chest,first,1);
            check(first[0].Stack == 999 && chest[0].Stack == 6, "logistics respects capacity");
            var second = new Inventory();
            var competing = Order();
            competing.Phase = MissionPhase.Unloading;
            RobotCargo.TransferOrder(competing,chest,second,36);
            check(second.Single().Stack == 6 && chest[0] is null && chest[1].Stack == 3, "second robot revalidates remaining matching stock");
            var reloadedOrder = JsonConvert.DeserializeObject<RobotMission>(JsonConvert.SerializeObject(competing))!;
            chest[0] = Item(2);
            RobotCargo.TransferOrder(reloadedOrder,chest,second,36);
            check(chest[0].Stack == 2 && second.Single().Stack == 6 && reloadedOrder.Logistics!.Quantities[key] == 3, "reloaded completed order cannot replay");
            check(JsonConvert.DeserializeObject<RobotSave>(JsonConvert.SerializeObject(save))!.Chests.Single() == destination, "named owner destination survives save");
        }
        var wood = Item(10);
        pack.Add(wood);
        check(RobotCargo.Move(pack,0,storage,36,10) == 10 && ReferenceEquals(storage[0],wood) && pack[0] is null, "deposit keeps native item identity");
        check(teamB.GetOrCreateGlobalInventory(RobotCargo.Key(bot.Id)).Count == 0
            && teamA.GetOrCreateGlobalInventory(RobotCargo.Key(Guid.NewGuid())).Count == 0, "native cargo isolated per save and GUID");
        check(RobotCargo.Move(storage,0,pack,12,1) == 1 && wood.Stack == 9
            && pack[0].Quality == 2 && pack[0].modData["sample/tag"] == "A", "partial withdrawal retains quality and modData");
        check(RobotCargo.Move(pack,0,storage,36,1) == 1 && wood.Stack == 10 && pack[0] is null, "compatible stacks merge without duplication");
        pack[0] = Item(8,"B");
        RobotCargo.Move(pack,0,storage,36,8);
        check(storage.Count == 2 && wood.Stack == 10 && storage[1].modData["sample/tag"] == "B", "different metadata stays separate");
        while (storage.Count < 36) storage.Add(Item(999,"full"));
        pack[0] = Item(5,"extra");
        check(RobotCargo.Move(pack,0,storage,36,5) == 0 && pack[0].Stack == 5 && storage.Count == 36, "full inventory leaves source unchanged");
        wood.Stack = 997;
        pack[0] = Item(8);
        check(RobotCargo.Move(pack,0,storage,36,8) == 2 && wood.Stack == 999 && pack[0].Stack == 6, "full inventory accepts only available stack space");
        // The save's globalInventories entries persist native Item arrays.
        var serializer = new XmlSerializer(typeof(Item[]));
        using var stream = new MemoryStream();
        serializer.Serialize(stream, storage.ToArray());
        stream.Position = 0;
        var items = (Item[])serializer.Deserialize(stream)!;
        check(items.Length == 36 && items[0].Stack == 999 && items[0].Quality == 2
            && items[1].modData["sample/tag"] == "B", "native save item array XML round trip");
        check(!RobotCargo.TryRemove(teamA, a, bot.Id) && a.Robots!.Contains(bot) && storage[0].Stack == 999,
            "occupied robot cannot be removed by the shared command handler");
        var blocked = new ReadOnlyCollection<Item>(new List<Item> { Item(998), null! });
        var before = pack[0];
        try { RobotCargo.Move(pack,0,blocked,2,6); }
        catch (NotSupportedException) { /* the second slot rejected the insert */ }
        check(ReferenceEquals(before,pack[0]) && pack[0].Stack == 6 && blocked[0].Stack == 998 && blocked[1] is null,
            "failed insertion restores original stack and staged merge");
        var tools = new Inventory { new StardewValley.Tools.Axe() };
        var axe = tools[0];
        axe.modData["owner"] = "Lata";
        var secondCargo = new Inventory();
        RobotCargo.Move(tools,0,secondCargo,36,1);
        check(ReferenceEquals(secondCargo[0],axe) && tools[0] is null, "non-stackable tool moves by identity");
        var special = Item(3);
        special.orderData.Value = "order-123";
        pack[0] = special;
        var orderCargo = new Inventory { Item(1) };
        RobotCargo.Move(pack,0,orderCargo,36,1);
        check(orderCargo.Count == 2 && ((SObject)orderCargo[1]).orderData.Value == "order-123"
            && special.Stack == 2, "distinct native properties survive partial transfer");
        var unsupported = new Inventory { new Unserializable { ItemId = "388", Stack = 3 } };
        var untouched = new Inventory();
        bool rejected = false;
        try { RobotCargo.Move(unsupported,0,untouched,36,1); }
        catch (InvalidOperationException) { rejected = true; }
        check(rejected && unsupported[0].Stack == 3 && untouched.Count == 0, "serialization failure preserves source and propagates error");
        var old = JsonConvert.DeserializeObject<RobotSave>(@"{""Schema"":2,""Robots"":[]}")!.Upgrade();
        check(old.IsValid() && old.Schema == 3, "0.4.0 data upgrades to the cargo-aware schema");
        var sale = new SellInventoryMission { Robot = bot.Id, Phase = MissionPhase.Unloading };
        var crop = Item(7);
        crop.Type = "Basic";
        var quest = Item(2);
        quest.questItem.Value = true;
        var cargo = new Inventory { crop, axe, quest, special };
        var bin = new Inventory();
        check(RobotCargo.EligibleCount(cargo) == 7, "preview counts units and excludes tools, quest and order items");
        var keepsake = Item(1);
        keepsake.specialItem = true;
        check(!RobotCargo.Eligible(keepsake) && !RobotCargo.Eligible(new StardewValley.Objects.Trinkets.Trinket()),
            "special items and equipped trinket types stay in cargo");
        var separate = RobotSave.Empty().Spawn("Outro",4,4,0,(_,_)=>true)!;
        separate.Mission = new SellInventoryMission { Robot = separate.Id };
        foreach (MissionPhase phase in Enum.GetValues<MissionPhase>())
        {
            bot.Mission = new SellInventoryMission { Robot = bot.Id, Phase = phase, Steps = 9, Failure = "blocked" };
            var resume = JsonConvert.DeserializeObject<RobotSave>(JsonConvert.SerializeObject(a))!;
            var restoredMission = resume.Robots!.Single().Mission!;
            check(resume.IsValid() && restoredMission.Id == bot.Mission.Id && restoredMission.Phase == phase &&
                restoredMission.Failure == "blocked" && restoredMission.Steps == 9 &&
                separate.Mission.Id != restoredMission.Id && separate.Mission.Phase == MissionPhase.Outbound,
                "isolated mission checkpoint: " + phase);
        }
        var selected = Item(3);
        var untouchedStack = Item(4);
        var chosenCargo = new Inventory { selected,untouchedStack };
        var chosenBin = new Inventory();
        var chosen = RobotCargo.Reserve(bot.Id,chosenCargo,new Dictionary<int,string> { [0] = RobotCargo.Signature(selected) });
        chosen = JsonConvert.DeserializeObject<SellInventoryMission>(JsonConvert.SerializeObject(chosen))!;
        using var shipmentSave = new MemoryStream();
        serializer.Serialize(shipmentSave,chosenCargo.ToArray());
        shipmentSave.Position = 0;
        var cargoAfterLoad = ((Item[])serializer.Deserialize(shipmentSave)!).ToList();
        chosen.Phase = MissionPhase.Unloading;
        check(RobotCargo.Deposit(chosen,cargoAfterLoad,chosenBin) == 1 && chosenBin.Single().Stack == 3 &&
            cargoAfterLoad[1].Stack == 4 && chosenBin[0].modData.Count() == 1 && chosenBin[0].modData["sample/tag"] == "A",
            "selected stack and metadata survive native save; other stack and item data preserved");
        check(RobotCargo.Deposit(chosen,cargoAfterLoad,chosenBin) == 0 && chosenBin.Count == 1,"replayed selective shipment is inert");
        RobotCargo.Release(chosen,chosenCargo);
        foreach (string change in new[] {"identical replacement","quantity","metadata","swap"})
        {
            var originals = new Inventory {Item(3),Item(3)};
            var shipment = RobotCargo.Reserve(bot.Id,originals,new Dictionary<int,string> { [0]=RobotCargo.Signature(originals[0]) });
            shipment.Phase = MissionPhase.Unloading;
            if (change == "identical replacement") originals[0] = Item(3);
            if (change == "quantity") originals[0].Stack++;
            if (change == "metadata") originals[0].modData["sample/tag"] = "changed";
            if (change == "swap") (originals[0],originals[1]) = (originals[1],originals[0]);
            check(RobotCargo.Deposit(shipment,originals,chosenBin) == 0 && chosenBin.Count == 1 &&
                originals.All(item=>item is not null && item.modData.Count()==1),"changed cargo stays aboard: "+change);
        }
        var retryCargo = new Inventory {Item(2),Item(3)};
        var retryMission = RobotCargo.Reserve(bot.Id,retryCargo,new Dictionary<int,string>
            { [0] = RobotCargo.Signature(retryCargo[0]), [1] = RobotCargo.Signature(retryCargo[1]) });
        retryMission.Phase = MissionPhase.Unloading;
        var retryBin = new RejectSecondStack();
        try { RobotCargo.Deposit(retryMission,retryCargo,retryBin); } catch (InvalidOperationException) { }
        check(retryBin.Count == 1 && retryCargo[0] is null && retryCargo[1].Stack == 3 &&
            retryMission.Shipment!.Keys.SequenceEqual(new[] {1}), "only undelivered selections survive a partial failure");
        var recoveredBin = retryBin.ToList();
        check(RobotCargo.Deposit(retryMission,retryCargo,recoveredBin) == 1 && recoveredBin.Sum(i=>i.Stack)==5,
            "retry delivers remaining selection once");
        var cancelledPick = RobotCargo.Reserve(bot.Id,chosenCargo,new Dictionary<int,string> { [1]=RobotCargo.Signature(untouchedStack) });
        RobotCargo.Release(cancelledPick,chosenCargo);
        check(untouchedStack.modData.Count()==1 && untouchedStack.Stack==4,"cancel releases reservation without affecting cargo");
        var reject = new ReadOnlyCollection<Item>(new List<Item>());
        try { RobotCargo.Deposit(sale,cargo,reject); } catch (NotSupportedException) { }
        check(!sale.Deposited && cargo[0] == crop && reject.Count == 0, "rejected shipment keeps source and mission retryable");
        RobotCargo.Deposit(sale,cargo,bin);
        check(bin.Count == 1 && ReferenceEquals(bin[0],crop) && crop.Stack == 7 && crop.Quality == 2
            && crop.modData["sample/tag"] == "A" && cargo[0] is null && cargo[1] == axe && cargo[2] == quest,
            "native shipment moves exact item and leaves protected cargo");
        bot.Mission = sale;
        var savedMission = JsonConvert.DeserializeObject<RobotSave>(JsonConvert.SerializeObject(a))!.Robots!.Single().Mission!;
        cargo[0] = Item(5);
        RobotCargo.Deposit(savedMission,cargo,bin);
        check(savedMission.Deposited && savedMission.Id == sale.Id && savedMission.Robot == bot.Id &&
            bin.Count == 1 && cargo[0].Stack == 5, "restored deposited mission cannot ship again");
        var cancelled = new SellInventoryMission { Robot = bot.Id };
        cancelled.Return();
        RobotCargo.Deposit(cancelled,cargo,bin);
        check(!cancelled.Deposited && bin.Count == 1 && cargo[0].Stack == 5, "cancel returns without shipping");
        storage.Clear();
        check(!RobotCargo.TryRemove(teamA,a,bot.Id), "empty robot on return mission protected");
        bot.Mission = null;
        var gamePath = System.Reflection.CustomAttributeExtensions.GetCustomAttributes<System.Reflection.AssemblyMetadataAttribute>(
            typeof(CargoChecks).Assembly).Single(attribute => attribute.Key == "GamePath").Value!;
        Game1.content = new LocalizedContentManager(new Microsoft.Xna.Framework.GameServiceContainer(),Path.Combine(gamePath,"Content"));
        Game1.objectData = DataLoader.Objects(Game1.content);
        Game1.NPCGiftTastes = DataLoader.NpcGiftTastes(Game1.content);
        GiftChecks.Run(check);
        CollectionChecks.Run(check);
        var leah = new NPC { Name = "Leah" };
        var salad = ItemRegistry.Create<SObject>("(O)196",1,2);
        check(leah.getGiftTasteForThisItem(salad)==0,"native social data classifies the quality-bearing test gift for Leah");
        check(GiftDeliveryMission.WithinLimit(1,2,false,false,true),"Stardrop Tea exception preserves ordinary quota");
        var friendship = new Friendship { GiftsThisWeek=2 };
        bool CanGive(bool birthday=false,bool spouse=false) => GiftDeliveryMission.WithinLimit(friendship.GiftsToday,friendship.GiftsThisWeek,birthday,spouse);
        check(!CanGive() && CanGive(true) && CanGive(false,true),"birthday and spouse bypass weekly limit");
        friendship.GiftsToday = 1;
        check(!CanGive(true,true),"daily limit applies even on birthdays");
        friendship.GiftsToday = friendship.GiftsThisWeek = 0;
        var giftPack = new Inventory {Item(3)};
        var giftMission = RobotCargo.ReserveGift(bot.Id,new GiftDeliveryMission { Recipient="Leah",Owner=42,Slot=0 },
            giftPack,RobotCargo.Signature(giftPack[0]));
        giftMission = JsonConvert.DeserializeObject<RobotMission>(JsonConvert.SerializeObject(giftMission))!;
        giftMission.Phase = MissionPhase.Unloading;
        check(giftMission.Valid(bot.Id) && giftMission.Gift!.Recipient=="Leah" && RobotCargo.Deposit(giftMission,giftPack,bin)==0,
            "gift checkpoint restores owner/recipient and cannot enter shipping");
        int callbacks = 0;
        void AcceptGift(SObject unit)
        {
            if (unit.Stack!=1 || unit.Quality!=2 || unit.modData["sample/tag"]!="A") throw new Exception("invalid gift unit");
            callbacks++;
            friendship.GiftsToday++;
        }
        check(RobotCargo.GiveOne(giftMission,giftPack,AcceptGift,()=>friendship.GiftsToday) && giftPack[0].Stack==2 &&
            !CanGive() && !RobotCargo.GiveOne(giftMission,giftPack,AcceptGift,()=>friendship.GiftsToday) && callbacks==1,
            "accepted gift consumes one, closes daily eligibility for another robot and cannot repeat");
        var recall = RobotCargo.ReserveGift(bot.Id,new GiftDeliveryMission {Owner=42,Slot=0,Recipient="Leah"},
            giftPack,RobotCargo.Signature(giftPack[0]));
        RobotCargo.Release(recall,giftPack);
        recall.Return();
        check(!RobotCargo.GiveOne(recall,giftPack,AcceptGift,()=>friendship.GiftsToday) && giftPack[0].Stack==2,"cancel keeps gift intact");
        var changed = RobotCargo.ReserveGift(bot.Id,new GiftDeliveryMission {Owner=42,Slot=0,Recipient="Leah"},
            giftPack,RobotCargo.Signature(giftPack[0]));
        changed.Phase = MissionPhase.Unloading;
        giftPack[0] = Item(5);
        check(!RobotCargo.GiveOne(changed,giftPack,AcceptGift,()=>friendship.GiftsToday) && giftPack[0].Stack==5 && callbacks==1,
            "replacement stack cannot be delivered");
        var uncertain = RobotCargo.ReserveGift(bot.Id,new GiftDeliveryMission {Owner=42,Slot=0,Recipient="Leah"},
            giftPack,RobotCargo.Signature(giftPack[0]));
        uncertain.Phase = MissionPhase.Unloading;
        try { RobotCargo.GiveOne(uncertain,giftPack,unit=>{callbacks++; throw new InvalidOperationException();},()=>0); }
        catch (InvalidOperationException) { }
        check(giftPack[0].Stack==5 && !uncertain.Gift!.Delivered && uncertain.Gift.Attempted &&
            !RobotCargo.GiveOne(uncertain,giftPack,AcceptGift,()=>0),"failed external callback preserves the item and cannot be replayed");
        var here = new Tile(2,2);
        check(GiftDeliveryMission.WaitingForAccess("doorWait") && GiftDeliveryMission.WaitingForAccess("giftWait") &&
            !GiftDeliveryMission.WaitingForAccess("noRoute"), "gift access waits preserve reservation");
        check(!GiftDeliveryMission.AtRecipient("Town",here,"Forest",new Tile(3,2)) &&
            !GiftDeliveryMission.AtRecipient("Town",here,"Town",new Tile(4,2)) &&
            GiftDeliveryMission.AtRecipient("Town",here,"Town",new Tile(3,2)),
            "NPC movement or warp invalidates physical handoff until adjacent on same map");
        var firstHat = new StardewValley.Objects.Hat { ItemId = "0", Stack = 1 };
        var secondHat = new StardewValley.Objects.Hat { ItemId = "1", Stack = 1 };
        secondHat.modData["cosmetic/test"] = "kept";
        var wardrobe = new Inventory {firstHat,secondHat,axe};
        check(RobotHat.Get(teamA,bot.Id) is null && !RobotHat.Exchange(teamA,bot.Id,wardrobe,3,2),
            "legacy robot has no hat and rejects tool");
        check(RobotHat.Exchange(teamA,bot.Id,wardrobe,3,0) && wardrobe[0] is null &&
            ReferenceEquals(RobotHat.Get(teamA,bot.Id),firstHat) && storage.Count == 0, "equip real hat separately from cargo");
        wardrobe[0] = Item(2);
        check(RobotHat.Exchange(teamA,bot.Id,wardrobe,3,1) && ReferenceEquals(wardrobe[1],firstHat) &&
            ReferenceEquals(RobotHat.Get(teamA,bot.Id),secondHat), "swap in full backpack returns original hat");
        check(!RobotHat.Exchange(teamA,bot.Id,wardrobe,3,-1) && ReferenceEquals(RobotHat.Get(teamA,bot.Id),secondHat) &&
            !RobotCargo.TryRemove(teamA,a,bot.Id), "full backpack preserves hat and equipped robot cannot be dismantled");
        check(RobotHat.Get(teamB,bot.Id) is null && RobotHat.Get(teamA,Guid.NewGuid()) is null &&
            !RobotCargo.Eligible(secondHat), "hat isolated across saves and robots and excluded from shipping");
        using var hatStream = new MemoryStream();
        serializer.Serialize(hatStream,teamA.GetOrCreateGlobalInventory(RobotHat.Key(bot.Id)).ToArray());
        hatStream.Position = 0;
        var loadedHat = ((Item[])serializer.Deserialize(hatStream)!).Single();
        check(loadedHat is StardewValley.Objects.Hat && loadedHat.ItemId=="1" && loadedHat.modData["cosmetic/test"]=="kept",
            "equipped native hat XML round trip preserves metadata");
        wardrobe[0] = null!;
        check(RobotHat.Exchange(teamA,bot.Id,wardrobe,3,-1) && ReferenceEquals(wardrobe[0],secondHat) &&
            RobotHat.Get(teamA,bot.Id) is null, "unequip into available backpack slot");
        check(RobotCargo.TryRemove(teamA,a,bot.Id) && a.Robots!.Count == 0, "empty robot can be removed");
    }
}
