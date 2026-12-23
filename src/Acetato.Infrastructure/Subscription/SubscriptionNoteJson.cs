namespace Acetato.Infrastructure.Subscription;

/// <summary>
/// La nota de la suscripción tal como va, ya descifrada, dentro de subscription.dat
/// (HU-40): <c>{ "state": "trial", "trialEndsOn": "2026-12-15", "confirmedAt": "2026-12-08T09:00:00-05:00" }</c>.
/// </summary>
internal sealed record SubscriptionNoteJson(string? State, string? TrialEndsOn, string? ConfirmedAt);
