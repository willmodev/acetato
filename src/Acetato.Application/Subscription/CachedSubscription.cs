using Acetato.Domain;

namespace Acetato.Application.Subscription;

/// <summary>
/// Una respuesta sobre la suscripción con el momento en que se confirmó (HU-40). Ese
/// momento decide, con <see cref="OfflineGrace"/>, si la nota todavía vale sin internet.
/// </summary>
public sealed record CachedSubscription(SubscriptionStatus Status, DateTimeOffset ConfirmedAt);
