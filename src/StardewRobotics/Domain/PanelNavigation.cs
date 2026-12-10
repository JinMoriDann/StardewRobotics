using System;
using System.Collections.Generic;
using System.Linq;

namespace StardewRobotics.Domain;

internal enum PanelTab { Inventory, Missions, Settings, Sale, Gifts, Deposit, Withdraw, Shopping, Community }
internal enum PanelDialog { None, Rename, Ship, Recall, Dismantle, Gift, ChestName }

internal sealed class PanelNavigation
{
    public const int TabStart = 100, All = 110, Clear = 111, Ship = 112, Rename = 120, Mode = 121, Dismantle = 122, HatSlot = 123, Collect = 124, Collision = 125,
        PreviousNpc = 140, NextNpc = 141, SendGift = 142, Field = 130, Accept = 131, Cancel = 132;
    public const int RecallMission = 183, PreviewStart = 200, PreviewCount = 8;
    public List<int[]> Rows { get; } = new();

    public PanelNavigation(PanelTab tab, PanelDialog dialog, int backpackSize, bool active, int previews = 0)
    {
        if (dialog != PanelDialog.None)
        {
            if (dialog is PanelDialog.Rename or PanelDialog.ChestName) Rows.Add(new[] { Field });
            Rows.Add(new[] { Accept,Cancel });
            return;
        }
        Rows.Add(new[] {TabStart,TabStart+1,TabStart+2});
        if (tab == PanelTab.Missions)
        {
            Rows.Add(new[]{150,151}); Rows.Add(new[]{152,153}); Rows.Add(new[]{166,175});
            if (active) Rows.Add(new[]{RecallMission});
            return;
        }
        if (tab == PanelTab.Community)
        {
            Rows.Add(new[]{176,177}); Rows.Add(new[]{178,179}); Rows.Add(new[]{180,181}); Rows.Add(new[]{182});
            AddPreviews();
            return;
        }
        if (tab == PanelTab.Shopping)
        {
            for (int id=167; id<=173; id+=2) Rows.Add(new[]{id,id+1});

            AddPreviews();
            return;
        }
        if (tab is PanelTab.Deposit or PanelTab.Withdraw)
        {
            Rows.Add(new[]{154,155}); Rows.Add(new[]{156,157,158}); Rows.Add(new[]{159,160});
            Rows.Add(new[]{161,162,163}); Rows.Add(new[]{164,165});
            AddPreviews();
            return;
        }
        if (tab == PanelTab.Settings)
        {
            Rows.Add(new[] {Collision});
            Rows.Add(new[] {Rename,Mode});
            Rows.Add(new[] {Dismantle,HatSlot});
            Rows.Add(new[] {Collect});
            for (int i=0; i<Math.Clamp(backpackSize,0,36); i+=12)
                Rows.Add(Enumerable.Range(36+i,Math.Min(12,backpackSize-i)).ToArray());
            return;
        }
        int slots = 36 + (tab == PanelTab.Inventory ? Math.Clamp(backpackSize,0,36) : 0);
        for (int slot = 0; slot < slots; slot += 12)
            Rows.Add(Enumerable.Range(slot,Math.Min(12,slots-slot)).ToArray());
        if (tab == PanelTab.Gifts)
        {
            if (!active) Rows.Add(new[] {PreviousNpc,NextNpc});
            Rows.Add(new[] {SendGift});
        }
        if (tab == PanelTab.Sale) Rows.Add(active ? new[] { Ship } : new[] { All,Clear,Ship });

        void AddPreviews()
        {
            if (previews > 0) Rows.Add(Enumerable.Range(PreviewStart,Math.Min(PreviewCount,previews)).ToArray());
        }
    }

    public int Neighbor(int id,int direction)
    {
        for (int r = 0; r < Rows.Count; r++)
        {
            int col = Array.IndexOf(Rows[r],id);
            if (col < 0) continue;
            if (direction == 1 || direction == 3)
                return Rows[r][Math.Clamp(col + (direction == 1 ? 1 : -1),0,Rows[r].Length-1)];
            int row = Math.Clamp(r + (direction == 0 ? -1 : 1),0,Rows.Count-1);
            int index = (2*col+1)*Rows[row].Length/(2*Rows[r].Length);
            return Rows[row][index];
        }
        return id;
    }
}
