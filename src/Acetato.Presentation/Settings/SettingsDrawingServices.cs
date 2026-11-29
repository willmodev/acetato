using Acetato.Application.Abstractions;
using Acetato.Application.Drawing;

namespace Acetato.Presentation.Settings;

/// <summary>
/// Lo que necesita el bloque «Dibujo» de Ajustes (HU-27, HU-28): el estado del trazo y
/// dónde se guardan sus opciones. Van juntos para no pasar de cinco parámetros (S107).
/// </summary>
/// <param name="Settings">Estado del trazo, que aplica cada opción al momento.</param>
/// <param name="Preferences">Sección <c>drawing</c> de <c>settings.json</c>.</param>
public sealed record SettingsDrawingServices(IDrawingSettings Settings, IDrawingPreferencesStore Preferences);
