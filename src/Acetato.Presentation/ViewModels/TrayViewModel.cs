using Acetato.Application.Abstractions;
using Acetato.Presentation.Settings;
using Acetato.Presentation.Subscription;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Acetato.Presentation.ViewModels;

/// <summary>
/// ViewModel del icono de bandeja (HU-08). En modo dibujo la capa cubre la
/// pantalla y captura los clics, así que la bandeja solo es alcanzable cuando
/// NO se está dibujando: por eso el menú ofrece "Activar dibujo" (mostrar el
/// overlay en modo dibujo), "Ajustes" (HU-21) y "Salir". Para salir del dibujo
/// se usan los atajos (Ctrl+Alt+D ocultar, Ctrl+Alt+E click-through). Sin
/// suscripción (HU-40) el menú solo trae "Suscripción de Acetato" y "Salir".
/// </summary>
public sealed partial class TrayViewModel : ObservableObject, IDisposable
{
    private readonly IOverlayController _controller;
    private readonly SettingsWindowLauncher _settingsLauncher;
    private readonly SubscriptionLock _access;

    public TrayViewModel(
        IOverlayController controller,
        SettingsWindowLauncher settingsLauncher,
        SubscriptionLock access)
    {
        ArgumentNullException.ThrowIfNull(access);
        _controller = controller;
        _settingsLauncher = settingsLauncher;
        _access = access;
        _access.Changed += OnAccessChanged;
    }

    /// <summary>Con suscripción o en prueba: el menú de siempre.</summary>
    public bool IsUnlocked => _access.IsUnlocked;

    /// <summary>Sin suscripción: el menú solo trae «Suscripción de Acetato» y «Salir».</summary>
    public bool IsLocked => !_access.IsUnlocked;

    public void Dispose() => _access.Changed -= OnAccessChanged;

    /// <summary>
    /// Muestra el overlay en modo dibujo (lo crea si estaba oculto). Abrir Acetato otra vez
    /// hace lo mismo; sin suscripción abre la ventanita.
    /// </summary>
    [RelayCommand]
    private void ActivateDrawing() => _access.Run(ShowDrawing);

    /// <summary>Abre la ventana Ajustes (HU-21).</summary>
    [RelayCommand]
    private void OpenSettings() => _access.Run(_settingsLauncher.Open);

    /// <summary>Abre la ventanita de suscripción (HU-40).</summary>
    [RelayCommand]
    private void OpenSubscription() => _access.ShowPrompt();

    /// <summary>Cierra la aplicación; App.OnExit libera los atajos globales.</summary>
    [RelayCommand]
    private static void Exit() => System.Windows.Application.Current.Shutdown();

    private void ShowDrawing()
    {
        if (_controller.IsVisible)
        {
            _controller.SetDrawingMode(true);
        }
        else
        {
            _controller.Toggle(); // muestra el overlay y entra en modo dibujo
        }
    }

    private void OnAccessChanged(object? sender, EventArgs e)
    {
        OnPropertyChanged(nameof(IsUnlocked));
        OnPropertyChanged(nameof(IsLocked));
    }
}
