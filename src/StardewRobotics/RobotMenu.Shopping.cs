using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewRobotics.Domain;

namespace StardewRobotics;

internal sealed partial class RobotMenu
{
    private readonly Action<ShoppingOrder> buy;
    private int shopIndex, productIndex;
    private readonly Dictionary<string,int> basket = new();
    private Dictionary<string,(Item Item,int Price)> products = new();
    private ShopCounter Shop => ShopCounter.All[shopIndex];
    private long Subtotal => basket.Sum(line => (long)line.Value*products[line.Key].Price);
    private static readonly string[] ShoppingButtons = { "shop.prev","shop.next","log.prevItem","log.nextItem","log.less","log.more","ui.confirm","ui.cancel" };
    private void LoadProducts()
    {
        basket.Clear(); productIndex=0; products=Shop.Stock();
    }
    private void ShoppingAction(int id)
    {
        if (id==166) { LoadProducts(); Switch(PanelTab.Shopping); return; }
        if (id==174) { Switch(PanelTab.Missions); return; }
        if (id==173 && bot.Mission!=null) { Open(PanelDialog.Recall,id); return; }
        if (id==167 || id==168)
        {
            shopIndex=(shopIndex+ShopCounter.All.Length+(id==167?-1:1))%ShopCounter.All.Length;
            LoadProducts(); return;
        }
        if (products.Count==0) return;
        if (id==169 || id==170) productIndex=(productIndex+products.Count+(id==169?-1:1))%products.Count;
        string key=products.Keys.ElementAt(productIndex);
        if (id==171 || id==172) basket[key]=Math.Clamp(basket.GetValueOrDefault(key)+(id==171?-1:1),0,999);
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
        string product=text("shop.empty");
        if (products.Count>0)
        {
            var (id,offer)=products.ElementAt(productIndex);
            product=$"{offer.Item.DisplayName}  {offer.Price}g  x {basket.GetValueOrDefault(id)}";
        }
        Label(b,$"{Shop.Seller}   {product}",Box(32,140,768,40),true);
        Label(b,$"{text("shop.sub")} {Subtotal}g   {text("shop.fee")} {ShoppingOrder.Fee}g   {text("shop.total")} {total}g",Box(32,183,768,40),true);
        Label(b,$"{text("shop.balance")} {Game1.player.Money}g   {text("shop.left")} {Game1.player.Money-total}g",Box(32,225,768,40),true);
        for (int id=167;id<=174;id++) Button(b,Bounds(id),text(id==173 && bot.Mission!=null ? "mission.cancel" : ShoppingButtons[id-167]));
    }
}
