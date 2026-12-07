using System.ComponentModel;
using System.Diagnostics;
using Acetato.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace Acetato.Infrastructure.Links;

/// <summary>
/// Abre una página web con el navegador predeterminado de Windows (HU-40). El shell
/// resuelve la dirección, así que hace falta <c>UseShellExecute</c>. Solo acepta
/// direcciones https. Si Windows no puede abrirla, lo anota y no hace nada más.
/// </summary>
public sealed partial class ShellWebLinkLauncher : IWebLinkLauncher
{
    private readonly ILogger<ShellWebLinkLauncher> _logger;

    public ShellWebLinkLauncher(ILogger<ShellWebLinkLauncher> logger) => _logger = logger;

    public void Open(Uri address)
    {
        ArgumentNullException.ThrowIfNull(address);
        if (!address.IsAbsoluteUri || !string.Equals(address.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal))
        {
            throw new ArgumentException("Solo se abren direcciones https", nameof(address));
        }

        try
        {
            using var process = Process.Start(new ProcessStartInfo(address.AbsoluteUri) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
        {
            LogOpenFailed(ex, address.Host);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Windows no pudo abrir el navegador en {Host}")]
    private partial void LogOpenFailed(Exception exception, string host);
}
