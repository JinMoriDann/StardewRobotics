using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewRobotics.Domain;
using StardewValley;
using StardewValley.Menus;
using static StardewRobotics.Domain.PanelNavigation;

namespace StardewRobotics;

internal sealed partial class RobotMenu : IClickableMenu
{
    private readonly FarmBot bot;
    private readonly Texture2D robotSprite;
    private readonly IList<Item> cargo;
    private readonly Action toggle, renamed, dismantle, collect, toggleCollision;
    private readonly Action<IReadOnlyDictionary<int,string>> dispatch;
    private readonly Func<string,string> text;
    private readonly Action<Exception> report;
    private readonly Dictionary<int,Item> selection = new();
    private Dictionary<int,string> confirmed = new();
    private readonly int[] remembered = {0,150,Rename,0,0,154,154,167,176};
    private readonly Action<NPC,int,string> sendGift;
    private NPC[] villagers = Array.Empty<NPC>();
    private int villagerIndex, giftSlot = -1;
    private Item? giftItem;
    private string giftSignature = "";
    private NPC? Villager => villagers.Length == 0 ? null : villagers[villagerIndex];
    private PanelTab tab;
    private PanelDialog dialog;
    private PanelNavigation nav = null!;
    public List<ClickableComponent> Slots = new();
    private int origin;
    private int? priceTick;
    private string totals = "";
    private TextBox? draft;
    private object? ownedTextEntry;
    private float scale;
    private bool pad;
    private bool showFocus;
    private int viewportW, viewportH;
    private int lastMoveTick = -1, lastDirection = -1;
    private bool layoutMissionActive;
    private int FocusId => currentlySnappedComponent?.myID ?? -1;
    public Guid RobotId => bot.Id;

    public RobotMenu(FarmBot bot,Texture2D robotSprite,IList<Item> cargo,Action toggle,Action renamed,
        Action<IReadOnlyDictionary<int,string>> dispatch,Action<NPC,int,string> sendGift,Action dismantle,Action collect,Action toggleCollision,List<ChestDestination> chests,Action<ChestOrder> sendOrder,Action<ShoppingOrder> buy,Action<CommunityOrder,IReadOnlyDictionary<int,string>> donate,Func<string,string> text,Action<Exception> report)
    {
        this.buy = buy; this.donate = donate; this.chests = chests; this.sendOrder = sendOrder;
        this.bot = bot;
        this.robotSprite = robotSprite;
        this.cargo = cargo;
        this.toggle = toggle;
        this.renamed = renamed;
        this.dispatch = dispatch;
        this.sendGift = sendGift;
        this.dismantle = dismantle;
        this.collect = collect;
        this.toggleCollision = toggleCollision;
        this.text = text;
        this.report = report;
        pad = Game1.options.gamepadControls && !Game1.lastCursorMotionWasMouse;
        showFocus = pad;
        Layout(0);
    }

    private Rectangle Box(int x,int y,int w,int h) => new(xPositionOnScreen+(int)Math.Round(x*scale),
        yPositionOnScreen+(int)Math.Round(y*scale),Math.Max(1,(int)Math.Round(w*scale)),Math.Max(1,(int)Math.Round(h*scale)));

    private Rectangle Bounds(int id)
    {
        if (id >= ScrollStart) return IsVisible(id) ? ScrollBounds(id) : Rectangle.Empty;
        if (dialog == PanelDialog.None && HasScroll && id >= 140 && id <= 182 && ScrollControl(id) is { } control) return control;
        if (id == RecallMission) return Box(32,494,768,56);
        if (id is 166 or 175) return Box(32+(id==175 ? 384 : 0),360,378,56);
        if (id >= 176 && id <= 182) return Box(32+(id-176)%2*384,270+(id-176)/2*70,378,52);
        if (id >= 167 && id <= 174) return Box(32+(id-167)%2*384,270+(id-167)/2*70,378,52);
        if (id >= 150 && id <= 165) return LogisticsBounds(id);
        if (id < 72) return Box(32+id%12*64,(id < 36 ? 178 : 424)+(id%36/12)*64,64,64);
        if (id >= TabStart && id < TabStart+4) return Box(32+(id-TabStart)*256,79,250,56);
        return id switch
        {
            All => Box(32,446,224,56), Clear => Box(268,446,225,56), Ship => Box(505,446,294,56),
            Collision => Box(32,142,768,44),
            Collect => Box(32,345,366,52),
            Rename => Box(32,190,366,60), Mode => Box(420,190,380,60), Dismantle => Box(32,270,366,68), HatSlot => Box(420,270,380,68), RemoveHat => Box(420,399,380,24),
            PreviousNpc => Box(32,397,62,62), NextNpc => Box(490,397,62,62), SendGift => Box(32,570,516,48),
            Field => Box(158,295,516,58), Accept => Box(158,372,246,60), _ => Box(428,372,246,60)
        };
    }

    private void Layout(int focus)
    {
        viewportW = Game1.uiViewport.Width;
        viewportH = Game1.uiViewport.Height;
        scale = Math.Min(1f,Math.Min(viewportW/848f,viewportH/690f));
        width = (int)(832*scale);
        height = (int)(674*scale);
        xPositionOnScreen = (viewportW-width)/2;
        yPositionOnScreen = (viewportH-height)/2;
        layoutMissionActive = bot.Mission is not null;
        nav = new PanelNavigation(tab,dialog,Game1.player.MaxItems,layoutMissionActive);
        ConfigureRows();
        firstRow=HasScroll ? PanelScroll.Clamp(firstRow,ScrollCount,VisibleRows) : 0;
        Slots.Clear();
        foreach (int id in nav.Rows.SelectMany(row => row))
            Slots.Add(new ClickableComponent(Bounds(id),id.ToString()) { myID = id,
                upNeighborID = nav.Neighbor(id,0), rightNeighborID = nav.Neighbor(id,1),
                downNeighborID = nav.Neighbor(id,2), leftNeighborID = nav.Neighbor(id,3) });
        populateClickableComponentList();
        Focus(focus);
    }

    private void Focus(int id)
    {
        currentlySnappedComponent = Slots.Find(c => c.myID == id) ?? Slots[0];
        if (showFocus && HasScroll && currentlySnappedComponent.myID >= ScrollStart)
        {
            firstRow=PanelScroll.Reveal(firstRow,ScrollRow(currentlySnappedComponent.myID),ScrollCount,VisibleRows);
            PositionSlots();
        }
        if (showFocus) snapCursorToCurrentSnappedComponent();
    }

    public override void snapToDefaultClickableComponent() => Focus(dialog == PanelDialog.None ? remembered[(int)tab] : Cancel);
    public override void gameWindowSizeChanged(Rectangle oldBounds,Rectangle newBounds) => Layout(FocusId);
    public override void applyMovementKey(int direction)
    {
        if (Game1.ticks == lastMoveTick && direction == lastDirection) return;
        lastMoveTick = Game1.ticks;
        lastDirection = direction;
        showFocus = true;
        Focus(nav.Neighbor(FocusId,direction));
    }

    private void Switch(PanelTab next)
    {
        if (dialog != PanelDialog.None) return;
        remembered[(int)tab] = FocusId;
        tab = next;
        firstRow=0;
        choosingHat=false;
        if (tab == PanelTab.Gifts)
        {
            string? previous = Villager?.Name;
            villagers = GiftService.Known(Game1.player);
            villagerIndex = Math.Max(0,Array.FindIndex(villagers,n=>n.Name==previous));
        }
        Layout(remembered[(int)tab]);
    }

    private void Cycle(int step) => Switch((PanelTab)(((tab > PanelTab.Settings ? 1 : (int)tab)+step+3)%3));

    public bool HandlePad(SButton button)
    {
        pad = showFocus = true;
        switch (button)
        {
            case SButton.LeftShoulder: Cycle(-1); break;
            case SButton.RightShoulder: Cycle(1); break;
            case SButton.ControllerA: Activate(FocusId); break;
            case SButton.ControllerB: Back(); break;
            case SButton.ControllerX: if (dialog == PanelDialog.None && tab == PanelTab.Inventory) Transfer(FocusId,1); break;
            case SButton.DPadUp: case SButton.LeftThumbstickUp: applyMovementKey(0); break;
            case SButton.DPadRight: case SButton.LeftThumbstickRight: applyMovementKey(1); break;
            case SButton.DPadDown: case SButton.LeftThumbstickDown: applyMovementKey(2); break;
            case SButton.DPadLeft: case SButton.LeftThumbstickLeft: applyMovementKey(3); break;
            default: return false;
        }
        return true;
    }

    public override void receiveKeyPress(Keys key)
    {
        pad = false;
        showFocus = true;
        if (key == Keys.Escape) Back();
        else if (key == Keys.Tab && dialog == PanelDialog.None) Cycle(1);
        else if (key == Keys.F6 && dialog == PanelDialog.None) { Switch(PanelTab.Sale); Activate(Ship); }
        else if (key == Keys.Enter) Activate(draft is not null && FocusId == Field ? Accept : FocusId);
        else if (key == Keys.Left) applyMovementKey(3);
        else if (key == Keys.Right) applyMovementKey(1);
        else if (key == Keys.Up) applyMovementKey(0);
        else if (key == Keys.Down) applyMovementKey(2);
        else if (key == Keys.Space && draft is null && tab == PanelTab.Inventory && dialog == PanelDialog.None) Transfer(FocusId,1);
    }

    private void Back()
    {
        if (dialog == PanelDialog.None && ChestPanel) { BackChestStage(); return; }
        if (dialog == PanelDialog.None && tab > PanelTab.Settings) { Switch(PanelTab.Missions); return; }
        if (dialog == PanelDialog.None) { exitThisMenu(); return; }
        ReleaseDraft();
        dialog = PanelDialog.None;
        Layout(origin);
    }

    private void Open(PanelDialog next,int caller)
    {
        origin = caller;
        dialog = next;
        Layout(next is PanelDialog.Rename or PanelDialog.ChestName ? Field : Cancel);
        if (next is not (PanelDialog.Rename or PanelDialog.ChestName)) return;
        draft = new TextBox(Game1.content.Load<Texture2D>("LooseSprites\\textBox"),null,Game1.smallFont,Game1.textColor)
            { Width = 510, limitWidth = false, textLimit = 24, Text = next == PanelDialog.ChestName ? destination?.Name ?? "" : bot.Name };
        FocusDraft();
    }

    private void FocusDraft()
    {
        if (draft is null) return;
        draft.Selected = true;
#if !ROBOTICS_ANDROID
        if (!pad) return;
#endif
        if (Game1.textEntry is not null) return;
        Game1.showTextEntry(draft);
        ownedTextEntry = Game1.textEntry;
    }

    private void ReleaseDraft()
    {
        if (ownedTextEntry is not null && ReferenceEquals(ownedTextEntry, Game1.textEntry))
            Game1.closeTextEntry();
        if (draft is not null && ReferenceEquals(Game1.keyboardDispatcher.Subscriber, draft))
            draft.Selected = false;
        ownedTextEntry = null;
        draft = null;
    }

    protected override void cleanupBeforeExit()
    {
        ReleaseDraft();
        base.cleanupBeforeExit();
    }

    private Item? At(int id)
    {
        if (id == HatSlot) return RobotHat.Get(Game1.player.team,bot.Id);
        if (id < 0 || id >= 72) return null;
        var list = id < 36 ? cargo : Game1.player.Items;
        int index = id%36;
        return index < list.Count ? list[index] : null;
    }

    private bool Picked(int slot) => selection.TryGetValue(slot,out var item) && ReferenceEquals(item,At(slot)) && RobotCargo.Eligible(item);

    private void Transfer(int id,int amount)
    {
        if (id < 0 || id >= 72 || bot.Mission is not null || Game1.player.CursorSlotItem is not null) return;
        try
        {
            var pack = Game1.player.Items;
            int moved = id < 36 ? RobotCargo.Move(cargo,id,pack,Game1.player.MaxItems,amount)
                : RobotCargo.Move(pack,id-36,cargo,bot.Capacity,amount);
            if (moved > 0) { selection.Clear(); priceTick = null; }
            Game1.playSound(moved > 0 ? "dwop" : "cancel");
        }
        catch (Exception ex) { report(ex); Game1.showRedMessage(text("error.transfer")); }
    }

    private void Activate(int id)
    {
        priceTick = null;
        try { Act(id); }
        catch (Exception ex) { report(ex); Game1.showRedMessage(text("panel.changed")); }
    }

    private void Act(int id)
    {
        if (dialog != PanelDialog.None)
        {
            if (id == Cancel) { Back(); return; }
            if (id == Field && draft is not null) { FocusDraft(); return; }
            if (id != Accept) return;
            switch (dialog)
            {
                case PanelDialog.ChestName:
                    if (!SaveChestName(draft!.Text)) return;
                    break;
                case PanelDialog.Rename:
                    if (!bot.TryRename(draft!.Text)) { Game1.showRedMessage(text("ui.invalid")); return; }
                    renamed(); break;
                case PanelDialog.Ship:
                    if (confirmed.Any(p => !Picked(p.Key) || RobotCargo.Signature(At(p.Key)!) != p.Value)) { Back(); Game1.showRedMessage(text("panel.changed")); return; }
                    dispatch(confirmed);
                    if (bot.Mission is not null) selection.Clear();
                    break;
                case PanelDialog.Gift:
                    if (Villager is not null && giftItem is not null && ReferenceEquals(At(giftSlot),giftItem))
                        sendGift(Villager,giftSlot,giftSignature);
                    break;
                case PanelDialog.Recall: dispatch(confirmed); break;
                case PanelDialog.Dismantle:
                    if (!MayDismantle()) { Back(); return; }
                    dismantle(); return;
            }
            Back();
            return;
        }
        if (id == RecallMission) { Open(PanelDialog.Recall,id); return; }
        if (id >= ScrollStart) { ActivateScroll(id); return; }
        if (id >= 175 && id <= 182) { CommunityAction(id); return; }
        if (id >= 166 && id <= 174) { ShoppingAction(id); return; }
        if (id >= 150 && id <= 165) { LogisticsAction(id); return; }
        if (id >= TabStart && id < TabStart+3) { Switch((PanelTab)(id-TabStart)); return; }
        if (id < 72)
        {
            if (tab == PanelTab.Inventory) Transfer(id,int.MaxValue);
            else if (tab == PanelTab.Gifts && bot.Mission is null && GiftService.ItemAllowed(At(id)))
            { giftSlot = id; giftItem = At(id); }
            else if (tab == PanelTab.Settings && id >= 36) ChangeHat(id-36);
            else if (tab == PanelTab.Sale && bot.Mission is null && RobotCargo.Eligible(At(id)))
            {
                if (Picked(id)) selection.Remove(id); else selection[id] = At(id)!;
            }
            return;
        }
        switch (id)
        {
            case All:
                for (int i=0;i<36;i++) if (RobotCargo.Eligible(At(i))) selection[i]=At(i)!;
                break;
            case Clear: selection.Clear(); break;
            case Ship:
                if (bot.Mission is not null) { Open(PanelDialog.Recall,id); break; }
                confirmed = selection.Keys.Where(Picked).ToDictionary(i => i,i => RobotCargo.Signature(At(i)!));
                if (confirmed.Count == 0) { Game1.showRedMessage(text("mission.empty")); break; }
                Open(PanelDialog.Ship,id);
                break;
            case PreviousNpc: case NextNpc:
                if (villagers.Length != 0) villagerIndex = (villagerIndex+(id==NextNpc ? 1 : -1)+villagers.Length)%villagers.Length;
                break;
            case SendGift:
                if (bot.Mission is not null) { Open(PanelDialog.Recall,id); break; }
                if (Villager is null || giftItem is null || !ReferenceEquals(giftItem,At(giftSlot)) ||
                    !GiftService.Accepts(Game1.player,Villager,giftItem))
                { Game1.showRedMessage(text("mission.giftDenied")); break; }
                giftSignature = RobotCargo.Signature(giftItem);
                Open(PanelDialog.Gift,id);
                break;
            case Collect: collect(); break;
            case Collision: toggleCollision(); break;
            case RemoveHat: ChangeHat(-1); break;
            case HatSlot:
                choosingHat=!choosingHat;
                Layout(HatSlot);
                break;
            case Rename: Open(PanelDialog.Rename,id); break;
            case Mode: if (bot.Mission is null) toggle(); else Game1.showRedMessage(text("mission.active")); break;
            case Dismantle: if (MayDismantle()) Open(PanelDialog.Dismantle,id); break;
        }
    }

    private void ChangeHat(int slot)
    {
        if (Game1.player.CursorSlotItem is not null) return;
        if (slot < 0 && At(HatSlot) is null) { Focus(36); return; }
        if (RobotHat.Exchange(Game1.player.team,bot.Id,Game1.player.Items,Game1.player.MaxItems,slot))
            Game1.playSound("dwop");
        else Game1.showRedMessage(text(slot < 0 ? "hat.full" : "hat.only"));
    }

    private bool MayDismantle()
    {
        string? reason = bot.Mission is not null ? "mission.active" : cargo.Any(i => i is not null) ? "error.cargo" : RobotHat.Occupied(Game1.player.team,bot.Id) ? "hat.guard" : null;
        if (reason is null) return true;
        Game1.showRedMessage(text(reason));
        return false;
    }

#if ROBOTICS_ANDROID
    private bool singleItem;
    private bool ShowTransferMode => tab == PanelTab.Inventory && dialog == PanelDialog.None;
    private Rectangle TransferModeBounds => Box(265,12,145,58);
#endif
    public override void receiveLeftClick(int x,int y,bool playSound = true)
    {
        pad = showFocus = false;
#if ROBOTICS_ANDROID
        if (ShowTransferMode && TransferModeBounds.Contains(x,y)) { singleItem = !singleItem; return; }
#endif
        if (Box(766,12,40,44).Contains(x,y)) { Back(); return; }
        var hit = Slots.Find(c => c.bounds.Contains(x,y));
        if (HasScroll && ScrollArea.Contains(x,y))
        {
            dragging=true; moved=false; dragY=y; dragRemainder=0; pending=hit?.myID ?? -1;
            return;
        }
        if (hit is null) return;
        if (hit.myID < TabStart || hit.myID > TabStart+3) Focus(hit.myID);
#if ROBOTICS_ANDROID
        if (ShowTransferMode && singleItem && hit.myID is >= 0 and < 72) { Transfer(hit.myID,1); return; }
#endif
        Activate(hit.myID);
    }

    public override void receiveRightClick(int x,int y,bool playSound = true)
    {
        pad = showFocus = false;
        var target=Slots.Find(c=>c.bounds.Contains(x,y));
        if (dialog == PanelDialog.None && tab is PanelTab.Deposit or PanelTab.Withdraw && target?.myID >= ScrollStart)
            ChangeChestAmount(ScrollRow(target.myID),-1);
        if (tab == PanelTab.Inventory && dialog == PanelDialog.None) Transfer(Slots.Find(c => c.bounds.Contains(x,y))?.myID ?? -1,1);
    }

    public override void performHoverAction(int x,int y)
    {
        if (Game1.lastCursorMotionWasMouse && (x != Game1.getOldMouseX() || y != Game1.getOldMouseY()))
            pad = showFocus = false;
    }

    private void Label(SpriteBatch b,string label,Rectangle area,bool centered = false,Color? ink = null)
    {
        var size = Game1.smallFont.MeasureString(label);
        float zoom = Math.Min(scale,Math.Min(area.Width/Math.Max(1,size.X),area.Height/Math.Max(1,size.Y)));
        var offset = new Vector2(centered ? (area.Width-size.X*zoom)/2 : 0,(area.Height-size.Y*zoom)/2);
        b.DrawString(Game1.smallFont,label,area.Location.ToVector2()+offset,ink ?? Game1.textColor,0,Vector2.Zero,zoom,SpriteEffects.None,1);
    }

    private void Button(SpriteBatch b,Rectangle r,string label, bool active = false)
    {
        drawTextureBox(b,r.X,r.Y,r.Width,r.Height,active ? Color.Wheat : Color.White);
        r.Inflate(-(int)(8*scale),-(int)(4*scale));
        Label(b,label,r,true);
    }

    private void IconButton(SpriteBatch b, Rectangle bounds, string label, string icon, bool active = false)
    {
        drawTextureBox(b,bounds.X,bounds.Y,bounds.Width,bounds.Height,active ? Color.Wheat : Color.White);
        int inset = (int)(64*scale);
        ItemIcon(b,PreviewIcon(icon),new Rectangle(bounds.X+(int)(12*scale),bounds.Y,inset-(int)(20*scale),bounds.Height));
        Label(b,label,new Rectangle(bounds.X+inset,bounds.Y,bounds.Width-inset-(int)(12*scale),bounds.Height));
    }

    private void Surface(SpriteBatch b, Rectangle area, bool emphasized = false)
    {
        b.Draw(Game1.staminaRect, area, emphasized ? new Color(249,220,159) : new Color(255,236,193));
        Outline(b, area, new Color(183,130,78), Math.Max(1,(int)(2*scale)));
    }

    private readonly Dictionary<string,Item> previewIcons = new();

    private Item PreviewIcon(string id)
    {
        if (!previewIcons.TryGetValue(id,out var item))
            previewIcons[id] = item = ItemRegistry.Create(id);
        return item;
    }

    private void ItemIcon(SpriteBatch b, Item? item, Rectangle area)
    {
        if (item is null) return;
        int side = Math.Min(area.Width,area.Height);
        item.drawInMenu(b,area.Center.ToVector2()-new Vector2(side/2f),side/64f,1f,0.9f,
            StackDrawType.Hide,Color.White,true);
    }

    private void Outline(SpriteBatch b,Rectangle r,Color color,int thick)
    {
        b.Draw(Game1.staminaRect,new Rectangle(r.X,r.Y,r.Width,thick),color);
        b.Draw(Game1.staminaRect,new Rectangle(r.X,r.Bottom-thick,r.Width,thick),color);
        b.Draw(Game1.staminaRect,new Rectangle(r.X,r.Y,thick,r.Height),color);
        b.Draw(Game1.staminaRect,new Rectangle(r.Right-thick,r.Y,thick,r.Height),color);
    }

    private void Grid(SpriteBatch b,int start,int count)
    {
        var source = Game1.getSourceRectForStandardTileSheet(Game1.menuTexture,10);
        for (int id=start;id<start+count;id++)
        {
            var r = Bounds(id);
            var item = At(id);
            b.Draw(Game1.menuTexture,r,source,Color.White);
            if (item is not null)
                ItemIcon(b,item,r);
            if (item is StardewValley.Object obj && obj.Quality > 0)
            {
                var star = obj.Quality >= 4 ? new Rectangle(346,392,8,8) :
                    new Rectangle(338+(obj.Quality-1)*8,400,8,8);
                int side = Math.Max(7,(int)(18*scale));
                b.Draw(Game1.mouseCursors,new Rectangle(r.X+2,r.Bottom-side-2,side,side),star,Color.White);
            }
            if (item?.Stack > 1)
            {
                Rectangle amount = new Rectangle(r.Center.X-2,r.Center.Y,r.Width/2,r.Height/2);
                Label(b,item.Stack.ToString(),amount,true,Color.Maroon);
            }
            bool sale = tab == PanelTab.Sale;
            if ((tab == PanelTab.Settings && item is not StardewValley.Objects.Hat) || (id >= 36 && id-36 >= Game1.player.MaxItems) || (sale && !RobotCargo.Eligible(item)))
                b.Draw(Game1.staminaRect,r,Color.Black*.4f);
            if (tab == PanelTab.Gifts)
            {
                if (item is not null && !GiftService.ItemAllowed(item)) b.Draw(Game1.staminaRect,r,Color.Black*.4f);
                else if (bot.Mission?.Gift?.Slot == id || (bot.Mission is null && id==giftSlot && ReferenceEquals(item,giftItem)))
                { r.Inflate(-3,-3); Outline(b,r,Color.ForestGreen,3); }
            }
            if (sale && (bot.Mission is { } m ? RobotCargo.ReservedSlot(m,id,item) : Picked(id)))
            {
                r.Inflate(-3,-3);
                Outline(b,r,Color.ForestGreen,3);
            }
        }
    }

    private string Summary()
    {
        if (priceTick.HasValue && unchecked(Game1.ticks-priceTick.Value) < 30) return totals;
        var picked = selection.Keys.Where(Picked).Select(i=>At(i)!).ToArray();
        long units = picked.Sum(i=>(long)i.Stack);
        string estimate;
        try
        {
            long price = picked.Sum(i=>(long)i.Stack*i.sellToStorePrice(Game1.player.UniqueMultiplayerID));
            estimate = $"{price:N0}g";
        }
        catch (Exception)
        {
            // Third-party items may not supply a price without additional game context.
            estimate = "—";
        }
        totals = $"{text("panel.units")} {units}     {text("panel.estimate")} {estimate}";
        priceTick = Game1.ticks;
        return totals;
    }

    private string State => bot.Mission is { Gift: { } g } mGift ? text(mGift.Phase == MissionPhase.Returning ? "mission.Returning" :
        mGift.Failure is not null ? "gift.wait" : mGift.Phase == MissionPhase.Unloading ? "gift.hand" : g.Polls == 0 ? "gift.search" : "gift.go") :
        text(bot.Mission is { } m ? m.Failure is null ? "mission."+m.Phase : "mission.blockedLabel"
        : bot.Waiting ? "ui.waiting" : "ui.following");

    private string Caption(int id) => text(id switch
    {
        TabStart => "panel.inventory", TabStart+1 => "log.missions", TabStart+2 => "panel.settings",
        TabStart+3 => "gift.tab", SendGift => bot.Mission is null ? "gift.send" : "mission.cancel",
        All => "panel.all", Clear => "panel.clear", Ship => bot.Mission is null ? "mission.sell" : "mission.cancel",
        Collision => bot.PlayerCollision ? "collision.on" : "collision.off",
        Collect => bot.AutoCollect ? "collect.on" : "collect.off", Rename => "ui.edit", Mode => bot.Waiting ? "panel.follow" : "panel.wait", Dismantle => "panel.dismantle",
        Accept => "ui.confirm", _ => "ui.cancel"
    });

    public override void draw(SpriteBatch b)
    {
        if (viewportW != Game1.uiViewport.Width || viewportH != Game1.uiViewport.Height ||
            layoutMissionActive != (bot.Mission is not null)) Layout(FocusId);
        b.Draw(Game1.fadeToBlackRect,Game1.graphics.GraphicsDevice.Viewport.Bounds,Color.Black*.45f);
        drawTextureBox(b,xPositionOnScreen,yPositionOnScreen,width,height,Color.White);
        Surface(b,Box(25,10,734,65));
        b.Draw(robotSprite,Box(39,17,32,48),new Rectangle(0,48,16,24),Color.White);
        ItemIcon(b,At(HatSlot),Box(36,8,38,35));
        int titleWidth = 315;
#if ROBOTICS_ANDROID
        if (ShowTransferMode)
        {
            titleWidth = 180;
            Button(b, TransferModeBounds, text(singleItem ? "mobile.single" : "mobile.stack"));
        }
#endif
        Label(b,bot.Name,Box(86,12,titleWidth,32));
        Label(b,bot.Model,Box(86,45,titleWidth,28));
        Label(b,State,Box(426,13,231,33));
        Label(b,$"{bot.Battery}%",Box(664,13,81,33),true);
        var battery = Box(426,53,318,8);
        b.Draw(Game1.staminaRect,battery,new Color(124,89,57));
        battery.Width = (int)(battery.Width*Math.Clamp(bot.Battery/100f,0f,1f));
        if (battery.Width > 0) b.Draw(Game1.staminaRect,battery,new Color(78,135,68));
        Button(b,Box(766,12,40,44),"×");
        for (int i=0;i<3;i++)
            IconButton(b,Bounds(TabStart+i),Caption(TabStart+i),
                i == 0 ? "(BC)130" : i == 1 ? "(O)93" : "(O)335",
                i==(tab > PanelTab.Settings ? 1 : (int)tab));
        if (dialog != PanelDialog.None)
        {
            string question = dialog switch
            {
                PanelDialog.ChestName => text("log.name"),
                PanelDialog.Ship => text("mission.confirm").Replace("{count}",selection.Keys.Where(Picked).Sum(i=>(long)At(i)!.Stack).ToString()),
                PanelDialog.Gift => $"{text("gift.send")} 1 × {giftItem?.DisplayName} → {Villager?.displayName}?",
                PanelDialog.Recall => text("panel.recall"), PanelDialog.Dismantle => text("panel.removeQuestion"), _ => text("panel.name")
            };
            Label(b,question,Box(90,222,652,54),true);
            if (draft is not null) Button(b,Bounds(Field),draft.Text+"|");
            Button(b,Bounds(Accept),Caption(Accept));
            Button(b,Bounds(Cancel),Caption(Cancel));
        }
        else if (tab == PanelTab.Community) DrawCommunity(b);
        else if (tab == PanelTab.Shopping) DrawShopping(b);
        else if (tab is PanelTab.Missions or PanelTab.Deposit or PanelTab.Withdraw) DrawLogistics(b);
        else if (tab == PanelTab.Settings)
        {
            foreach (int id in new[] {Rename,Mode,Dismantle}) Button(b,Bounds(id),id == Rename ? text("panel.name") : Caption(id));
            DrawCheckbox(b,Collision,bot.PlayerCollision);
            DrawCheckbox(b,Collect,bot.AutoCollect);
            var slot = Bounds(HatSlot);
            var hat = At(HatSlot);
            drawTextureBox(b,slot.X,slot.Y,slot.Width,slot.Height,Color.White);
            ItemIcon(b,hat,Box(432,277,60,54));
            Label(b,hat?.DisplayName ?? text("hat.empty"),Box(500,278,283,50));
            int coal = CollectionService.Coal(cargo);
            bool paid = bot.CollectionPaidDay == Game1.Date.TotalDays;
            Surface(b,Box(420,339,380,59));
            ItemIcon(b,PreviewIcon("(O)382"),Box(427,343,44,50));
            Label(b,$"{text("collect.coal")}: {coal} | {text("collect.cost")}",Box(478,342,312,26));
            Label(b,$"{text("collect.autonomy")}: {coal / CollectionFuel.DailyCost + (paid ? 1 : 0)} {text("collect.days")}",Box(478,371,312,26));
            string status = !bot.AutoCollect ? "off" : bot.Mission is not null || bot.Waiting ? "paused" : !paid ? "fuel" : "ready";
            Label(b,text("collect.status."+status),Box(32,399,768,24));
            if (choosingHat)
            {
                Button(b,Bounds(RemoveHat),text("hat.remove"));
                Grid(b,36,36);
            }
        }
        else
        {
            Label(b,$"{text("ui.cargo")}   {cargo.Count(i=>i is not null)}/{bot.Capacity}",Box(32,142,760,33));
            if (showFocus && At(FocusId) is Item named)
                Label(b,named.DisplayName,Box(420,142,380,33),true);
            Grid(b,0,36);
            if (tab == PanelTab.Inventory)
            {
                Label(b,text("ui.backpack"),Box(32,381,750,36));
                Grid(b,36,36);
            }
            else if (tab == PanelTab.Gifts)
            {
                NPC? npc = bot.Mission?.Gift is { } g ? Game1.getCharacterFromName(g.Recipient) : Villager;
                DrawVillagers(b);
                string info = npc is null ? text("gift.none") : GiftService.Available(Game1.player,npc,giftItem) ? text("gift.available") : text("mission.giftDenied");
                Label(b,bot.Mission is null ? info : State,Box(32,532,516,30));
                Button(b,Bounds(SendGift),Caption(SendGift));
            }
            else
            {
                if (bot.Mission is null)
                {
                    Label(b,Summary(),Box(32,384,760,45));
                    Button(b,Bounds(All),Caption(All));
                    Button(b,Bounds(Clear),Caption(Clear));
                }
                else Label(b,State,Box(32,384,760,45));
                Button(b,Bounds(Ship),Caption(Ship));
            }
        }
        if (HasScroll) DrawScrollBar(b);
        Label(b,text(pad ? tab == PanelTab.Inventory && dialog == PanelDialog.None ? "panel.padInventory" : "panel.pad" : "panel.keys"),Box(32,628,768,28),true);
        if (showFocus && currentlySnappedComponent is { } focus && IsVisible(focus.myID)) Outline(b,focus.bounds,Color.DarkOrange,Math.Max(2,(int)(4*scale)));
        var hover = showFocus ? currentlySnappedComponent : Slots.Find(c=>c.bounds.Contains(Game1.getMouseX(),Game1.getMouseY()));
        if (!showFocus && hover is not null && At(hover.myID) is Item item) drawToolTip(b,item.getDescription(),item.DisplayName,item);

        drawMouse(b);
    }
}
