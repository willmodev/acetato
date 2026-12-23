namespace Acetato.Presentation.Tests;

/// <summary>Temporizador que suena solo con <see cref="Fire"/>.</summary>
internal sealed class ManualTimer : ITimer
{
    private readonly TimerCallback _callback;
    private readonly object? _state;

    public ManualTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        _callback = callback;
        _state = state;
        DueTime = dueTime;
        Period = period;
    }

    public TimeSpan DueTime { get; private set; }

    public TimeSpan Period { get; private set; }

    public bool IsDisposed { get; private set; }

    /// <summary>Hace sonar el temporizador, si no se desechó.</summary>
    public void Fire()
    {
        if (!IsDisposed)
        {
            _callback(_state);
        }
    }

    public bool Change(TimeSpan dueTime, TimeSpan period)
    {
        DueTime = dueTime;
        Period = period;
        return true;
    }

    public void Dispose() => IsDisposed = true;

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}
