using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using Acetato.Application.Abstractions;

namespace Acetato.Presentation.Behaviors;

/// <summary>
/// Da a la ventanita de un <see cref="Popup"/> los estilos nativos de la barra (HU-38): no
/// roba el foco, queda fuera del Alt-Tab y no sale en las capturas ni en Recortar. Hace
/// falta para la tarjeta de bienvenida, que se queda abierta mientras se usa la pantalla.
/// Los estilos se aplican cada vez que se abre, porque WPF crea la ventanita de nuevo.
/// </summary>
public static class PopupWindowStyleBehavior
{
    public static readonly DependencyProperty StylerProperty =
        DependencyProperty.RegisterAttached(
            "Styler",
            typeof(IToolbarWindowStyler),
            typeof(PopupWindowStyleBehavior),
            new PropertyMetadata(null, OnStylerChanged));

    public static IToolbarWindowStyler? GetStyler(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (IToolbarWindowStyler?)element.GetValue(StylerProperty);
    }

    public static void SetStyler(DependencyObject element, IToolbarWindowStyler? value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(StylerProperty, value);
    }

    private static void OnStylerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Popup popup)
        {
            return;
        }

        popup.Opened -= OnOpened;
        if (e.NewValue is not null)
        {
            popup.Opened += OnOpened;
        }
    }

    private static void OnOpened(object? sender, EventArgs e)
    {
        if (sender is Popup { Child: { } child } popup
            && GetStyler(popup) is { } styler
            && PresentationSource.FromVisual(child) is HwndSource { Handle: var handle }
            && handle != nint.Zero)
        {
            styler.ApplyToolbarStyles(handle);
        }
    }
}
