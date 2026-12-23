namespace Acetato.Domain;

/// <summary>
/// La respuesta completa sobre la suscripción (HU-40). <see cref="TrialEndsOn"/> solo
/// acompaña a <see cref="SubscriptionState.Trial"/>, y puede faltar si quien responde
/// no da la fecha de fin.
/// </summary>
public sealed record SubscriptionStatus(SubscriptionState State, DateOnly? TrialEndsOn)
{
    /// <summary>Sin suscripción ni prueba: Acetato queda bloqueado.</summary>
    public static SubscriptionStatus None { get; } = new(SubscriptionState.None, TrialEndsOn: null);

    /// <summary>Suscripción pagada.</summary>
    public static SubscriptionStatus Active { get; } = new(SubscriptionState.Active, TrialEndsOn: null);

    /// <summary>Prueba que termina en <paramref name="endsOn"/>.</summary>
    public static SubscriptionStatus Trial(DateOnly? endsOn) => new(SubscriptionState.Trial, endsOn);

    /// <summary>Verdadero en prueba o con la suscripción activa.</summary>
    public bool IsUnlocked => State is SubscriptionState.Trial or SubscriptionState.Active;
}
