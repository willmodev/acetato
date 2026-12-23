using Acetato.Domain;

namespace Acetato.Application.Abstractions;

/// <summary>
/// Quien sabe responder «¿tiene suscripción?» (HU-40). Hoy responde el interruptor de
/// desarrollo o una respuesta fija; en el SPEC 20, la Microsoft Store. Las
/// implementaciones viven en Infrastructure y nunca lanzan: si no pueden preguntar,
/// devuelven <c>null</c> y lo anotan en el registro.
/// </summary>
public interface ISubscriptionSource
{
    /// <summary>El estado actual, o <c>null</c> si no se pudo preguntar.</summary>
    public Task<SubscriptionStatus?> GetStatusAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Abre el pago de la prueba y devuelve el estado que queda, o <c>null</c> si no se pudo
    /// preguntar.
    /// </summary>
    public Task<SubscriptionStatus?> StartTrialAsync(CancellationToken cancellationToken);
}
