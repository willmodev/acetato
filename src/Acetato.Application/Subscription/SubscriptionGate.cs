using Acetato.Application.Abstractions;
using Acetato.Domain;
using Microsoft.Extensions.Logging;

namespace Acetato.Application.Subscription;

/// <summary>
/// El portero de Acetato (HU-40): pregunta «¿tiene suscripción?» a quien sepa responder
/// y anota cada respuesta con su hora. Si no puede preguntar, usa la nota mientras
/// <see cref="OfflineGrace"/> diga que vale; si no, queda bloqueado. Arranca bloqueado
/// hasta la primera pregunta.
/// </summary>
public sealed partial class SubscriptionGate
{
    private readonly ISubscriptionSource _source;
    private readonly ISubscriptionCache _cache;
    private readonly TimeProvider _time;
    private readonly ILogger<SubscriptionGate> _logger;

    public SubscriptionGate(
        ISubscriptionSource source,
        ISubscriptionCache cache,
        TimeProvider time,
        ILogger<SubscriptionGate> logger)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(cache);
        ArgumentNullException.ThrowIfNull(time);
        ArgumentNullException.ThrowIfNull(logger);
        _source = source;
        _cache = cache;
        _time = time;
        _logger = logger;
    }

    /// <summary>Se dispara cuando cambia <see cref="Status"/>.</summary>
    public event EventHandler? Changed;

    /// <summary>La última respuesta que vale.</summary>
    public SubscriptionStatus Status { get; private set; } = SubscriptionStatus.None;

    /// <summary>Verdadero en prueba o con la suscripción activa.</summary>
    public bool IsUnlocked => Status.IsUnlocked;

    /// <summary>
    /// Vuelve a preguntar. Devuelve <c>true</c> si hubo respuesta; con <c>false</c> el
    /// estado sale de la nota guardada, o queda bloqueado si la nota no vale.
    /// </summary>
    public async Task<bool> RefreshAsync(CancellationToken cancellationToken = default)
    {
        // Vuelve al hilo de quien llama: Changed avisa a la interfaz.
        var answer = await _source.GetStatusAsync(cancellationToken).ConfigureAwait(true);
        if (answer is null)
        {
            ApplyCachedNote();
            return false;
        }

        Confirm(answer);
        return true;
    }

    /// <summary>
    /// «Empezar prueba»: pide la prueba y guarda el resultado. Devuelve <c>true</c> si hubo
    /// respuesta; sin ella el estado no cambia.
    /// </summary>
    public async Task<bool> StartTrialAsync(CancellationToken cancellationToken = default)
    {
        var answer = await _source.StartTrialAsync(cancellationToken).ConfigureAwait(true);
        if (answer is null)
        {
            LogTrialNotAnswered();
            return false;
        }

        Confirm(answer);
        return true;
    }

    private void Confirm(SubscriptionStatus answer)
    {
        _cache.Save(new CachedSubscription(answer, _time.GetLocalNow()));
        SetStatus(answer);
    }

    private void ApplyCachedNote()
    {
        var note = _cache.Load();
        var usable = note is not null && OfflineGrace.IsUsable(note.ConfirmedAt, _time.GetLocalNow());
        LogNotAnswered(usable);
        SetStatus(usable ? note!.Status : SubscriptionStatus.None);
    }

    private void SetStatus(SubscriptionStatus status)
    {
        if (status == Status)
        {
            return;
        }

        Status = status;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "No se pudo preguntar por la suscripción. ¿La nota guardada vale?: {Usable}")]
    private partial void LogNotAnswered(bool usable);

    [LoggerMessage(Level = LogLevel.Warning, Message = "No se pudo empezar la prueba: no hubo respuesta")]
    private partial void LogTrialNotAnswered();
}
