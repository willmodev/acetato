namespace Acetato.Presentation.Subscription;

/// <summary>
/// La ventanita de suscripción (HU-40) vista desde el bloqueo: abrirla, cerrarla y saber si
/// está abierta. La implementa <see cref="SubscriptionWindowLauncher"/>; los tests la
/// reemplazan para no abrir ventanas.
/// </summary>
public interface ISubscriptionPrompt
{
    /// <summary>La ventanita está abierta.</summary>
    public bool IsOpen { get; }

    /// <summary>La abre o la trae al frente.</summary>
    public void Open();

    /// <summary>La cierra si está abierta.</summary>
    public void Close();
}
