namespace StardewRobotics.Domain;

internal sealed class SpawnQueue
{
    private string? name;
    private long expiresAt;
    public bool HasRequest => name is not null;

    public bool TryEnqueue(string requestedName, long now)
    {
        if (HasRequest) return false;
        name = requestedName;
        expiresAt = now + 60_000;
        return true;
    }

    public bool Cancel()
    {
        if (!HasRequest) return false;
        name = null;
        return true;
    }

    public bool Expire(long now) => now >= expiresAt && Cancel();

    // Caller handles a terminal rejection or placement exactly once, after removing the request.
    public string? TakeResolved(string? blocker)
    {
        if (SpawnContext.CanWait(blocker)) return null;
        string? result = name;
        name = null;
        return result;
    }
}
