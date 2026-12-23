#if DEBUG
using Acetato.Application.Abstractions;
using Acetato.Domain;

namespace Acetato.Infrastructure.Subscription;

/// <summary>
/// El interruptor de desarrollo que hace de tienda (HU-40). Solo existe en la versión de
/// desarrollo: la versión que va a la tienda no lo trae. Lee
/// <c>--suscripcion=prueba|activa|ninguna</c>; sin el argumento responde «ninguna».
/// «Empezar prueba» la pasa a prueba hasta hoy + 7 días, solo en memoria.
/// </summary>
public sealed class DevSubscriptionSource : ISubscriptionSource
{
    /// <summary>Prefijo del argumento.</summary>
    public const string Prefix = "--suscripcion=";

    private static readonly TimeSpan TrialLength = TimeSpan.FromDays(7);

    private readonly TimeProvider _time;
    private SubscriptionStatus _status;

    public DevSubscriptionSource(IEnumerable<string>? args, TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(time);
        _time = time;
        _status = Parse(args);
    }

    public Task<SubscriptionStatus?> GetStatusAsync(CancellationToken cancellationToken) =>
        Task.FromResult<SubscriptionStatus?>(_status);

    public Task<SubscriptionStatus?> StartTrialAsync(CancellationToken cancellationToken)
    {
        if (!_status.IsUnlocked)
        {
            _status = NewTrial();
        }

        return Task.FromResult<SubscriptionStatus?>(_status);
    }

    // El último --suscripcion= manda; un valor que no se entiende cuenta como «ninguna».
    private SubscriptionStatus Parse(IEnumerable<string>? args)
    {
        var value = args?
            .Select(arg => arg?.Trim() ?? string.Empty)
            .LastOrDefault(arg => arg.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))?[Prefix.Length..];
        return value?.ToUpperInvariant() switch
        {
            "PRUEBA" => NewTrial(),
            "ACTIVA" => SubscriptionStatus.Active,
            _ => SubscriptionStatus.None,
        };
    }

    private SubscriptionStatus NewTrial() =>
        SubscriptionStatus.Trial(DateOnly.FromDateTime(_time.GetLocalNow().Add(TrialLength).Date));
}
#endif
