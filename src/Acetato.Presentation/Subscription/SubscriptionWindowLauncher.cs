using System.Windows;
using Acetato.Application.Abstractions;
using Acetato.Application.Subscription;
using Acetato.Presentation.ViewModels;
using Acetato.Presentation.Views;

namespace Acetato.Presentation.Subscription;

/// <summary>
/// Abre la ventanita de suscripción (HU-40) con una sola instancia: si ya está abierta, la
/// trae al frente. Cada apertura crea su ViewModel. Si Acetato queda desbloqueado por
/// cualquier camino, la cierra. Público porque lo usan los ViewModels públicos de la bandeja.
/// </summary>
public sealed class SubscriptionWindowLauncher
{
    private readonly SubscriptionGate _gate;
    private readonly IWindowDragHandler _dragHandler;
    private SubscriptionWindow? _window;

    public SubscriptionWindowLauncher(SubscriptionGate gate, IWindowDragHandler dragHandler)
    {
        ArgumentNullException.ThrowIfNull(gate);
        _gate = gate;
        _dragHandler = dragHandler;
        _gate.Changed += OnGateChanged;
    }

    /// <summary>Abre la ventanita o trae al frente la que ya existe.</summary>
    public void Open()
    {
        _window ??= CreateWindow();
        _window.Show();
        if (_window.WindowState == WindowState.Minimized)
        {
            _window.WindowState = WindowState.Normal;
        }

        _ = _window.Activate();
    }

    private SubscriptionWindow CreateWindow()
    {
        var viewModel = new SubscriptionPromptViewModel(_gate, _dragHandler);
        var window = new SubscriptionWindow { DataContext = viewModel };
        viewModel.CloseRequested += (_, _) => window.Close();
        window.Closed += (_, _) => _window = null;
        return window;
    }

    private void OnGateChanged(object? sender, EventArgs e)
    {
        if (_gate.IsUnlocked)
        {
            _window?.Close();
        }
    }
}
