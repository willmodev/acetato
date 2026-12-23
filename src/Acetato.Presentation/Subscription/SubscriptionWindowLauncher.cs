using System.Windows;
using Acetato.Application.Abstractions;
using Acetato.Application.Subscription;
using Acetato.Presentation.ViewModels;
using Acetato.Presentation.Views;

namespace Acetato.Presentation.Subscription;

/// <summary>
/// Abre la ventanita de suscripción (HU-40) con una sola instancia: si ya está abierta, la
/// trae al frente. Cada apertura crea su ViewModel. Cerrarla no cierra Acetato.
/// </summary>
public sealed class SubscriptionWindowLauncher : ISubscriptionPrompt
{
    private readonly SubscriptionGate _gate;
    private readonly IWindowDragHandler _dragHandler;
    private SubscriptionWindow? _window;

    public SubscriptionWindowLauncher(SubscriptionGate gate, IWindowDragHandler dragHandler)
    {
        ArgumentNullException.ThrowIfNull(gate);
        _gate = gate;
        _dragHandler = dragHandler;
    }

    /// <inheritdoc />
    public bool IsOpen => _window is not null;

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

    /// <summary>Cierra la ventanita si está abierta.</summary>
    public void Close() => _window?.Close();

    private SubscriptionWindow CreateWindow()
    {
        var viewModel = new SubscriptionPromptViewModel(_gate, _dragHandler);
        var window = new SubscriptionWindow { DataContext = viewModel };
        // Una ventana ya cerrada no se puede volver a cerrar: solo se cierra la vigente.
        viewModel.CloseRequested += (_, _) =>
        {
            if (ReferenceEquals(_window, window))
            {
                window.Close();
            }
        };
        window.Closed += (_, _) => _window = null;
        return window;
    }
}
