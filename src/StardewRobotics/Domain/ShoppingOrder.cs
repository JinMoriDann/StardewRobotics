using System;
using System.Collections.Generic;

namespace StardewRobotics.Domain;

internal sealed class ShoppingOrder
{
    public const int Fee = 100;
    public long Owner { get; init; }
    public string Shop { get; init; } = "";
    public int Budget { get; init; }
    public Dictionary<string,int> Requested { get; init; } = new();
    public Dictionary<string,string> Names { get; init; } = new();
    public Dictionary<string,int> Bought { get; init; } = new();
    public int Spent { get; private set; }
    public bool Settled { get; private set; }

    public ShoppingOrder(int spent = 0, bool settled = false) { Spent = spent; Settled = settled; }

    // Called synchronously on the owner update thread; no pending debit across frames.
    public void Settle(MissionPhase phase, Func<string,(int Price,int Stock)> quote,
        Func<int> balance, Func<string,int,int> store, Action<int> debit)
    {
        if (Settled || phase != MissionPhase.Unloading) return;
        Settled = true;
        foreach (var (id, requested) in Requested)
        {
            var (price, stock) = quote(id);
            int fee = Spent == 0 ? Fee : 0;
            long funds = Math.Min((long)Budget - Spent, balance()) - fee;
            if (price <= 0 || funds < price || stock <= 0 || requested <= 0) continue;
            int count = (int)Math.Min(Math.Min(stock, requested), funds / price);
            int moved = store(id,count);
            if (moved == 0) continue;
            int cost = moved * price + fee;
            debit(cost);
            Bought[id] = moved;
            Spent += cost;
        }
    }
}
