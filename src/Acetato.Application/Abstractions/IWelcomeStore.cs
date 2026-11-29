namespace Acetato.Application.Abstractions;

/// <summary>
/// Recuerda si ya se pulsó «Entendido» en la tarjeta de bienvenida (HU-38). La
/// implementación (la sección <c>welcome</c> de settings.json) vive en Infrastructure.
/// Nunca lanza: sin la sección, o con el archivo dañado, la tarjeta cuenta como no vista.
/// </summary>
public interface IWelcomeStore
{
    /// <summary><c>true</c> si ya se pulsó «Entendido» alguna vez.</summary>
    public bool WasSeen();

    /// <summary>Guarda que se pulsó «Entendido», sin tocar el resto del archivo.</summary>
    public void MarkSeen();
}
