using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Threading;

namespace Acetato.Presentation.Behaviors;

/// <summary>
/// Escucha los movimientos de la ventana y los cambios de tamaño del elemento al que se
/// pega un <see cref="Popup"/>, y lo reubica (ver <see cref="PopupFollowBehavior"/>).
/// Si la ventana pasa a un monitor con otra escala, lo cierra y lo vuelve a abrir: un
/// Popup abierto conserva la escala del monitor donde se abrió y quedaría de otro tamaño,
/// montado sobre la barra.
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
        _window.DpiChanged += OnDpiChanged;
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
        _window.DpiChanged -= OnDpiChanged;
        if (_target is not null)
        {
            _target.SizeChanged -= OnMoved;
        }
    }

    private void OnMoved(object? sender, EventArgs e) => Reposition(_popup);

    // Se cierra sin tocar el enlace de IsOpen y, ya con la escala nueva, se le devuelve el
    // valor que dice su origen.
    private void OnDpiChanged(object? sender, DpiChangedEventArgs e)
    {
        if (!_popup.IsOpen)
        {
            return;
        }

        _popup.SetCurrentValue(Popup.IsOpenProperty, false);
        _ = _popup.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, Reopen);
    }

    private void Reopen()
    {
        if (BindingOperations.GetBindingExpression(_popup, Popup.IsOpenProperty) is { } binding)
        {
            binding.UpdateTarget();
        }
        else
        {
            _popup.SetCurrentValue(Popup.IsOpenProperty, true);
        }
    }
}
