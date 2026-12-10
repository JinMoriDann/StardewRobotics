using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewRobotics.Domain;
using StardewValley;
using StardewValley.Menus;

namespace StardewRobotics;

internal sealed partial class RobotMenu
{
    private const int ScrollStart = 1000, Columns = 12;
    private int firstRow, dragY, dragRemainder;
    private bool dragging, moved;
    private int pending = -1;
    private bool choosingHat;
    private int VisibleRows => tab == PanelTab.Gifts ? 3 : 6;
    private Rectangle ScrollArea => tab == PanelTab.Gifts ? Box(32,374,768,150) : Box(32,214,768,348);
    private bool HasScroll => dialog == PanelDialog.None &&
        tab is PanelTab.Shopping or PanelTab.Community or PanelTab.Gifts or PanelTab.Deposit or PanelTab.Withdraw;
    private List<(string Key,(Item Item,int Price) Offer)> offers = new();
    private List<(int Requirement,string? Heading)> bundleRows = new();
    private int ScrollCount => tab switch
    {
        PanelTab.Shopping => offers.Count,
        PanelTab.Community => bundleRows.Count,
        PanelTab.Gifts => villagers.Length,
        _ => ChestRows
    };

    private const int RemoveHat = 126;

    private Rectangle? ScrollControl(int id) => id switch
    {
        142 => Box(32,575,516,48),
        167 => Box(32,143,66,46), 168 => Box(732,143,68,46),
        173 => Box(455,586,168,38), 174 => Box(630,586,170,38),
        >=179 and <=182 => Box(32+(id-179)*192,574,186,48),
        _ => null
    };

    private void DrawVillagers(SpriteBatch b)
    {
        foreach (int row in VisibleScrollRows())
        {
            NPC npc = villagers[row];
            Rectangle rect = ScrollBounds(ScrollStart+row*Columns);
            Surface(b,rect,row==villagerIndex);
            if (npc.Portrait is { } portrait)
                b.Draw(portrait,new Rectangle(rect.X+3,rect.Y+2,rect.Height-4,rect.Height-4),
                    new Rectangle(0,0,64,64),Color.White);
            Label(b,npc.displayName,new Rectangle(rect.X+rect.Height,rect.Y,rect.Width-rect.Height,rect.Height));
        }
    }

    private void DrawCheckbox(SpriteBatch b,int id,bool enabled) =>
        Button(b,Bounds(id),(enabled ? "[x]  " : "[ ]  ")+Caption(id));

    private void BuildBundleRows()
    {
        bundleRows.Clear();
        foreach (var room in requirements.Select((value,index)=>(value,index)).GroupBy(r=>r.value.Area))
        {
            string roomName = CommunityCenterName(room.Key);
            foreach (var bundle in room.GroupBy(r=>r.value.Id))
            {
                var r = bundle.First().value;
                bundleRows.Add((-1,$"{roomName}  /  {r.Name}  ·  {r.Done}/{r.Required}"));
                foreach (var entry in bundle) bundleRows.Add((entry.index,null));
            }
        }
    }

    private static string CommunityCenterName(int room) =>
        StardewValley.Locations.CommunityCenter.getAreaDisplayNameFromNumber(room);

    private int ScrollRow(int id) => (id - ScrollStart) / Columns;
    private int ScrollColumn(int id) => (id - ScrollStart) % Columns;
    private bool IsVisible(int id) => id < ScrollStart ||
        ScrollRow(id) >= firstRow && ScrollRow(id) < firstRow + VisibleRows;

    private Rectangle ScrollBounds(int id)
    {
        var area = ScrollArea;
        int row = ScrollRow(id) - firstRow;
        int column = ScrollColumn(id);
        int count = tab == PanelTab.Shopping ? 3 : ChestPanel ? ChestColumns : 1;
        int rowHeight = area.Height / VisibleRows;
        int spacing = Math.Max(2,(int)(4*scale));
        int inner = area.Width - Math.Max(8,(int)(14*scale));
        int x = count == 3 ? (column == 0 ? 0 : inner - (3-column)*rowHeight) : column*inner/count;
        int w = count == 3 ? (column == 0 ? inner-2*rowHeight : rowHeight) : inner/count;
        return new Rectangle(area.X+x,area.Y+row*rowHeight,w-spacing,rowHeight-spacing);
    }

    private void ConfigureRows()
    {
        if (dialog != PanelDialog.None) return;
        if (tab == PanelTab.Settings)
        {
            if (!choosingHat) nav.Rows.RemoveAll(row=>row[0] is >=36 and <72);
            else nav.Rows.Insert(nav.Rows.FindIndex(row=>row[0] is >=36 and <72),new[]{RemoveHat});
            return;
        }
        if (!HasScroll) return;
        var tabs=nav.Rows[0];
        nav.Rows.Clear();
        nav.Rows.Add(tabs);
        if (tab == PanelTab.Shopping) nav.Rows.Add(new[]{167,168});
        if (tab == PanelTab.Gifts)
            for (int i=0;i<36;i+=12) nav.Rows.Add(Enumerable.Range(i,12).ToArray());
        for (int row=0;row<ScrollCount;row++)
        {
            if (tab == PanelTab.Community && bundleRows[row].Heading != null) continue;
            int count = tab == PanelTab.Shopping ? 3 : ChestPanel ? ChestColumns : 1;
            nav.Rows.Add(Enumerable.Range(ScrollStart+row*Columns,count).ToArray());
        }
        nav.Rows.Add(tab switch
        {
            PanelTab.Shopping=>new[]{173,174}, PanelTab.Community=>new[]{179,180,181,182},
            PanelTab.Gifts=>new[]{PanelNavigation.SendGift}, _=>ChestFooter
        });
    }

    private void Scroll(int delta)
    {
        if (!HasScroll) return;
        int next = PanelScroll.Clamp(firstRow+delta,ScrollCount,VisibleRows);
        if (next==firstRow) return;
        firstRow=next;
        showFocus=false;
        PositionSlots();
    }

    private void PositionSlots()
    {
        foreach (var slot in Slots)
            if (slot.myID>=ScrollStart)
                slot.bounds=IsVisible(slot.myID) ? ScrollBounds(slot.myID) : Rectangle.Empty;
    }

    public override void receiveScrollWheelAction(int direction)
    {
        if (HasScroll) Scroll(-Math.Sign(direction));
    }

    public override void leftClickHeld(int x,int y)
    {
        if (!dragging) return;
        dragRemainder += dragY-y;
        dragY=y;
        int height=Math.Max(1,ScrollArea.Height/VisibleRows);
        int rows=dragRemainder/height;
        if (Math.Abs(dragRemainder)>Math.Max(3,(int)(8*scale))) moved=true;
        if (rows==0) return;
        dragRemainder%=height;
        Scroll(rows);
    }

    public override void releaseLeftClick(int x,int y)
    {
        if (!dragging) return;
        dragging=false;
        if (!moved && pending>=0 && Slots.Any(s=>s.myID==pending && s.bounds.Contains(x,y)))
        {
            Focus(pending);
            Activate(pending);
        }
        pending=-1;
    }

    private void DrawScrollBar(SpriteBatch b)
    {
        if (ScrollCount<=VisibleRows) return;
        var area=ScrollArea;
        int width=Math.Max(4,(int)(8*scale));
        var track=new Rectangle(area.Right-width,area.Y,width,area.Height);
        b.Draw(Game1.staminaRect,track,new Color(182,132,86));
        int thumb=Math.Max(width,track.Height*VisibleRows/ScrollCount);
        track.Y+=(track.Height-thumb)*firstRow/(ScrollCount-VisibleRows);
        track.Height=thumb;
        b.Draw(Game1.staminaRect,track,new Color(112,66,36));
    }

    private IEnumerable<int> VisibleScrollRows() =>
        Enumerable.Range(firstRow,Math.Min(VisibleRows,Math.Max(0,ScrollCount-firstRow)));

    private void ItemRow(SpriteBatch b,Rectangle rect,Item item,string detail,bool selected)
    {
        Surface(b,rect,selected);
        int side=rect.Height;
        ItemIcon(b,item,new Rectangle(rect.X,rect.Y,side,side));
        Label(b,item.DisplayName,new Rectangle(rect.X+side,rect.Y,rect.Width-side-4,rect.Height/2));
        Label(b,detail,new Rectangle(rect.X+side,rect.Center.Y,rect.Width-side-4,rect.Height/2));
    }

    private void ActivateScroll(int id)
    {
        int row=ScrollRow(id), col=ScrollColumn(id);
        if (!IsVisible(id) || row>=ScrollCount) return;
        switch (tab)
        {
            case PanelTab.Shopping:
                if (bot.Mission != null) return;
                var (key,offer)=offers[row];
                basket[key]=Math.Clamp(basket.GetValueOrDefault(key)+(col==1?-1:1),0,999);
                break;
            case PanelTab.Community:
                requirementIndex=bundleRows[row].Requirement;
                if (requirementIndex>=0) CommunityAction(178);
                break;
            case PanelTab.Gifts: villagerIndex=row; break;
            default: ActivateChestRow(row,col); break;
        }
    }
}
