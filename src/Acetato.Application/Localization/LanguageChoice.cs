namespace Acetato.Application.Localization;

/// <summary>
/// Lo que el usuario eligió en el bloque «Idioma» de Ajustes (HU-39). No siempre coincide
/// con el idioma que se muestra: <see cref="System"/> depende del idioma de Windows.
/// </summary>
public enum LanguageChoice
{
    /// <summary>«Como Windows»: español si Windows está en español, inglés si no.</summary>
    System,

    /// <summary>«Español», siempre.</summary>
    Spanish,

    /// <summary>«English», siempre.</summary>
    English,
}
