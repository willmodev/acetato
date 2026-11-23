using System.Windows;
using System.Windows.Controls.Primitives;

namespace Acetato.Presentation.Behaviors;

/// <summary>
/// Escucha los movimientos de la ventana y los cambios de tamaño del elemento al que se
/// pega un <see cref="Popup"/>, y lo reubica (ver <see cref="PopupFollowBehavior"/>).
/// </summary>
internal sealed class PopupFollower
{
    private readonly Popup _popup;
    private readonly Window _window;
    private readonly FrameworkElement? _target;

    public PopupFollower(Popup popup, Window window)
    {
        _popup = popup;
        _window = window;
        _target = popup.PlacementTarget as FrameworkElement;
        _window.LocationChanged += OnMoved;
        if (_target is not null)
        {
            _target.SizeChanged += OnMoved;
        }
    }

    /// <summary>
    /// Pide al Popup abierto que vuelva a calcular su sitio. WPF no expone ese cálculo:
    /// cambiar el desplazamiento y devolverlo lo dispara sin mover nada de forma visible.
    /// </summary>
    public static void Reposition(Popup popup)
    {
        ArgumentNullException.ThrowIfNull(popup);
        if (!popup.IsOpen)
        {
            return;
        }

        double offset = popup.HorizontalOffset;
        popup.HorizontalOffset = offset + 1;
        popup.HorizontalOffset = offset;
    }

    /// <summary>Deja de escuchar la ventana y el elemento.</summary>
    public void Stop()
    {
        _window.LocationChanged -= OnMoved;
        if (_target is not null)
        {
            _target.SizeChanged -= OnMoved;
        }
    }

    private void OnMoved(object? sender, EventArgs e) => Reposition(_popup);
}
