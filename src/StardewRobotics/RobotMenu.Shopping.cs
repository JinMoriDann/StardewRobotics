using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewRobotics.Domain;

namespace StardewRobotics;

internal sealed partial class RobotMenu
{
    private readonly Action<ShoppingOrder> buy;
    private int shopIndex;
    private readonly Dictionary<string,int> basket = new();
    private Dictionary<string,(Item Item,int Price)> products = new();
    private ShopCounter Shop => ShopCounter.All[shopIndex];
    private long Subtotal => basket.Sum(line => (long)line.Value*products[line.Key].Price);
    private void LoadProducts()
    {
        basket.Clear();
        products=Shop.Stock();
        offers=products.Select(pair=>(pair.Key,pair.Value)).ToList();
        firstRow=0;
    }
    private void ShoppingAction(int id)
    {
        if (id==166) { LoadProducts(); Switch(PanelTab.Shopping); return; }
        if (id==174) { Switch(PanelTab.Missions); return; }
        if (id==173 && bot.Mission!=null) { Open(PanelDialog.Recall,id); return; }
        if (id==167 || id==168)
        {
            shopIndex=(shopIndex+ShopCounter.All.Length+(id==167?-1:1))%ShopCounter.All.Length;
            LoadProducts(); Layout(id); return;
        }
        if (products.Count==0) return;
        if (id==173 && Subtotal>0 && Subtotal+ShoppingOrder.Fee<=Game1.player.Money)
        {
            var lines=basket.Where(p=>p.Value>0).ToDictionary(p=>p.Key,p=>p.Value);
            buy(new ShoppingOrder { Owner=Game1.player.UniqueMultiplayerID,Shop=Shop.Id,
                Budget=(int)Subtotal+ShoppingOrder.Fee, Requested=lines, Names=lines.Keys.ToDictionary(k=>k,k=>products[k].Item.DisplayName) });
            Switch(PanelTab.Missions);
        }
    }
    private void DrawShopping(SpriteBatch b)
    {
        long total=Subtotal+(Subtotal>0 ? ShoppingOrder.Fee : 0);
        Button(b,Bounds(167),"‹");
        Button(b,Bounds(168),"›");
        Label(b,Game1.getCharacterFromName(Shop.Seller)?.displayName ?? Shop.Seller,Box(104,143,624,46),true);
        foreach (int row in VisibleScrollRows())
        {
            var (key,offer)=offers[row];
            int id=ScrollStart+row*Columns;
            int count=basket.GetValueOrDefault(key);
            ItemRow(b,Bounds(id),offer.Item,$"{offer.Price:N0}g   × {count}",count>0);
            Button(b,Bounds(id+1),"−");
            Button(b,Bounds(id+2),"+");
        }
        if (offers.Count==0) Label(b,text("shop.empty"),ScrollArea,true);
        Label(b,$"{text("shop.sub")} {Subtotal:N0}g   {text("shop.fee")} {ShoppingOrder.Fee}g   {text("shop.total")} {total:N0}g",Box(32,562,768,22));
        Label(b,$"{text("shop.balance")} {Game1.player.Money:N0}g   {text("shop.left")} {Game1.player.Money-total:N0}g",Box(32,583,425,35));
        Button(b,Bounds(173),text(bot.Mission==null ? "ui.confirm" : "mission.cancel"));
        Button(b,Bounds(174),text("ui.cancel"));
    }
}
