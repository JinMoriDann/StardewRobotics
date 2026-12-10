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
    private int choice;
    private enum ChestStage { Destinations, Cargo, Review }
    private ChestStage chestStage;
    private string[] chestKeys = Array.Empty<string>();
    private readonly Dictionary<string, Item> chestSamples = new();
    private bool ChestPanel => tab is PanelTab.Deposit or PanelTab.Withdraw;
    private bool ChestReady => Registered && ChestLogistics.Resolve(destination!) is not null;
    private int ChestRows => chestStage == ChestStage.Destinations ? choices.Count : chestKeys.Length;
    private int ChestColumns => chestStage == ChestStage.Cargo ? 3 : 1;
    private IList<Item> SourceItems => tab != PanelTab.Withdraw ? cargo :
        destination is { } d && ChestLogistics.Resolve(d) is Chest c
            ? c.GetItemsForPlayer(d.Owner) : Array.Empty<Item>();

    private Dictionary<string,int> LiveStock() => SourceItems.Where(i => i is not null)
        .GroupBy(RobotCargo.StackKey).ToDictionary(g => g.Key, g => g.Sum(i => i.Stack));

    private void ChangeChestAmount(int row, int delta)
    {
        if (chestStage != ChestStage.Cargo || !ChestReady || bot.Mission is not null ||
            row < 0 || row >= chestKeys.Length) return;
        string key = chestKeys[row];
        int limit = LiveStock().GetValueOrDefault(key);
        amounts[key] = Math.Clamp(amounts.GetValueOrDefault(key) + delta, 0, limit);
    }

    private void OpenCargo()
    {
        chestKeys = SourceItems.Where(i => i is not null).GroupBy(RobotCargo.StackKey)
            .OrderBy(g => g.First().DisplayName, StringComparer.CurrentCulture)
            .Select(g =>
            {
                chestSamples[g.Key] = g.First().getOne();
                return g.Key;
            }).ToArray();
        foreach (var key in chestKeys.Except(amounts.Keys)) amounts[key] = 0;
        GoChestStage(ChestStage.Cargo);
    }

    private void GoChestStage(ChestStage stage)
    {
        chestStage = stage;
        firstRow = 0;
        Layout(stage == ChestStage.Destinations && choices.Count > 0
            ? ScrollStart + choice * Columns : ChestRows > 0 ? ScrollStart : 154);
    }

    private void BackChestStage()
    {
        switch (chestStage)
        {
            case ChestStage.Review: OpenCargo(); break;
            case ChestStage.Cargo: GoChestStage(ChestStage.Destinations); break;
            default: Switch(PanelTab.Missions); break;
        }
    }

    private void ActivateChestRow(int row, int col)
    {
        if (chestStage == ChestStage.Destinations)
        {
            if (choice != row) amounts.Clear();
            choice = row;
        }
        else ChangeChestAmount(row, col == 1 ? -1 : 1);
    }

    private ChestDestination? destination => choices.Count == 0 ? null : choices[choice].Entry;
    private bool Registered => destination is not null && chests.Any(d => d.Id == destination.Id);
    private static readonly string[] Labels = { "panel.sale", "gift.tab", "log.deposit", "log.withdraw" };

    private Rectangle LogisticsBounds(int id) => id is >= 150 and <= 153
        ? Box(32 + (id-150)%2*384, 200 + (id-150)/2*80, 378, 56)
        : Box(32 + ChestFooterColumn(id)*192, 570, 184, 52);

    private int ChestFooterColumn(int id) => id switch
    {
        154 => 0,
        156 or 157 or 163 => 1,
        158 or 164 => 2,
        _ => 3
    };

    private int[] ChestFooter => chestStage switch
    {
        ChestStage.Destinations => Registered ? new[]{154,157,158,155}
            : destination is not null ? new[]{154,156,155} : new[]{154},
        ChestStage.Cargo => new[]{154,163,164,155},
        _ => new[]{154,165}
    };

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
        amounts.Clear();
        chestSamples.Clear();
        GoChestStage(ChestStage.Destinations);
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
        renamed(); return true;
    }

    private void LogisticsAction(int id)
    {
        if (id <= 153)
        {
            Switch(id switch {150=>PanelTab.Sale,151=>PanelTab.Gifts,152=>PanelTab.Deposit,_=>PanelTab.Withdraw});
            if (id >= 152) LoadChoices();
            return;
        }
        if (!ChestPanel) return;
        if (id == 154) { BackChestStage(); return; }
        if (destination is not { } d || !CanUseChestAction(id)) return;
        switch (id)
        {
            case 155 when chestStage == ChestStage.Destinations: OpenCargo(); break;
            case 155:
                chestKeys = chestKeys.Where(key => amounts.GetValueOrDefault(key) > 0).ToArray();
                GoChestStage(ChestStage.Review);
                break;
            case 156: case 157: Open(PanelDialog.ChestName,id); break;
            case 158:
                chests.RemoveAll(c => c.Id == d.Id);
                renamed();
                LoadChoices();
                break;
            case 163:
                var stock = LiveStock();
                foreach (string key in chestKeys) amounts[key] = stock.GetValueOrDefault(key);
                break;
            case 164: amounts.Clear(); break;
            case 165:
                var request = chestKeys.ToDictionary(key => key, key => amounts.GetValueOrDefault(key));
                if (!FitsStock(request, LiveStock()))
                {
                    Game1.showRedMessage(text("log.plan.changed"));
                    OpenCargo();
                    return;
                }
                sendOrder(new ChestOrder(d.Id,tab == PanelTab.Withdraw,request));
                Switch(PanelTab.Missions);
                break;
        }
    }

    private static bool FitsStock(Dictionary<string,int> request, Dictionary<string,int> stock) =>
        request.Count > 0 && request.All(p => p.Value > 0 && p.Value <= stock.GetValueOrDefault(p.Key));

    private bool CanUseChestAction(int id) => id switch
    {
        155 => ChestReady && bot.Mission is null && (chestStage == ChestStage.Destinations ||
            chestKeys.Any(k => amounts.GetValueOrDefault(k) > 0)),
        156 => destination is not null && !Registered,
        157 or 158 => Registered,
        163 => ChestReady && chestKeys.Length > 0 && bot.Mission is null,
        164 => amounts.Values.Any(amount => amount > 0),
        165 => ChestReady && bot.Mission is null,
        _ => true
    };

    private void DrawChestPlan(SpriteBatch b)
    {
        string step = chestStage switch
        {
            ChestStage.Destinations => "log.plan.destination",
            ChestStage.Cargo => "log.plan.cargo",
            _ => "log.plan.review"
        };
        Label(b, text(tab == PanelTab.Withdraw ? "log.withdraw" : "log.deposit"), Box(32,143,485,32));
        Label(b, $"{(int)chestStage+1}/3   {text(step)}", Box(525,143,275,32), true);
        bool destinations = chestStage == ChestStage.Destinations;
        string status = destinations ? text(choices.Count == 0 ? "log.plan.noChests" : "log.plan.choose")
            : !ChestReady ? text("mission.chestMissing") : destination!.Name;
        Label(b, status, Box(32,176,768,31));
        var stock = destinations ? null : LiveStock();
        if (!destinations && chestKeys.Length == 0)
            Label(b,text("log.plan.noItems"),Box(32,262,768,44),true);
        foreach (int row in VisibleScrollRows())
        {
            int id = ScrollStart + row*Columns;
            Rectangle rect = ScrollBounds(id);
            if (destinations)
            {
                var (entry, physical) = choices[row];
                bool registered = chests.Any(d => d.Id == entry.Id);
                Chest? preview = registered ? ChestLogistics.Resolve(entry) : physical;
                Surface(b,rect,row == choice);
                if (preview is not null)
                    preview.drawInMenu(b,new Vector2(rect.X+rect.Height/2-32,rect.Center.Y-32),scale*.7f,1,1,
                        StackDrawType.Hide,Color.White,false);
                int left = rect.X + rect.Height;
                int width = rect.Right - left - 8;
                string suffix = !registered ? "  ·  " + text("log.plan.unregistered") :
                    preview is null ? "  ·  " + text("mission.chestMissing") : "";
                Label(b,entry.Name+suffix,new Rectangle(left,rect.Y,width,rect.Height/2));
                Label(b,$"{entry.Map}  ({entry.X}, {entry.Y})",new Rectangle(left,rect.Center.Y,width,rect.Height/2));
                continue;
            }
            string key = chestKeys[row];
            int picked = amounts.GetValueOrDefault(key);
            int available = stock!.GetValueOrDefault(key);
            ItemRow(b,rect,chestSamples[key],text("log.plan.amount").Replace("{selected}",picked.ToString())
                .Replace("{available}",available.ToString()),picked > 0);
            if (chestStage == ChestStage.Cargo)
            {
                Button(b,ScrollBounds(id+1),"−");
                Button(b,ScrollBounds(id+2),"+");
            }
        }
        foreach (int id in ChestFooter)
        {
            string key = id switch
            {
                154 => "log.plan.back", 155 => "log.plan.next", 156 => "log.register",
                157 => "log.rename", 158 => "log.remove", 163 => "panel.all",
                164 => "log.clear", _ => "log.start"
            };
            var rect = Bounds(id);
            if (CanUseChestAction(id)) Button(b,rect,text(key),id is 155 or 165);
            else
            {
                Surface(b,rect);
                Label(b,text(key),rect,true,new Color(124,97,81));
            }
        }
    }

    private void DrawLogistics(SpriteBatch b)
    {
        if (ChestPanel) { DrawChestPlan(b); return; }
        if (bot.Mission is { } mission)
        {
            string key = mission.Community is not null ? "community.title" : mission.Shopping is not null ? "shop.title" :
                mission.Logistics is { } order ? (order.Withdraw ? "log.withdraw" : "log.deposit") :
                mission.Gift is not null ? "gift.tab" : "panel.sale";
            Surface(b,Box(32,430,762,54),true);
            Label(b,$"{text(key)}  ·  {State}",Box(48,434,730,46));
            Button(b,Bounds(PanelNavigation.RecallMission),text("mission.cancel"));
        }
        foreach (int id in nav.Rows.SelectMany(r => r).Where(MissionIcons.ContainsKey))
        {
            string key = id == 175 ? "community.title" : id == 166 ? "shop.title" : Labels[id-150];
            IconButton(b,Bounds(id),text(key),MissionIcons[id]);
        }
    }

    private static readonly Dictionary<int,string> MissionIcons = new()
    {
        [150] = "(O)24", [151] = "(O)221", [152] = "(BC)130", [153] = "(BC)130",
        [166] = "(O)472", [175] = "(O)268"
    };
}
