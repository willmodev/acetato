using System.IO;
using System.Security;
using Acetato.Application.Abstractions;
using Acetato.Application.Startup;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;

namespace Acetato.Infrastructure.Startup;

/// <summary>
/// «Abrir al iniciar Windows» (HU-37) con la lista de arranque del usuario en el registro:
/// el valor <c>Acetato</c> en <c>HKCU\Software\Microsoft\Windows\CurrentVersion\Run</c>
/// abre <c>"…\Acetato.exe" --background</c>. No pide permisos de administrador.
/// El Administrador de tareas guarda aparte, en <c>…\Explorer\StartupApproved\Run</c>, si
/// el usuario lo desactivó; encenderlo desde Ajustes borra esa marca.
/// </summary>
public sealed partial class RegistryStartupRegistration : IStartupRegistration
{
    /// <summary>Clave base de la lista real del usuario: <c>HKCU\Software</c>.</summary>
    public const string UserSoftwareKey = "Software";

    /// <summary>Nombre del valor en la lista de arranque.</summary>
    public const string ValueName = "Acetato";

    private const string RunSubKey = @"Microsoft\Windows\CurrentVersion\Run";
    private const string ApprovedSubKey = @"Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";

    // En la marca del Administrador de tareas, un primer byte impar es «Deshabilitado».
    private const byte DisabledBit = 0x01;

    private readonly string _runKey;
    private readonly string _approvedKey;
    private readonly string _command;
    private readonly ILogger _logger;

    /// <summary>
    /// <paramref name="baseKey"/> es la clave de <c>HKCU</c> bajo la que están las listas:
    /// <see cref="UserSoftwareKey"/> en la app y una clave de prueba en los tests, que así
    /// nunca tocan la lista real. <paramref name="executablePath"/> es el Acetato.exe a abrir.
    /// </summary>
    public RegistryStartupRegistration(string baseKey, string executablePath, ILogger<RegistryStartupRegistration> logger)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(executablePath);
        _runKey = Path.Combine(baseKey, RunSubKey);
        _approvedKey = Path.Combine(baseKey, ApprovedSubKey);
        _command = CommandFor(executablePath);
        _logger = logger;
    }

    /// <summary>
    /// La lista real del usuario, con el Acetato.exe de la carpeta de la app. No usa la
    /// dirección del proceso: al depurar el proceso es dotnet.exe, y Windows abriría ese.
    /// </summary>
    public static RegistryStartupRegistration ForCurrentUser(ILogger<RegistryStartupRegistration> logger) =>
        new(UserSoftwareKey, Path.Combine(AppContext.BaseDirectory, "Acetato.exe"), logger);

    /// <summary>Lo que Windows ejecuta al iniciar sesión: la dirección entre comillas y el argumento.</summary>
    public static string CommandFor(string executablePath) =>
        $"\"{executablePath}\" {LaunchArguments.Background}";

    public bool IsEnabled => TryRead(() => ReadCommand() is not null && !IsDisabledInTaskManager());

    public bool TryEnable() => TryWrite("encender", () =>
    {
        WriteCommand();
        ClearTaskManagerMark();
    });

    public bool TryDisable() => TryWrite("apagar", () =>
    {
        using (var run = Registry.CurrentUser.OpenSubKey(_runKey, writable: true))
        {
            run?.DeleteValue(ValueName, throwOnMissingValue: false);
        }

        ClearTaskManagerMark();
    });

    public void RefreshPath()
    {
        string? current = TryRead(ReadCommand);
        if (current is null || string.Equals(current, _command, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (TryWrite("corregir la dirección de", WriteCommand))
        {
            LogPathRefreshed();
        }
    }

    private string? ReadCommand()
    {
        using var run = Registry.CurrentUser.OpenSubKey(_runKey);
        return run?.GetValue(ValueName) as string;
    }

    private void WriteCommand()
    {
        using var run = Registry.CurrentUser.CreateSubKey(_runKey, writable: true);
        run.SetValue(ValueName, _command, RegistryValueKind.String);
    }

    private bool IsDisabledInTaskManager()
    {
        using var approved = Registry.CurrentUser.OpenSubKey(_approvedKey);
        return approved?.GetValue(ValueName) is byte[] { Length: > 0 } mark && (mark[0] & DisabledBit) != 0;
    }

    private void ClearTaskManagerMark()
    {
        using var approved = Registry.CurrentUser.OpenSubKey(_approvedKey, writable: true);
        approved?.DeleteValue(ValueName, throwOnMissingValue: false);
    }

    // Una lectura que falla cuenta como «no está»: Ajustes lo muestra apagado.
    private T? TryRead<T>(Func<T> read)
    {
        try
        {
            return read();
        }
        catch (Exception ex) when (IsRegistryRefusal(ex))
        {
            LogReadFailed(ex);
            return default;
        }
    }

    // Un antivirus o una política de la empresa puede impedir el cambio (HU-32).
    private bool TryWrite(string action, Action write)
    {
        try
        {
            write();
            return true;
        }
        catch (Exception ex) when (IsRegistryRefusal(ex))
        {
            LogWriteFailed(ex, action);
            return false;
        }
    }

    private static bool IsRegistryRefusal(Exception ex) =>
        ex is UnauthorizedAccessException or SecurityException or IOException;

    [LoggerMessage(Level = LogLevel.Warning, Message = "Windows no dejó {Action} «Abrir al iniciar Windows»")]
    private partial void LogWriteFailed(Exception exception, string action);

    [LoggerMessage(Level = LogLevel.Warning, Message = "No se pudo leer la lista de arranque de Windows")]
    private partial void LogReadFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Information, Message = "Se corrigió la dirección de Acetato en la lista de arranque")]
    private partial void LogPathRefreshed();
}
