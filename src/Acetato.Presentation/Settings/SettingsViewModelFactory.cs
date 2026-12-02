using Acetato.Application.Abstractions;
using Acetato.Application.Hotkeys;
using Acetato.Presentation.ViewModels;

namespace Acetato.Presentation.Settings;

/// <summary>
/// Crea el ViewModel de Ajustes con lo que necesita cada bloque: Idioma (HU-39), Inicio (HU-37), atajos
/// (HU-21), Dibujo (HU-27) y Acerca de (HU-33). Aparte de <see cref="SettingsWindowLauncher"/> para que
/// ninguno pase de cinco parámetros (S107).
/// </summary>
public sealed class SettingsViewModelFactory
{
    private readonly HotkeyCoordinator _coordinator;
    private readonly IWindowDragHandler _dragHandler;
    private readonly SettingsDrawingServices _drawing;
    private readonly SettingsGeneralServices _general;
    private readonly SettingsAboutServices _about;

    public SettingsViewModelFactory(
        HotkeyCoordinator coordinator,
        IWindowDragHandler dragHandler,
        SettingsDrawingServices drawing,
        SettingsGeneralServices general,
        SettingsAboutServices about)
    {
        _coordinator = coordinator;
        _dragHandler = dragHandler;
        _drawing = drawing;
        _general = general;
        _about = about;
    }

    /// <summary>
    /// Un ViewModel nuevo por cada apertura de la ventana: así el interruptor de «Inicio»
    /// lee lo que Windows tiene en ese momento.
    /// </summary>
    internal SettingsViewModel Create() => new(_coordinator, _dragHandler, _drawing, _general, _about);
}
