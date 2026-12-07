using Acetato.Application.Abstractions;
using Acetato.Application.Subscription;
using Acetato.Domain;
using Acetato.Presentation.Subscription;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Acetato.Presentation.Tests;

/// <summary>Bloqueos de suscripción (HU-40) listos para los tests, con una fuente de mentira.</summary>
internal static class TestSubscription
{
    /// <summary>Un portero que ya respondió <paramref name="status"/>.</summary>
    public static SubscriptionGate Gate(SubscriptionStatus status)
    {
        var source = Substitute.For<ISubscriptionSource>();
        source.GetStatusAsync(Arg.Any<CancellationToken>()).Returns(status);
        var gate = new SubscriptionGate(source, Substitute.For<ISubscriptionCache>(), TimeProvider.System, NullLogger<SubscriptionGate>.Instance);
        // La fuente de mentira responde al instante: la tarea ya terminó.
        gate.RefreshAsync().GetAwaiter().GetResult();
        return gate;
    }

    /// <summary>Un bloqueo con la suscripción activa.</summary>
    public static SubscriptionLock Unlocked(IOverlayController? overlay = null, ISubscriptionPrompt? prompt = null) =>
        Lock(SubscriptionStatus.Active, overlay, prompt);

    /// <summary>Un bloqueo sin suscripción. La ventanita es de mentira: no abre nada en pantalla.</summary>
    public static SubscriptionLock Locked(IOverlayController? overlay = null, ISubscriptionPrompt? prompt = null) =>
        Lock(SubscriptionStatus.None, overlay, prompt);

    private static SubscriptionLock Lock(SubscriptionStatus status, IOverlayController? overlay, ISubscriptionPrompt? prompt) =>
        new(Gate(status), overlay ?? Substitute.For<IOverlayController>(), prompt ?? Substitute.For<ISubscriptionPrompt>());
}
