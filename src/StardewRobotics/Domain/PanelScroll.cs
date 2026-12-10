using System;

namespace StardewRobotics.Domain;

internal static class PanelScroll
{
    public static int Clamp(int first, int count, int capacity) =>
        Math.Clamp(first, 0, Math.Max(0, count - capacity));

    public static int Reveal(int first, int row, int count, int capacity) =>
        Clamp(row < first ? row : Math.Max(first, row - capacity + 1), count, capacity);
}
