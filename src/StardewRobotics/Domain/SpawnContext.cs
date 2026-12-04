namespace StardewRobotics.Domain;

internal sealed record SpawnContext(bool WorldReady, bool MainPlayer, bool Multiplayer, bool SessionLoaded,
    bool IsFarm, bool EventUp, bool WindowActive, bool Paused, bool HasMenu, bool DialogueUp, bool PlayerFree)
{
    // Keep permanent rejections ahead of focus and pause so requests cannot migrate to another context.
    public string? Blocker()
    {
        if (!WorldReady) return "world";
        if (!MainPlayer) return "player";
        if (Multiplayer) return "multiplayer";
        if (!SessionLoaded) return "session";
        if (!IsFarm) return "farm";
        if (EventUp) return "event";
        if (!WindowActive) return "focus";
        if (HasMenu) return "menu";
        if (DialogueUp) return "dialogue";
        if (Paused) return "pause";
        if (!PlayerFree) return "busy";
        return null;
    }

    public static bool CanWait(string? blocker) => blocker is "focus" or "pause" or "menu" or "dialogue" or "busy" or "event";
}
