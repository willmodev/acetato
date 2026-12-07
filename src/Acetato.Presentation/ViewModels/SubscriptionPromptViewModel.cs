using Acetato.Application.Abstractions;
using Acetato.Application.Subscription;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Acetato.Presentation.ViewModels;

/// <summary>
/// La ventanita de suscripción (HU-40): «Empezar prueba» y «Ya tengo suscripción». Mientras
/// pregunta, los dos botones quedan desactivados. Si queda desbloqueado, pide cerrarse; si
/// no hubo respuesta, muestra «No se pudo comprobar» y sigue abierta.
/// </summary>
public sealed partial class SubscriptionPromptViewModel : ObservableObject
{
    private readonly SubscriptionGate _gate;

    /// <summary>Se está preguntando: los botones quedan desactivados.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartTrialCommand))]
    [NotifyCanExecuteChangedFor(nameof(CheckSubscriptionCommand))]
    private bool _isBusy;

    /// <summary>La última pregunta quedó sin respuesta.</summary>
    [ObservableProperty]
    private bool _showConnectionError;

    public SubscriptionPromptViewModel(SubscriptionGate gate, IWindowDragHandler dragHandler)
    {
        ArgumentNullException.ThrowIfNull(gate);
        _gate = gate;
        DragHandler = dragHandler;
    }

    /// <summary>Pide a la vista que se cierre.</summary>
    public event EventHandler? CloseRequested;

    /// <summary>Arrastre de la ventana desde su título.</summary>
    public IWindowDragHandler DragHandler { get; }

    /// <summary>«Empezar prueba»: pide la prueba a quien responde.</summary>
    [RelayCommand(CanExecute = nameof(CanAsk))]
    private Task StartTrialAsync(CancellationToken cancellationToken) =>
        AskAsync(() => _gate.StartTrialAsync(cancellationToken));

    /// <summary>«Ya tengo suscripción»: vuelve a preguntar.</summary>
    [RelayCommand(CanExecute = nameof(CanAsk))]
    private Task CheckSubscriptionAsync(CancellationToken cancellationToken) =>
        AskAsync(() => _gate.RefreshAsync(cancellationToken));

    /// <summary>Cerrar: Acetato sigue junto al reloj.</summary>
    [RelayCommand]
    private void Close() => CloseRequested?.Invoke(this, EventArgs.Empty);

    private bool CanAsk() => !IsBusy;

    private async Task AskAsync(Func<Task<bool>> ask)
    {
        IsBusy = true;
        ShowConnectionError = false;
        try
        {
            // Vuelve al hilo de la interfaz: las propiedades están enlazadas a la ventana.
            bool answered = await ask().ConfigureAwait(true);
            ShowConnectionError = !answered && !_gate.IsUnlocked;
        }
        finally
        {
            IsBusy = false;
        }

        if (_gate.IsUnlocked)
        {
            Close();
        }
    }
}
