using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Acetato.Application.Abstractions;
using Acetato.Presentation.Behaviors;
using Acetato.Presentation.ViewModels;
using Acetato.Presentation.Views;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>
/// Humo de la tarjeta de bienvenida (HU-38): la ventana de la barra la declara con los
/// recursos reales y su contenido pinta el título, las tres filas, las dos notas y
/// «Entendido». No abre nada en pantalla.
/// </summary>
public sealed class WelcomeCardSmokeTests
{
    [Fact]
    public void The_card_lists_title_rows_notes_and_button_in_order()
    {
        var texts = WpfTestHost.Run(() => RenderCard(card => VisualTree.Descendants<TextBlock>(card).Select(text => text.Text).ToList()));

        texts.Should().Equal(
            "Te damos la bienvenida a Acetato",
            "Ctrl+Alt+D",
            "Mostrar u ocultar",
            "Esc",
            "Volver a usar la pantalla",
            "Ctrl+Alt+H",
            "Plegar la barra",
            "Acetato sigue abierto junto al reloj, aunque no se vea.",
            "Puedes cambiar los atajos en Ajustes.",
            "Entendido");
    }

    [Fact]
    public void The_card_stays_open_on_outside_clicks_and_takes_the_bar_styles()
    {
        var (staysOpen, hasStyler) = WpfTestHost.Run(() =>
        {
            var popup = WelcomePopup(new ToolbarWindow());
            return (popup.StaysOpen, HasStylerBinding(popup));
        });

        staysOpen.Should().BeTrue();
        hasStyler.Should().BeTrue();
    }

    [Fact]
    public void The_card_keeps_10_from_the_bar()
    {
        var (placement, gap) = WpfTestHost.Run(() =>
        {
            var popup = WelcomePopup(new ToolbarWindow());
            return (popup.Placement, PopupGapBehavior.GetGap(popup));
        });

        placement.Should().Be(PlacementMode.Custom);
        gap.Should().Be(10);
    }

    [Fact]
    public void Below_and_above_leave_the_space_between_the_visible_edges()
    {
        // Barra de 50 de alto, tarjeta de 225 sin márgenes y 10 de margen arriba: WPF ubica
        // la ventanita contando ese margen, así que el borde visible queda a 10 de la barra.
        var placements = PopupGapBehavior.Placements(new Size(300, 225), new Size(795, 50), space: 10, inset: 10);

        placements.Select(p => p.Point).Should().Equal(new Point(0, 50), new Point(0, -245));
        placements.Select(p => p.PrimaryAxis).Should().OnlyContain(axis => axis == PopupPrimaryAxis.Horizontal);
    }

    private static bool HasStylerBinding(Popup popup) =>
        System.Windows.Data.BindingOperations.GetBinding(popup, PopupWindowStyleBehavior.StylerProperty) is not null;

    // La tarjeta es la ventanita cuyo contenido usa el estilo WelcomeCard.
    private static Popup WelcomePopup(ToolbarWindow window)
    {
        var style = (Style)System.Windows.Application.Current.FindResource("WelcomeCard");
        return LogicalDescendants<Popup>((DependencyObject)window.Content)
            .Single(popup => popup.Child is Border border && ReferenceEquals(border.Style, style));
    }

    private static T RenderCard<T>(Func<FrameworkElement, T> read)
    {
        using var coordinator = TestCoordinators.Started();
        using var shortcuts = new ToolbarShortcuts(coordinator, TestLanguage.Catalog());
        using var card = TestWelcome.Card(Substitute.For<IOverlayController>(), shortcuts);
        var border = (Border)WelcomePopup(new ToolbarWindow()).Child;
        border.DataContext = card;
        border.Measure(new Size(400, 400));
        border.Arrange(new Rect(0, 0, 400, 400));
        border.UpdateLayout();
        return read(border);
    }

    private static IEnumerable<T> LogicalDescendants<T>(DependencyObject root)
        where T : DependencyObject
    {
        foreach (object child in LogicalTreeHelper.GetChildren(root))
        {
            if (child is not DependencyObject node)
            {
                continue;
            }

            if (node is T match)
            {
                yield return match;
            }

            foreach (var descendant in LogicalDescendants<T>(node))
            {
                yield return descendant;
            }
        }
    }
}
