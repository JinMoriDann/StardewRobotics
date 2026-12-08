using System;
using System.Collections.Generic;

namespace StardewRobotics.Domain;

internal sealed class PushContact
{
    private readonly Dictionary<Guid, (long Start, long Last, int Tick)> contacts = new();

    public void Clear() => contacts.Clear();
    public void Forget(Guid id) => contacts.Remove(id);

    public bool Blocks(FarmBot bot, long now, int tick)
    {
        Guid id = bot.Id;
        if (!bot.PlayerCollision)
        {
            Forget(id);
            return false;
        }

        if (!contacts.TryGetValue(id, out var contact) || unchecked(tick - contact.Tick) > 1 || now - contact.Last > 150)
            contact.Start = now;
        contacts[id] = (contact.Start, now, tick);
        return now - contact.Start < 500;
    }
}
