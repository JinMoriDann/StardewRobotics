using System;

namespace StardewRobotics.Domain;

public static class GiftFriendship
{
    // Stardew Valley 1.6 receiveGift's base points; changeFriendship applies
    // the owner's book bonus, relationship caps and other native rules.
    public static int Points(int taste,int quality,bool birthday,bool spouse)
    {
        float multiplier = (birthday ? 8f : 1f) / (spouse ? 2f : 1f);
        float qualityMultiplier = quality switch { 1 => 1.1f, 2 => 1.25f, 4 => 1.5f, _ => 1f };
        return taste switch
        {
            7 => Math.Min(750,(int)(250f * multiplier)),
            0 => (int)(80f * multiplier * qualityMultiplier),
            2 => (int)(45f * multiplier * qualityMultiplier),
            6 => (int)(-40f * multiplier),
            4 => (int)(-20f * multiplier),
            _ => (int)(20f * multiplier)
        };
    }
}
