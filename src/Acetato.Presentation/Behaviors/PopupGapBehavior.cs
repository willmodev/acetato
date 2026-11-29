using System.Windows;
using System.Windows.Controls.Primitives;

namespace Acetato.Presentation.Behaviors;

/// <summary>
/// Deja un espacio fijo entre un <see cref="Popup"/> y su elemento, debajo si cabe y si no
/// encima (HU-38: la tarjeta de bienvenida va 10 px bajo la barra). Ni el margen del
/// contenido ni <see cref="Popup.VerticalOffset"/> sirven: WPF pega el borde visible al
/// elemento sin contar el margen, y al saltar arriba suma el desplazamiento hacia abajo,
/// así que la tarjeta quedaría montada sobre la barra.
/// </summary>
public static class PopupGapBehavior
{
    public static readonly DependencyProperty GapProperty =
        DependencyProperty.RegisterAttached(
            "Gap",
            typeof(double),
            typeof(PopupGapBehavior),
            new PropertyMetadata(double.NaN, OnGapChanged));

    public static double GetGap(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (double)element.GetValue(GapProperty);
    }

    public static void SetGap(DependencyObject element, double value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(GapProperty, value);
    }

    /// <summary>
    /// Los dos sitios del Popup, en el orden en que WPF los prueba: debajo y, si no cabe en
    /// la pantalla, encima. Las medidas van en las unidades en que WPF da los tamaños (píxeles reales
    /// del monitor). WPF ubica la ventanita contando el margen de arriba del contenido, pero
    /// da <paramref name="popupSize"/> sin márgenes: por eso se resta <paramref name="inset"/>
    /// en los dos casos, para que el espacio quede entre el borde visible y el elemento.
    /// </summary>
    /// <param name="popupSize">El tamaño del contenido, sin sus márgenes.</param>
    /// <param name="targetSize">El tamaño del elemento.</param>
    /// <param name="space">El espacio entre el borde visible y el elemento.</param>
    /// <param name="inset">El margen de arriba del contenido.</param>
    public static CustomPopupPlacement[] Placements(Size popupSize, Size targetSize, double space, double inset) =>
    [
        new CustomPopupPlacement(new Point(0, targetSize.Height + space - inset), PopupPrimaryAxis.Horizontal),
        new CustomPopupPlacement(new Point(0, -popupSize.Height - space - inset), PopupPrimaryAxis.Horizontal),
    ];

    private static void OnGapChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Popup popup)
        {
            return;
        }

        double gap = (double)e.NewValue;
        if (double.IsNaN(gap))
        {
            popup.ClearValue(Popup.CustomPopupPlacementCallbackProperty);
            popup.ClearValue(Popup.PlacementProperty);
            return;
        }

        popup.Placement = PlacementMode.Custom;
        popup.CustomPopupPlacementCallback = (popupSize, targetSize, _) =>
        {
            double scale = ScaleOf(popup.PlacementTarget as FrameworkElement, targetSize);
            double inset = popup.Child is FrameworkElement child ? child.Margin.Top : 0;
            return Placements(popupSize, targetSize, gap * scale, inset * scale);
        };
    }

    // Cuántos píxeles del monitor mide cada unidad de WPF, según el tamaño que WPF da del
    // elemento frente a su ancho en unidades de WPF.
    private static double ScaleOf(FrameworkElement? target, Size targetSize) =>
        target is { ActualWidth: > 0 } ? targetSize.Width / target.ActualWidth : 1;
}
