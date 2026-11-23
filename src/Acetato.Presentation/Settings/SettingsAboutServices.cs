using Acetato.Application.Abstractions;
using Acetato.Application.Welcome;

namespace Acetato.Presentation.Settings;

/// <summary>
/// Lo que necesita el bloque «Acerca de» de Ajustes (HU-33, HU-38): la versión, el
/// portapapeles, el reporte para soporte y la tarjeta de bienvenida. Van juntos para no
/// pasar de cinco parámetros (S107).
/// </summary>
/// <param name="AppInfo">Versión de Acetato.</param>
/// <param name="Clipboard">Portapapeles, para «Copiar versión».</param>
/// <param name="Reports">Arma el .zip de «Reportar problema».</param>
/// <param name="Welcome">La tarjeta de bienvenida, que abre «Ver bienvenida».</param>
public sealed record SettingsAboutServices(
    IAppInfo AppInfo, IClipboardWriter Clipboard, IProblemReportWriter Reports, WelcomeGuide Welcome);
