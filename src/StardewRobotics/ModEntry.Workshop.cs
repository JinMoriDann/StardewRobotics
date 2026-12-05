using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewRobotics.Domain;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.GameData.Buildings;

namespace StardewRobotics;

internal sealed partial class ModEntry
{
    private const string Prefix = "CaioPariz.StardewRobotics_";
    private const string Shed = Prefix + "Abandoned";
    private const string Workshop = Prefix + "Workshop";
    private const string Interior = Prefix + "WorkshopInterior";
    private const string Art = "Mods/CaioPariz.StardewRobotics/";
    private const int RepairGold = 500;
    private static readonly (string Id, int Count)[] Repair = { ("(O)388",50), ("(O)390",25) };
    private static readonly (string Id, int Count)[] Recipe = { ("(O)388",20), ("(O)390",10), ("(O)334",2), ("(O)382",5) };

    private StardewValley.Menus.IClickableMenu? craftPrompt;
    private void InitializeWorkshop()
    {
        Helper.Events.Content.AssetRequested += (_, e) =>
        {
            if (e.NameWithoutLocale.IsEquivalentTo("Data/Buildings"))
                e.Edit(asset =>
                {
                    var data = asset.AsDictionary<string,BuildingData>().Data;
                    foreach (string id in new[]{Shed, Workshop})
                    {
                        bool open = id == Workshop;
                        data[id] = WorkshopBuilding.Create(open, T(open ? "ws.name" : "ws.shed"), T("ws.desc"), Art + id, Interior, Prefix+"Discover");
                    }
                });
            else if (e.NameWithoutLocale.IsEquivalentTo("Maps/" + Interior))
                e.LoadFrom(WorkshopInterior.CreateWorkshopMap, AssetLoadPriority.Exclusive);
            else
            {
                foreach (var (id,file) in new[]{(Shed,"workshop-abandoned"),(Workshop,"workshop"),("WorkshopTiles","workshop-tiles")})
                    if (e.NameWithoutLocale.IsEquivalentTo(Art+id))
                        e.LoadFromModFile<Texture2D>("assets/"+file+".png",AssetLoadPriority.Exclusive);
            }
        };
        GameLocation.RegisterTileAction(Prefix+"Discover", (_,_,_,_) =>
        {
            if (!Ready) return false;
            if (session!.DiscoverWorkshop()) { dirty = true; WorkshopTrace("Shed discovered; Robin repair option unlocked."); }
            Game1.drawObjectDialogue(T(session.WorkshopStage == 2 ? "ws.wait" : "ws.discover"));
            return true;
        });
        GameLocation.RegisterTileAction(Prefix+"Activate",(loc,_,_,_) => PromptRobot(loc,true));
        GameLocation.RegisterTileAction(Prefix+"Bench",(loc,_,_,_) => PromptRobot(loc,false));
        Helper.Events.Display.RenderedActiveMenu += (_, e) =>
        {
            if (craftPrompt == null || craftPrompt != Game1.activeClickableMenu) return;
            var icon = Helper.ModContent.Load<Texture2D>("assets/farmbot-mk1.png");
            e.SpriteBatch.Draw(icon, new Rectangle(craftPrompt.xPositionOnScreen + 12,
                Math.Max(0, craftPrompt.yPositionOnScreen - 48), 32, 48), Color.White);
        };
        Helper.Events.Display.MenuChanged += (_, e) => { if (e.OldMenu == craftPrompt) craftPrompt = null;
            if (Ready && session!.WorkshopStage > 0 && e.NewMenu is StardewValley.Menus.DialogueBox { isQuestion: true } menu
                && Game1.currentLocation.lastQuestionKey == "carpenter" && menu.responses.Any(r => r.responseKey == "Construct"))
                AddWorkshopToCounter(menu.responses); };
        Helper.Events.GameLoop.DayStarted += (_,_) => EnsureWorkshop();
        Helper.Events.Player.Warped += (_,e) => { if (e.IsLocalPlayer) { ApplyRescue(e.NewLocation); if (e.NewLocation is Farm) EnsureWorkshop(); } };
    }

    private void EnsureWorkshop()
    {
        if (!Ready) return;
        var farm = Game1.getFarm();
        var building = farm.buildings.FirstOrDefault(b => b.buildingType.Value is Shed or Workshop);
        if (building == null)
        {
            // Vanilla isBuildable reads Buildable and Diggable from Game1.currentLocation.
            if (Game1.currentLocation != farm) return;
            var entry = farm.GetMainFarmHouseEntry();
            var house = farm.GetMainFarmHouse();
            var bounds = house == null ? new Rectangle(entry.X,entry.Y-1,1,1)
                : new Rectangle(house.tileX.Value,house.tileY.Value,house.tilesWide.Value,house.tilesHigh.Value);
            Monitor.Log($"Workshop farm={Game1.whichFarm} map={farm.mapPath.Value} house={bounds} entry={entry} footprint=2x2",LogLevel.Debug);
            var sites = from x in Enumerable.Range(bounds.Left-14,bounds.Width+28)
                        from y in Enumerable.Range(bounds.Top-14,bounds.Height+28)
                        let behind = y+2 <= bounds.Top && x+2 > bounds.Left && x < bounds.Right
                        orderby behind descending, Math.Abs(x+1-entry.X)+Math.Abs(y+2-bounds.Top)
                        select new Vector2(x,y);
            var directions = new[] { Vector2.UnitX, -Vector2.UnitX, Vector2.UnitY, -Vector2.UnitY };
            bool Walkable(Vector2 t) => farm.isTileOnMap(t) && !farm.isWaterTile((int)t.X,(int)t.Y)
                && !farm.IsTileBlockedBy(t, CollisionMask.All & ~(CollisionMask.Characters | CollisionMask.Farmers), CollisionMask.All);
            string? Reject(Vector2 site)
            {
                var area = new Rectangle((int)site.X,(int)site.Y,2,2);
                if (area.Intersects(bounds) || area.Contains(entry)) return "farmhouse or entrance";
                for (int dx=0; dx<2; dx++)
                for (int dy=0; dy<2; dy++)
                {
                    var t = site + new Vector2(dx,dy);
                    if (!farm.isTileOnMap(t)) return $"outside map {t}";
                    if (farm.getBuildingAt(t)!=null) return $"building {t}";
                    if (farm.Objects.ContainsKey(t) || farm.terrainFeatures.ContainsKey(t)) return $"object or terrain feature {t}";
                    if (farm.isWaterTile((int)t.X,(int)t.Y) || farm.warps.Any(w=>w.X==t.X && w.Y==t.Y)) return $"water or warp {t}";
                    if (!farm.isBuildable(t) || farm.IsTileBlockedBy(t)) return $"native construction or collision check {t}";
                }
                var entrance = site + new Vector2(1,2);
                if (!Walkable(entrance)) return $"blocked doorstep {entrance}";
                var start = new Vector2(entry.X,entry.Y);
                var queue = new Queue<Vector2>();
                var seen = new HashSet<Vector2> { start };
                queue.Enqueue(start);
                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    if (current == entrance) return null;
                    foreach (var step in directions)
                    {
                        var next = current + step;
                        if (!area.Contains((int)next.X,(int)next.Y) && seen.Add(next) && Walkable(next)) queue.Enqueue(next);
                    }
                }
                return "no walkable route from farmhouse";
            }
            foreach (var site in sites)
            {
                string? reason = Reject(site);
                if (reason == null && farm.buildStructure(session!.WorkshopStage>=3 ? Workshop : Shed,site,Game1.player,out building,true,false))
                {
                    Monitor.Log($"Workshop placed at {site}, doorstep={site+new Vector2(1,2)}",LogLevel.Info);
                    break;
                }
                Monitor.Log($"Workshop candidate {site}: {reason ?? "native construction refused"}",LogLevel.Trace);
            }
            if (building == null) { Monitor.Log("No clear workshop site on this farm.",LogLevel.Warn); return; }
        }
        if (session!.RepairReady(Game1.Date.TotalDays))
        {
            building.buildingType.Value = Workshop;
            building.ReloadBuildingData();
            building.load();
            if (building.GetIndoors()?.warps.Count is not > 0)
            {
                Monitor.Log("Workshop interior or exit missing; repair remains pending.",LogLevel.Warn);
                return;
            }
            WorkshopTrace("Workshop repair completed; native entrance unlocked.");
            session.WorkshopStage=3;
            dirty=true;
        }
    }

    private bool OfferRepair(Tile tile)
    {
        if (!session!.CanOfferRepair) return false;
        var robin = Game1.currentLocation.characters.FirstOrDefault(n => n.Name == "Robin" && n.TilePoint == new Point(tile.X,tile.Y));
        if (robin == null || Game1.player.ActiveObject != null) return false;
        ConfirmWorkshopRepair(() => robin.checkAction(Game1.player, Game1.currentLocation));
        return true;
    }

    private void WorkshopTrace(string message)
    {
        if (config.EnableDebugTools) Monitor.Log(message, LogLevel.Debug);
    }

    private void AddWorkshopToCounter(Response[] original)
    {
        var location = Game1.currentLocation;
        var choices = original.ToList();
        string label = session!.CanOfferRepair ? "ws.service" : session.WorkshopStage == 2 ? "ws.wait" : "ws.open";
        choices.Insert(choices.Count - 1, new Response(Prefix+"Repair", T(label)));
        location.createQuestionDialogue(Game1.content.LoadString(@"Strings\Locations:ScienceHouse_CarpenterMenu"), choices.ToArray(),
            (_, answer) =>
            {
                // Native answerDialogue clears afterQuestion after this callback. Open the
                // next question after it returns so its confirmation handler survives.
                DelayedAction.functionAfterDelay(() =>
                {
                    if (!Ready || Game1.currentLocation != location) return;
                    if (answer != Prefix+"Repair") location.answerDialogueAction("carpenter_"+answer, new[]{"carpenter"});
                    else if (session!.CanOfferRepair) ConfirmWorkshopRepair();
                    else Game1.drawObjectDialogue(T(session.WorkshopStage == 2 ? "ws.wait" : "ws.open"));
                }, 1);
            });
    }

    private void ConfirmWorkshopRepair(Action? decline = null)
    {
        Ask(T("ws.robin")+" "+T("ws.repaircost"), () =>
        {
            if (!Ready || !session!.CanOfferRepair) return;
            if (!session.BeginRepair(Game1.Date.TotalDays, () => CanPay(Repair,RepairGold), () => Pay(Repair,RepairGold)))
            { Game1.drawObjectDialogue(T("ws.unfunded")); return; }
            dirty = true;
            WorkshopTrace("Workshop repair hired; due day "+session.WorkshopDueDay);
            Game1.drawObjectDialogue(T("ws.wait"));
        }, decline);
    }

    private static bool CanPay((string Id,int Count)[] items,int gold) => Game1.player.Money>=gold && items.All(i=>Game1.player.Items.CountId(i.Id)>=i.Count);
    private static void Pay((string Id,int Count)[] items,int gold)
    {
        foreach (var i in items) Game1.player.Items.ReduceId(i.Id,i.Count);
        Game1.player.Money-=gold;
    }
    private static void Ask(string prompt,Action confirm, Action? decline = null) => Game1.currentLocation.createQuestionDialogue(prompt,Game1.currentLocation.createYesNoResponses(),
        (_,answer)=> { if (answer=="Yes") confirm(); else decline?.Invoke(); });

    private void ApplyRescue(GameLocation location)
    {
        if (session?.WorkshopStage!=4 || !Game1.getFarm().buildings.Any(b=>b.buildingType.Value==Workshop && b.indoors.Value==location)) return;
        location.Map.GetLayer("Buildings").Tiles[8,4]=null;
        location.Map.GetLayer("Front").Tiles[8,3]=null;
    }

    private bool PromptRobot(GameLocation loc,bool rescue)
    {
        if (!Ready || session!.WorkshopStage < 3 || loc != Game1.currentLocation) return false;
        if (rescue && session.WorkshopStage!=3) return false;
        if (!rescue && session.WorkshopStage==3) { Game1.drawObjectDialogue(T("ws.first")); return true; }
        string materials=string.Join(", ",Recipe.Select(i=>$"{ItemRegistry.GetDataOrErrorItem(i.Id).DisplayName} {Game1.player.Items.CountId(i.Id)}/{i.Count}"));
        Ask(rescue ? T("ws.activate") : T("ws.craft")+" "+materials, () =>
        {
            if (!Ready || Game1.currentLocation!=loc || session.WorkshopStage!=(rescue?3:4)) return;
            if (!rescue && !CanPay(Recipe,0)) { Game1.drawObjectDialogue(T("ws.short")); return; }
            var at=Game1.player.TilePoint;
            var robot=session.BuildWorkshopRobot(rescue, () => CanPay(Recipe,0), () => Pay(Recipe,0), () => session.Spawn(FarmBot.Mk1,at.X,at.Y,Game1.player.FacingDirection,(x,y)=>
                loc.isTileOnMap(new Vector2(x,y)) && !followers.Reserved(new Tile(x,y))
                && !loc.warps.Any(w=>w.X==x && w.Y==y)
                && loc.CanItemBePlacedHere(new Vector2(x,y),false,CollisionMask.All,CollisionMask.None,ignorePassablesExactly:true),MapId(loc)));
            if (robot==null) { Game1.drawObjectDialogue(T("ws.space")); return; }
            if (rescue) { ApplyRescue(loc); WorkshopTrace("First FarmBot activated."); }
            dirty=true;
        });
        if (!rescue) craftPrompt = Game1.activeClickableMenu;
        return true;
    }
}
