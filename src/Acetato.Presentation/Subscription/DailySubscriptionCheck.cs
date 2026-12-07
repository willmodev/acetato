using Acetato.Application.Subscription;

namespace Acetato.Presentation.Subscription;

/// <summary>
/// La pregunta diaria (HU-40): con Acetato abierto, vuelve a preguntar por la suscripción
/// cada 24 horas. Si el portero pasa a bloqueado, <see cref="SubscriptionLock"/> esconde la
/// capa y la barra en ese momento, nunca antes. Si el equipo se suspende, la pregunta solo
/// se atrasa: la nota guardada sigue limitada a 7 días por su fecha.
/// </summary>
public sealed class DailySubscriptionCheck : IDisposable
{
    /// <summary>Cada cuánto se vuelve a preguntar.</summary>
    public static readonly TimeSpan Interval = TimeSpan.FromHours(24);

    private readonly SubscriptionGate _gate;
    private readonly TimeProvider _time;
    private SynchronizationContext? _context;
    private ITimer? _timer;

    public DailySubscriptionCheck(SubscriptionGate gate, TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(gate);
        ArgumentNullException.ThrowIfNull(time);
        _gate = gate;
        _time = time;
    }

    /// <summary>
    /// Arranca el temporizador. Cada pregunta corre en <paramref name="context"/> (el hilo de
    /// la interfaz), porque al bloquear se esconden ventanas.
    /// </summary>
    public void Start(SynchronizationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (_timer is not null)
        {
            return;
        }

        _context = context;
        _timer = _time.CreateTimer(OnTick, state: null, Interval, Interval);
    }

    public void Dispose() => _timer?.Dispose();

    // Llega en un hilo del temporizador: la pregunta se pasa al de la interfaz.
    private void OnTick(object? state) => _context?.Post(Refresh, state);

    // El portero nunca lanza: si no hay respuesta, usa la nota o queda bloqueado.
    private void Refresh(object? state) => _ = _gate.RefreshAsync();
}
