using System.Text.Json.Nodes;
using Acetato.Application.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Acetato.Infrastructure.Settings;

/// <summary>
/// Guarda si se pulsó «Entendido» en la tarjeta de bienvenida (HU-38) en la sección
/// <c>welcome</c> de %AppData%\Acetato\settings.json: <c>"welcome": { "seen": true }</c>,
/// sin tocar las demás secciones. Sin la sección (un archivo de antes de esta versión, o
/// ninguno) la tarjeta cuenta como no vista, así que quien ya usaba Acetato la ve una vez.
/// Un archivo ilegible tampoco se aparta ni se avisa: de eso se encarga el almacén de
/// atajos. Nunca lanza.
/// </summary>
public sealed class JsonWelcomeStore : IWelcomeStore
{
    /// <summary>Nombre de la sección en settings.json.</summary>
    public const string SectionKey = "welcome";

    private const string SeenKey = "seen";

    private readonly SettingsFile _file;

    /// <summary>Usa la carpeta de la app en %AppData%.</summary>
    public JsonWelcomeStore(ILogger<JsonWelcomeStore> logger)
        : this(SettingsFile.DefaultDirectory, logger)
    {
    }

    /// <summary>Usa <paramref name="directory"/> sin registro (tests).</summary>
    public JsonWelcomeStore(string directory)
        : this(directory, NullLogger<JsonWelcomeStore>.Instance)
    {
    }

    /// <summary>Usa <paramref name="directory"/> (los tests pasan una carpeta temporal).</summary>
    public JsonWelcomeStore(string directory, ILogger<JsonWelcomeStore> logger) =>
        _file = new SettingsFile(directory, logger);

    public bool WasSeen()
    {
        var section = _file.ReadRoot()?[SectionKey] as JsonObject;
        return section?[SeenKey] is JsonValue value && value.TryGetValue(out bool seen) && seen;
    }

    public void MarkSeen() => _file.WriteSection(SectionKey, new JsonObject { [SeenKey] = true });
}
