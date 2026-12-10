namespace StardewRobotics.Domain;

internal sealed class EventRecovery
{
    public bool Pending { get; private set; }

    public bool Observe(bool eventActive)
    {
        Pending |= eventActive;
        return eventActive;
    }

    public bool Take()
    {
        bool recover = Pending;
        Pending = false;
        return recover;
    }
}
