using Acetato.Application.Abstractions;

namespace Acetato.Application.Welcome;

/// <summary>
/// Estado de la tarjeta de bienvenida (HU-38). Sale la primera vez que se ve la barra
/// (<see cref="ShowIfFirstTime"/>) y se vuelve a abrir desde Ajustes (<see cref="Show"/>).
/// Solo <see cref="Dismiss"/> («Entendido») la cierra y la da por vista: si se cierra
/// Acetato antes, vuelve a salir la próxima vez. Esconder la barra no la cierra; eso lo
/// decide la vista, que la muestra solo con la barra visible.
/// </summary>
public sealed class WelcomeGuide
{
    private readonly IWelcomeStore _store;

    // Lo leído del archivo, una sola vez por sesión.
    private bool? _seen;

    public WelcomeGuide(IWelcomeStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _store = store;
    }

    /// <summary>Se dispara al abrir o cerrar la tarjeta.</summary>
    public event EventHandler? Changed;

    /// <summary><c>true</c> mientras la tarjeta está abierta (aunque la barra esté escondida).</summary>
    public bool IsOpen { get; private set; }

    /// <summary>La abre si nunca se pulsó «Entendido». Si ya está abierta, no hace nada.</summary>
    public void ShowIfFirstTime()
    {
        _seen ??= _store.WasSeen();
        if (_seen == false)
        {
            Open();
        }
    }

    /// <summary>La abre aunque ya se haya visto («Ver bienvenida» en Ajustes).</summary>
    public void Show() => Open();

    /// <summary>«Entendido»: la cierra y guarda que ya se vio.</summary>
    public void Dismiss()
    {
        if (!IsOpen)
        {
            return;
        }

        _seen = true;
        _store.MarkSeen();
        IsOpen = false;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void Open()
    {
        if (IsOpen)
        {
            return;
        }

        IsOpen = true;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
