using Acetato.Application.Abstractions;
using Acetato.Application.Startup;
using Acetato.Application.Subscription;

namespace Acetato.Presentation.Subscription;

/// <summary>
/// El bloqueo de Acetato sin suscripción (HU-40). Al arrancar pregunta al portero antes de
/// mostrar la capa: bloqueado, no salen la capa ni la barra y sale la ventanita, salvo si
/// Windows lo abrió al iniciar sesión. Con la cuenta bloqueada, lo que el usuario pide
/// (un atajo, «Activar dibujo», abrir Acetato otra vez) abre la ventanita. Si el portero
/// pasa a bloqueado, esconde la capa y la barra. Si se desbloquea desde la ventanita, la
/// cierra y muestra la capa; la bienvenida sale sola la primera vez que se ve la barra.
/// Vive lo mismo que la app, igual que el portero al que escucha.
/// </summary>
public sealed class SubscriptionLock
{
    private readonly SubscriptionGate _gate;
    private readonly IOverlayController _overlay;
    private readonly ISubscriptionPrompt _prompt;
    private bool _started;

    public SubscriptionLock(SubscriptionGate gate, IOverlayController overlay, ISubscriptionPrompt prompt)
    {
        ArgumentNullException.ThrowIfNull(gate);
        ArgumentNullException.ThrowIfNull(overlay);
        ArgumentNullException.ThrowIfNull(prompt);
        _gate = gate;
        _overlay = overlay;
        _prompt = prompt;
        _gate.Changed += OnGateChanged;
    }

    /// <summary>Se dispara cuando Acetato se bloquea o se desbloquea.</summary>
    public event EventHandler? Changed
    {
        add => _gate.Changed += value;
        remove => _gate.Changed -= value;
    }

    /// <summary>Verdadero en prueba o con la suscripción activa.</summary>
    public bool IsUnlocked => _gate.IsUnlocked;

    /// <summary>
    /// Primera pregunta, antes de mostrar nada. Desbloqueado, muestra la capa (salvo al
    /// iniciar con Windows); bloqueado, abre la ventanita (tampoco al iniciar con Windows).
    /// </summary>
    public async Task StartAsync(LaunchMode mode)
    {
        // Vuelve al hilo de la interfaz: lo que sigue muestra ventanas.
        await _gate.RefreshAsync().ConfigureAwait(true);
        _started = true;
        if (mode == LaunchMode.Background)
        {
            return;
        }

        if (_gate.IsUnlocked)
        {
            ShowOverlay();
        }
        else
        {
            _prompt.Open();
        }
    }

    /// <summary>Hace <paramref name="action"/> si Acetato está desbloqueado; si no, abre la ventanita.</summary>
    public void Run(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (_gate.IsUnlocked)
        {
            action();
        }
        else
        {
            _prompt.Open();
        }
    }

    /// <summary>Abre la ventanita de suscripción.</summary>
    public void ShowPrompt() => _prompt.Open();

    // Antes de la primera respuesta no se muestra nada: de eso se encarga StartAsync.
    private void OnGateChanged(object? sender, EventArgs e)
    {
        if (!_started)
        {
            return;
        }

        if (!_gate.IsUnlocked)
        {
            HideOverlay();
            return;
        }

        // Desbloqueado desde la ventanita: el usuario está ahí, así que aparece la capa.
        // Si se desbloqueó solo (la pregunta diaria), no se muestra nada de golpe.
        if (_prompt.IsOpen)
        {
            _prompt.Close();
            ShowOverlay();
        }
    }

    private void ShowOverlay()
    {
        if (!_overlay.IsVisible)
        {
            _overlay.Toggle(); // muestra la capa y entra en modo dibujo
        }
    }

    private void HideOverlay()
    {
        if (_overlay.IsVisible)
        {
            _overlay.Toggle();
        }
    }
}
