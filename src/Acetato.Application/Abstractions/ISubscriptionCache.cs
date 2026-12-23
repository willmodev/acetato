using Acetato.Application.Subscription;

namespace Acetato.Application.Abstractions;

/// <summary>
/// La nota con la última respuesta sobre la suscripción (HU-40), para usar Acetato sin
/// internet. La implementación (un archivo cifrado aparte de settings.json) vive en
/// Infrastructure. Nunca lanza.
/// </summary>
public interface ISubscriptionCache
{
    /// <summary>La última nota, o <c>null</c> si no hay archivo o no se puede leer.</summary>
    public CachedSubscription? Load();

    /// <summary>Reemplaza la nota guardada.</summary>
    public void Save(CachedSubscription entry);
}
