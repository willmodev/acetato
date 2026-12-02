using Acetato.Application.Localization;

namespace Acetato.Application.Abstractions;

/// <summary>
/// Recuerda la elección del bloque «Idioma» de Ajustes (HU-39). La implementación (la
/// sección <c>language</c> de settings.json) vive en Infrastructure. Nunca lanza.
/// </summary>
public interface ILanguageStore
{
    /// <summary>La elección guardada; sin sección o con un valor que no se entiende, <see cref="LanguageChoice.System"/>.</summary>
    public LanguageChoice Load();

    /// <summary>Guarda la elección sin tocar el resto del archivo.</summary>
    public void Save(LanguageChoice choice);
}
