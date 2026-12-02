namespace Acetato.Application.Localization;

/// <summary>
/// Reglas sobre los nombres de idioma de Windows («es-CO», «en-US»…) para «Como Windows»
/// (HU-39). Solo compara texto: no crea culturas.
/// </summary>
public static class CultureNames
{
    private const string Spanish = "es";

    /// <summary>
    /// <c>true</c> para «es» y cualquier variante «es-*» (de España, de Colombia, de
    /// México…); <c>false</c> para el resto, incluido un nombre vacío.
    /// </summary>
    public static bool IsSpanish(string? cultureName) =>
        string.Equals(cultureName, Spanish, StringComparison.OrdinalIgnoreCase)
        || (cultureName?.StartsWith(Spanish + "-", StringComparison.OrdinalIgnoreCase) ?? false);
}
