using System;
namespace StardewRobotics.Domain;
internal static class CollectionFuel
{
    public const int DailyCost = 5;
    public static bool Renew(FarmBot bot, int day, Func<bool> pay)
    {
        if (!bot.AutoCollect || day < 0) return false;
        if (bot.CollectionPaidDay == day) return true;
        if (bot.Mission is not null || !pay()) return false;
        bot.CollectionPaidDay = day;
        return true;
    }
}
