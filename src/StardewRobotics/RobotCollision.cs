using System;
using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;

namespace StardewRobotics;

internal static class RobotCollision
{
    private static Func<GameLocation, Rectangle, bool> blocks = null!;
    private static bool moving;

    public static void Install(string id, Func<GameLocation, Rectangle, bool> test)
    {
        blocks = test;
        var patch = new Harmony(id);
        HarmonyMethod Hook(string name) => new(typeof(RobotCollision), name);
        patch.Patch(AccessTools.Method(typeof(Farmer), nameof(Farmer.MovePosition)),
            prefix: Hook(nameof(Begin)), finalizer: Hook(nameof(End)));
        var args = new[] { typeof(Rectangle), typeof(xTile.Dimensions.Rectangle), typeof(bool),
            typeof(int), typeof(bool), typeof(Character) };
        patch.Patch(AccessTools.Method(typeof(GameLocation), nameof(GameLocation.isCollidingPosition), args),
            postfix: Hook(nameof(AfterCollision)));
    }

    private static void Begin(Farmer __instance, out bool __state)
    {
        __state = moving;
        moving = ReferenceEquals(__instance, Game1.player);
    }

    private static void End(bool __state) => moving = __state;

    private static void AfterCollision(GameLocation __instance, Rectangle position, bool isFarmer,
        Character character, ref bool __result)
    {
        if (!__result && moving && isFarmer && ReferenceEquals(character, Game1.player))
            __result = blocks(__instance, position);
    }
}
