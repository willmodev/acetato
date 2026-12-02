using Acetato.Application.Abstractions;
using Acetato.Application.Welcome;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Acetato.Presentation.ViewModels;

/// <summary>
/// La tarjeta de bienvenida bajo la barra (HU-38). Le pide a <see cref="WelcomeGuide"/>
/// que salga la primera vez que la barra se ve: si Acetato abrió escondido al iniciar
/// Windows, espera a que el usuario lo muestre. Se ve solo con la guía abierta y la barra
/// visible, así que se esconde y vuelve con ella. Solo «Entendido» la cierra.
/// </summary>
public sealed partial class WelcomeCardViewModel : ObservableObject, IDisposable
{
    private readonly WelcomeGuide _guide;
    private readonly IOverlayController _controller;

    /// <summary>La tarjeta está en pantalla: la guía está abierta y la barra se ve.</summary>
    [ObservableProperty]
    private bool _isOpen;

    public WelcomeCardViewModel(
        WelcomeGuide guide,
        IOverlayController controller,
        ToolbarShortcuts shortcuts,
        IToolbarWindowStyler windowStyler)
    {
        ArgumentNullException.ThrowIfNull(guide);
        ArgumentNullException.ThrowIfNull(controller);
        ArgumentNullException.ThrowIfNull(shortcuts);
        _guide = guide;
        _controller = controller;
        WindowStyler = windowStyler;
        Rows =
        [
            new WelcomeShortcutRow(shortcuts.Texts, shortcuts.Hint("Welcome.Toggle", HotkeyAction.Toggle)),
            new WelcomeShortcutRow(shortcuts.Texts, shortcuts.Hint("Welcome.Pointer", HotkeyAction.EnterPointerMode)),
            new WelcomeShortcutRow(shortcuts.Texts, shortcuts.Hint("Welcome.Collapse", HotkeyAction.ToggleToolbarCollapsed)),
        ];
        _guide.Changed += OnGuideChanged;
        _controller.StateChanged += OnOverlayStateChanged;
        ShowIfBarVisible();
    }

    /// <summary>Las tres filas: mostrar u ocultar, volver a usar la pantalla y plegar la barra.</summary>
    public IReadOnlyList<WelcomeShortcutRow> Rows { get; }

    /// <summary>
    /// Estilos de la barra para la ventanita de la tarjeta: no roba el foco y no sale en
    /// las capturas ni en Recortar, igual que la barra.
    /// </summary>
    public IToolbarWindowStyler WindowStyler { get; }

    public void Dispose()
    {
        _guide.Changed -= OnGuideChanged;
        _controller.StateChanged -= OnOverlayStateChanged;
    }

    /// <summary>«Entendido»: la cierra y la da por vista.</summary>
    [RelayCommand]
    private void Dismiss() => _guide.Dismiss();

    private void OnGuideChanged(object? sender, EventArgs e) => Sync();

    private void OnOverlayStateChanged(object? sender, EventArgs e) => ShowIfBarVisible();

    // La barra se ve junto con la capa: la primera vez que se ve, sale la tarjeta.
    private void ShowIfBarVisible()
    {
        if (_controller.IsVisible)
        {
            _guide.ShowIfFirstTime();
        }

        Sync();
    }

    private void Sync() => IsOpen = _guide.IsOpen && _controller.IsVisible;
}
