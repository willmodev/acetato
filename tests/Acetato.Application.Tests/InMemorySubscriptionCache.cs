using Acetato.Application.Abstractions;
using Acetato.Application.Subscription;

namespace Acetato.Application.Tests;

/// <summary>Libreta de mentira: guarda la nota en memoria.</summary>
internal sealed class InMemorySubscriptionCache : ISubscriptionCache
{
    public CachedSubscription? Entry { get; set; }

    public CachedSubscription? Load() => Entry;

    public void Save(CachedSubscription entry) => Entry = entry;
}
