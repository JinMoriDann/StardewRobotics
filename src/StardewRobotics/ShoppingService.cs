using System;
using System.Collections.Generic;
using System.Linq;
using StardewRobotics.Domain;
using StardewValley;
using StardewValley.Internal;

namespace StardewRobotics;

internal sealed record ShopCounter(string Id,string Map,string Seller,string Action,int Opens,int Closes)
{
    public static readonly ShopCounter[] All = {
        new("SeedShop","SeedShop","Pierre","Buy ",900,1700),
        new("Joja","JojaMart","JojaMart","JojaShop",900,2300),
        new("Blacksmith","Blacksmith","Clint","Blacksmith",900,1600),
        new("Carpenter","ScienceHouse","Robin","Carpenter",900,1700),
        new("AnimalShop","AnimalShop","Marnie","AnimalShop",900,1600),
        new("FishShop","FishShop","Willy","Buy Fish",900,1700)
    };
    public Tile? Counter(GameLocation map)
    {
        var layer = map.Map.GetLayer("Buildings");
        if (layer == null) return null;
        for (int y=0; y<layer.LayerHeight; y++)
            for (int x=0; x<layer.LayerWidth; x++)
            {
                string? action = map.doesTileHaveProperty(x,y,"Action","Buildings");
                if (action == Action || (Id=="SeedShop" && action?.StartsWith("Buy ",StringComparison.Ordinal)==true))
                    return new Tile(x,y);
            }
        return null;
    }
    public bool Serving(GameLocation map,Tile counter)
    {
        if (Game1.timeOfDay < Opens || Game1.timeOfDay >= Closes || Utility.isFestivalDay() || Game1.eventUp) return false;
        if (Id=="Joja") return Available();
        var npc = map.getCharacterFromName(Seller);
        if (npc == null || npc.IsInvisible || npc.isSleeping.Value || npc.TilePoint.Y != counter.Y-1 ||
            Math.Abs(npc.TilePoint.X-counter.X)>1) return false;
        if (Id=="SeedShop" && (npc.TilePoint.X!=4 || npc.TilePoint.Y!=17 ||
            (Game1.shortDayNameFromDayOfSeason(Game1.dayOfMonth)=="Wed" && !Utility.HasAnyPlayerSeenEvent("191393")))) return false;
        if (Id=="AnimalShop" && npc.TilePoint.X>counter.X) return false;
        if (Id=="Blacksmith" && Game1.player.toolBeingUpgraded.Value!=null && Game1.player.daysLeftForToolUpgrade.Value<=0) return false;
        return DataLoader.Shops(Game1.content).TryGetValue(Id,out var data) &&
            ShopBuilder.GetCurrentOwners(data).Any(owner=>owner.Name==Seller);
    }

    public bool Available() => Id!="Joja" || (!Game1.MasterPlayer.hasCompletedCommunityCenter() &&
        !Game1.MasterPlayer.mailReceived.Contains("ccMovieTheater"));

    public Dictionary<string,(Item Item,int Price)> Stock()
    {
        var goods = new Dictionary<string,(Item,int)>();
        if (!Available() || !DataLoader.Shops(Game1.content).TryGetValue(Id,out var data) || (int)data.Currency!=0) return goods;
        foreach (var (sale, info) in ShopBuilder.GetShopStock(Id))
        {
            if (sale is not StardewValley.Object obj || obj.GetType()!=typeof(StardewValley.Object) ||
                !sale.CanBuyItem(Game1.player) || obj.IsRecipe || obj.Stack!=1 || obj.bigCraftable.Value || !int.TryParse(obj.ItemId,out _) ||
                info.Price<=0 || info.Stock!=int.MaxValue || info.TradeItem!=null || info.ActionsOnPurchase?.Count>0 ||
                !(obj.Category == -74 || obj.ItemId is "178" or "378" or "380" or "384" or "382" or "388" or "390" or "685" or "219")) continue;
            goods.TryAdd(obj.QualifiedItemId,(obj,info.Price));
        }
        return goods;
    }
}
