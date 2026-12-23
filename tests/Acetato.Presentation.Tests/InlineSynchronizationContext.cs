namespace Acetato.Presentation.Tests;

/// <summary>Contexto que corre en el acto lo que se le pasa, para no esperar a un hilo de interfaz.</summary>
internal sealed class InlineSynchronizationContext : SynchronizationContext
{
    /// <summary>Cuántas veces se le pasó trabajo.</summary>
    public int Posts { get; private set; }

    public override void Post(SendOrPostCallback d, object? state)
    {
        Posts++;
        d(state);
    }
}
