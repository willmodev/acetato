using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Acetato.Application.Abstractions;
using Acetato.Application.Subscription;
using Acetato.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Acetato.Infrastructure.Subscription;

/// <summary>
/// La nota de la suscripción (HU-40) en %AppData%\Acetato\subscription.dat, aparte de
/// settings.json. El JSON se cifra con la llave del usuario de Windows (DPAPI, alcance
/// del usuario actual): no se lee a simple vista y, si se edita a mano, ya no se puede
/// descifrar y cuenta como sin nota. Nunca lanza.
/// </summary>
public sealed partial class ProtectedSubscriptionCache : ISubscriptionCache
{
    private const string FileName = "subscription.dat";
    private const string TempSuffix = ".tmp";

    // Sal propia de Acetato: otra app del mismo usuario no descifra la nota por error.
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("Acetato.Subscription.v1");

    private readonly string _directory;
    private readonly ILogger<ProtectedSubscriptionCache> _logger;

    /// <summary>Usa la carpeta de la app en %AppData%.</summary>
    public ProtectedSubscriptionCache(ILogger<ProtectedSubscriptionCache> logger)
        : this(SettingsFile.DefaultDirectory, logger)
    {
    }

    /// <summary>Usa <paramref name="directory"/> sin registro (tests).</summary>
    public ProtectedSubscriptionCache(string directory)
        : this(directory, NullLogger<ProtectedSubscriptionCache>.Instance)
    {
    }

    /// <summary>Usa <paramref name="directory"/> (los tests pasan una carpeta temporal).</summary>
    public ProtectedSubscriptionCache(string directory, ILogger<ProtectedSubscriptionCache> logger)
    {
        _directory = directory;
        _logger = logger;
    }

    private string FilePath => Path.Combine(_directory, FileName);

    public CachedSubscription? Load()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                return null;
            }

            var json = ProtectedData.Unprotect(File.ReadAllBytes(FilePath), Entropy, DataProtectionScope.CurrentUser);
            return SubscriptionNoteCodec.Decode(json);
        }
        catch (Exception ex) when (IsFileProblem(ex) || IsContentProblem(ex))
        {
            LogLoadFailed(ex);
            return null;
        }
    }

    public void Save(CachedSubscription entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        try
        {
            var data = ProtectedData.Protect(SubscriptionNoteCodec.Encode(entry), Entropy, DataProtectionScope.CurrentUser);
            Directory.CreateDirectory(_directory);
            var temp = FilePath + TempSuffix;
            File.WriteAllBytes(temp, data);
            File.Move(temp, FilePath, overwrite: true);
        }
        catch (Exception ex) when (IsFileProblem(ex) || ex is CryptographicException)
        {
            LogSaveFailed(ex);
        }
    }

    // No se pudo abrir o escribir el archivo.
    private static bool IsFileProblem(Exception ex) => ex is IOException or UnauthorizedAccessException;

    // El archivo se abrió, pero no se descifra o no se entiende (dañado o editado a mano).
    private static bool IsContentProblem(Exception ex) =>
        ex is CryptographicException or JsonException or FormatException;

    [LoggerMessage(Level = LogLevel.Warning, Message = "No se pudo leer la nota de la suscripción; cuenta como sin nota")]
    private partial void LogLoadFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "No se pudo guardar la nota de la suscripción")]
    private partial void LogSaveFailed(Exception exception);
}
