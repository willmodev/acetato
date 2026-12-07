using Acetato.Application.Abstractions;
using Acetato.Domain;

namespace Acetato.Infrastructure.Subscription;

/// <summary>
/// Quien responde en la versión que va a la tienda hasta el SPEC 20 (HU-40): siempre
/// «activa», para no bloquear a nadie mientras la tienda no esté conectada. El SPEC 20
/// lo reemplaza por el adaptador de la Microsoft Store.
/// </summary>
public sealed class InterimSubscriptionSource : ISubscriptionSource
{
    public Task<SubscriptionStatus?> GetStatusAsync(CancellationToken cancellationToken) =>
        Task.FromResult<SubscriptionStatus?>(SubscriptionStatus.Active);

    public Task<SubscriptionStatus?> StartTrialAsync(CancellationToken cancellationToken) =>
        Task.FromResult<SubscriptionStatus?>(SubscriptionStatus.Active);
}
