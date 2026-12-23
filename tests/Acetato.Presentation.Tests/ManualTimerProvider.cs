namespace Acetato.Presentation.Tests;

/// <summary>Reloj cuyos temporizadores solo suenan cuando el test los dispara.</summary>
internal sealed class ManualTimerProvider : TimeProvider
{
    private readonly List<ManualTimer> _timers = [];

    /// <summary>Los temporizadores creados, en orden.</summary>
    public IReadOnlyList<ManualTimer> Timers => _timers;

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = new ManualTimer(callback, state, dueTime, period);
        _timers.Add(timer);
        return timer;
    }
}
