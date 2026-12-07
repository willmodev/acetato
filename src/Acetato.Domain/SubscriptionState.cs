namespace Acetato.Domain;

/// <summary>
/// Las tres respuestas posibles a «¿tiene suscripción?» (HU-40): ninguna, en prueba
/// o activa. Solo la prueba y la activa dejan usar Acetato.
/// </summary>
public enum SubscriptionState
{
    None,
    Trial,
    Active,
}
