using System.Windows;
using System.Windows.Controls.Primitives;

namespace Acetato.Presentation.Behaviors;

/// <summary>
/// Mantiene un <see cref="Popup"/> pegado a su elemento cuando la ventana se mueve o el
/// elemento cambia de tamaño (HU-38). Un Popup es una ventanita aparte: WPF lo ubica al
/// abrirlo y no lo vuelve a mover, así que al arrastrar la barra la tarjeta de bienvenida
/// se quedaría flotando donde estaba. Al plegar o desplegar la barra cambia su tamaño, y
/// también ahí se reubica (y vuelve a decidir si va debajo o encima).
/// </summary>
public static class PopupFollowBehavior
{
    public static readonly DependencyProperty IsEnabledProperty =
        DependencyProperty.RegisterAttached(
            "IsEnabled",
            typeof(bool),
            typeof(PopupFollowBehavior),
            new PropertyMetadata(false, OnIsEnabledChanged));

    // El seguidor de cada Popup, para soltar sus suscripciones al descargarse.
    private static readonly DependencyProperty FollowerProperty =
        DependencyProperty.RegisterAttached(
            "Follower",
            typeof(PopupFollower),
            typeof(PopupFollowBehavior),
            new PropertyMetadata(null));

    public static bool GetIsEnabled(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (bool)element.GetValue(IsEnabledProperty);
    }

    public static void SetIsEnabled(DependencyObject element, bool value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(IsEnabledProperty, value);
    }

    private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Popup popup)
        {
            return;
        }

        popup.Loaded -= OnLoaded;
        popup.Unloaded -= OnUnloaded;
        Detach(popup);
        if ((bool)e.NewValue)
        {
            popup.Loaded += OnLoaded;
            popup.Unloaded += OnUnloaded;
            if (popup.IsLoaded)
            {
                Attach(popup);
            }
        }
    }

    private static void OnLoaded(object sender, RoutedEventArgs e) => Attach((Popup)sender);

    private static void OnUnloaded(object sender, RoutedEventArgs e) => Detach((Popup)sender);

    private static void Attach(Popup popup)
    {
        Detach(popup);
        if (Window.GetWindow(popup) is { } window)
        {
            popup.SetValue(FollowerProperty, new PopupFollower(popup, window));
        }
    }

    private static void Detach(Popup popup)
    {
        (popup.GetValue(FollowerProperty) as PopupFollower)?.Stop();
        popup.ClearValue(FollowerProperty);
    }
}
