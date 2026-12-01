using System.Text.Json.Nodes;
using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Acetato.Infrastructure.Settings;

/// <summary>
/// Guarda la elección del bloque «Idioma» (HU-39) en la sección <c>language</c> de
/// %AppData%\Acetato\settings.json: <c>"language": { "choice": "en" }</c>, sin tocar las
/// demás secciones. Los valores son <c>"system"</c>, <c>"es"</c> y <c>"en"</c>. Sin la
/// sección (un archivo de antes de esta versión, o ninguno) o con un valor que no se
/// entiende, cuenta como «Como Windows»: quien ya usaba Acetato con Windows en español lo
/// sigue viendo en español. Nunca lanza.
/// </summary>
public sealed class JsonLanguageStore : ILanguageStore
{
    /// <summary>Nombre de la sección en settings.json.</summary>
    public const string SectionKey = "language";

    private const string ChoiceKey = "choice";

    private static readonly Dictionary<LanguageChoice, string> Values = new()
    {
        [LanguageChoice.System] = "system",
        [LanguageChoice.Spanish] = "es",
        [LanguageChoice.English] = "en",
    };

    private readonly SettingsFile _file;

    /// <summary>Usa la carpeta de la app en %AppData%.</summary>
    public JsonLanguageStore(ILogger<JsonLanguageStore> logger)
        : this(SettingsFile.DefaultDirectory, logger)
    {
    }

    /// <summary>Usa <paramref name="directory"/> sin registro (tests).</summary>
    public JsonLanguageStore(string directory)
        : this(directory, NullLogger<JsonLanguageStore>.Instance)
    {
    }

    /// <summary>Usa <paramref name="directory"/> (los tests pasan una carpeta temporal).</summary>
    public JsonLanguageStore(string directory, ILogger<JsonLanguageStore> logger) =>
        _file = new SettingsFile(directory, logger);

    public LanguageChoice Load()
    {
        var section = _file.ReadRoot()?[SectionKey] as JsonObject;
        if (section?[ChoiceKey] is not JsonValue value || !value.TryGetValue(out string? text))
        {
            return LanguageChoice.System;
        }

        // Un valor que no está en la lista da el par vacío, cuya clave es System.
        return Values.FirstOrDefault(pair => string.Equals(pair.Value, text, StringComparison.Ordinal)).Key;
    }

    public void Save(LanguageChoice choice) =>
        _file.WriteSection(SectionKey, new JsonObject { [ChoiceKey] = Values[choice] });
}
