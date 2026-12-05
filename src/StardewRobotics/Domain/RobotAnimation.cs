using System;

namespace StardewRobotics.Domain;

internal readonly record struct RobotPose(int Frame, int BodyY, int HeadX, int HeadY);

// Pixel-aligned presentation only: never feeds back into movement or save data.
internal static class RobotAnimation
{
    public static RobotPose Sample(double gait, bool walking, double seconds, uint seed)
    {
        if (walking)
        {
            // Longer alternating strides, brief planted transitions; tied to distance, not FPS.
            int phase = (int)(Math.Max(0, gait) * 8 % 8);
            int frame = phase is 1 or 2 or 3 ? 1 : phase is 5 or 6 or 7 ? 2 : 0;
            return new(frame, 0, 0, 0);
        }

        // Brief curious glances, separated by long rests. Each robot has its own phase.
        double idle = (Math.Max(0, seconds) + seed % 4096 / 4096d * 9) % 9;
        int direction = (seed & 1) == 0 ? 1 : -1;
        int headX = idle >= 6.2 && idle < 6.65 ? direction
            : idle >= 7.05 && idle < 7.5 ? -direction : 0;
        int headY = idle >= 6 && idle < 7.7 ? -1 : 0;
        return new(0, 0, headX, headY);
    }
}

internal enum RobotGesture { Sale, Gift }
internal readonly record struct TransactionPose(bool Active, float Lift, float Reach, float Alpha, int HeadY);
internal static class RobotTransactionAnimation
{
    public const double Duration = 1.2;
    public static TransactionPose Sample(double age, RobotGesture kind)
    {
        if (age < 0 || age >= Duration) return default;
        float t = (float)(age / Duration);
        float arc = MathF.Sin(t * MathF.PI);
        return new(true, arc * (kind == RobotGesture.Gift ? 18 : 10),
            t * (kind == RobotGesture.Gift ? 20 : 32), Math.Min(1, (1-t)*4),
            t >= .3f && t < .65f ? 1 : 0);
    }
}
