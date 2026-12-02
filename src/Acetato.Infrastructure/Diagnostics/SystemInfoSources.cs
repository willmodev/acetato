using Acetato.Application.Abstractions;

namespace Acetato.Infrastructure.Diagnostics;

/// <summary>
/// De dónde sale <c>sistema.txt</c> del reporte para soporte (HU-33): la versión y los
/// monitores. Van juntos para que el armado del reporte no pase de cinco parámetros (S107).
/// </summary>
/// <param name="AppInfo">Versión de Acetato.</param>
/// <param name="Monitors">Monitores conectados.</param>
public sealed record SystemInfoSources(IAppInfo AppInfo, IMonitorService Monitors);
