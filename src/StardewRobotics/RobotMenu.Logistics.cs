using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewRobotics.Domain;
using StardewValley;
using StardewValley.Objects;

namespace StardewRobotics;

internal sealed partial class RobotMenu
{
    private readonly List<ChestDestination> chests;
    private readonly Action<ChestOrder> sendOrder;
    private readonly Dictionary<string,int> amounts = new();
    private List<(ChestDestination Entry, Chest? Chest)> choices = new();
    private List<(string Key,string Name,int Count)> stock = new();
    private int choice, line;
    private ChestDestination? destination => choices.Count == 0 ? null : choices[choice].Entry;
    private bool Registered => destination is not null && chests.Any(d => d.Id == destination.Id);
    private static readonly string[] Labels = { "panel.sale","gift.tab","log.deposit","log.withdraw","log.prevChest","log.nextChest",
        "log.register","log.rename","log.remove","log.prevItem","log.nextItem","log.less","log.more","panel.all","log.clear","log.start" };

    private Rectangle LogisticsBounds(int id)
    {
        int[] starts = {150,152,154,156,159,161,164};
        int row = Array.FindLastIndex(starts,start => start <= id);
        int columns = row == 3 || row == 5 ? 3 : 2;
        return Box(32+(id-starts[row])*768/columns, tab == PanelTab.Missions ? 200+row*80 : 205+(row-2)*76+(row>=4 ? 44 : 0),768/columns-6,56);
    }

    private void LoadChoices()
    {
        long owner = Game1.player.UniqueMultiplayerID;
        choices = chests.Where(d=>d.Owner == owner).Select(d=>(d,ChestLogistics.Resolve(d))).ToList();
        var map = Game1.currentLocation;
        if (MissionTravel.Supported(map))
            foreach (var pair in map.Objects.Pairs)
                if (pair.Value is Chest c && ChestLogistics.Supported(c) && !choices.Any(v=>ReferenceEquals(v.Chest,c)))
                    choices.Add((new ChestDestination(Guid.NewGuid(),owner,ModEntry.MapId(map),(int)pair.Key.X,(int)pair.Key.Y,c.DisplayName),c));
        choice = 0;
        LoadStock();
    }

    private void LoadStock()
    {
        amounts.Clear(); line = 0; stock.Clear();
        if (!Registered || ChestLogistics.Resolve(destination!) is not Chest c) return;
        IList<Item> items = tab == PanelTab.Deposit ? cargo : c.GetItemsForPlayer(destination!.Owner);
        stock = items.Where(i=>i != null).GroupBy(RobotCargo.StackKey)
            .Select(g=>(g.Key,g.First().DisplayName,g.Sum(i=>i.Stack))).ToList();
    }

    private bool SaveChestName(string input)
    {
        if (destination is not { } d || !RobotSave.IsValidName(d.ResolveName(input)))
        { Game1.showRedMessage(text("ui.invalid")); return false; }
        var named = d with { Name = d.ResolveName(input) };
        if (Registered) chests[chests.FindIndex(v=>v.Id == d.Id)] = named;
        else
        {
            var map = MissionTravel.Resident(d.Map);
            if (map?.Objects.TryGetValue(new Vector2(d.X,d.Y),out var obj) != true || obj is not Chest c ||
                !ReferenceEquals(c,choices[choice].Chest)) return false;
            c.modData[ChestLogistics.Key] = d.Id.ToString();
            chests.Add(named);
        }
        choices[choice] = (named,ChestLogistics.Resolve(named));
        renamed(); LoadStock(); return true;
    }

    private void LogisticsAction(int id)
    {
        if (id <= 153)
        {
            Switch(id switch {150=>PanelTab.Sale,151=>PanelTab.Gifts,152=>PanelTab.Deposit,_=>PanelTab.Withdraw});
            if (id >= 152) LoadChoices();
            return;
        }
        if (id == 165 && bot.Mission is not null) { Open(PanelDialog.Recall,id); return; }
        if (destination is not { } d) return;
        switch (id)
        {
            case 154: case 155:
                choice = (choice+choices.Count+(id==154?-1:1))%choices.Count; LoadStock(); break;
            case 156: case 157:
                if (Registered == (id==157)) Open(PanelDialog.ChestName,id); break;
            case 158:
                if (Registered) { chests.RemoveAll(c=>c.Id == d.Id); renamed(); LoadChoices(); } break;
            case 159: case 160:
                if (stock.Count>0) line=(line+stock.Count+(id==159?-1:1))%stock.Count; break;
            case 161: case 162:
                if (stock.Count>0) { var item=stock[line]; amounts[item.Key]=Math.Clamp(amounts.GetValueOrDefault(item.Key)+(id==161?-1:1),0,item.Count); } break;
            case 163: foreach (var item in stock) amounts[item.Key]=item.Count; break;
            case 164: amounts.Clear(); break;
            case 165:
                if (Registered && ChestLogistics.Resolve(d) != null && amounts.Values.Any(q=>q>0))
                { sendOrder(new ChestOrder(d.Id,tab==PanelTab.Withdraw,new(amounts))); Switch(PanelTab.Missions); }
                break;
        }
    }

    private void DrawLogistics(SpriteBatch b)
    {
        if (tab != PanelTab.Missions)
        {
            string label = destination is { } d ? $"{d.Name} · {d.Map} ({d.X}, {d.Y})" : text("log.none");
            if (Registered && ChestLogistics.Resolve(destination!) == null) label += " · "+text("mission.chestMissing");
            Chest? preview = null;
            if (destination is { } entry)
            {
                if (Registered) preview = ChestLogistics.Resolve(entry);
                else if (MissionTravel.Resident(entry.Map)?.Objects.TryGetValue(new Vector2(entry.X,entry.Y), out var obj) == true
                    && ReferenceEquals(obj, choices[choice].Chest)) preview = obj as Chest;
            }
            if (preview is not null)
            {
                var tint = preview.playerChoiceColor.Value;
                preview.drawInMenu(b, Box(32,143,58,54).Center.ToVector2()-new Vector2(32), scale*.76f, 1, 1,
                    StackDrawType.Hide, tint == Color.Black ? Color.White : tint, false);
            }
            Label(b,label,Box(96,143,704,54),true);
            if (stock.Count>0)
            {
                var item=stock[line];
                Label(b,$"{item.Name}   {amounts.GetValueOrDefault(item.Key)} / {item.Count}",Box(32,340,768,50),true);
            }
        }
        foreach (int id in nav.Rows.SelectMany(r=>r).Where(id=>id>=150))
            Button(b,Bounds(id),text(id==175 ? "community.title" : id==166 ? "shop.title" : id==165 && bot.Mission!=null ? "mission.cancel" : Labels[id-150]));
    }
}
