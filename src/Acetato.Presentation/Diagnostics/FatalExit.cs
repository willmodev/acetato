using System.Diagnostics.CodeAnalysis;
using System.Windows;
using Acetato.Application.Localization;

namespace Acetato.Presentation.Diagnostics;

/// <summary>
/// Cierre fatal (HU-32): vacía el registro, avisa con un mensaje y termina con
/// <see cref="Environment.FailFast(string, Exception)"/>. Así Windows lo cuenta como cierre
/// y llegará al Health report de la Store. No pasa por <c>OnExit</c>: los atajos los libera
/// el sistema al morir el proceso. El mensaje sale en el idioma vigente (HU-39) si ya hay
/// catálogo de textos; el que queda en el registro de Windows sigue en español, para soporte.
/// </summary>
internal sealed class FatalExit : IFatalExit
{
    /// <summary>Mensaje en español: el que queda en el registro de Windows.</summary>
    public const string Message = "Acetato tuvo un problema y se va a cerrar. Se guardó un registro.";

    private const string MessageKey = "Error.Fatal";

    private const string Caption = "Acetato";

    private readonly IDisposable? _log;
    private readonly Func<TextCatalog?> _texts;

    /// <param name="log">Registro a vaciar antes de cerrar; <c>null</c> si no se llegó a abrir.</param>
    /// <param name="texts">El catálogo de textos; sin él (o devolviendo <c>null</c>), el mensaje sale en español.</param>
    public FatalExit(IDisposable? log, Func<TextCatalog?>? texts = null)
    {
        _log = log;
        _texts = texts ?? (() => null);
    }

    [DoesNotReturn]
    public void Exit(Exception exception)
    {
        _log?.Dispose();
        string shown = _texts()?.Get(MessageKey) ?? Message;
        _ = MessageBox.Show(shown, Caption, MessageBoxButton.OK, MessageBoxImage.Error);
        Environment.FailFast(Message, exception);
    }
}
