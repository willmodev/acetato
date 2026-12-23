using System.Windows;
using System.Windows.Controls;
using Acetato.Application.Abstractions;
using Acetato.Application.Subscription;
using Acetato.Presentation.ViewModels;
using Acetato.Presentation.Views;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>
/// Humo de la ventanita de suscripción (HU-40): carga el XAML con los recursos reales de la
/// app y hace el layout SIN mostrarla. Detecta claves de recurso o estilos rotos que el
/// build no ve. No abre nada en pantalla.
/// </summary>
public sealed class SubscriptionWindowSmokeTests
{
    [Fact]
    public void Subscription_window_shows_title_sentence_and_both_buttons()
    {
        var (texts, buttons) = WpfTestHost.Run(() => WithContent(content => (
            VisualTree.Descendants<TextBlock>(content).Where(text => text.Visibility == Visibility.Visible).Select(text => text.Text).ToList(),
            VisualTree.Descendants<Button>(content).Select(button => button.Content as string).ToList())));

        texts.Should().ContainInOrder(
            "Prueba Acetato 7 días gratis",
            "La Microsoft Store pide una tarjeta y cobra al terminar la prueba, salvo que se cancele antes.");
        texts.Should().NotContain("No se pudo comprobar. Revisa tu conexión");
        buttons.Should().ContainInOrder("Ya tengo suscripción", "Empezar prueba");
    }

    // Carga la ventana, hace el layout de su contenido y lee lo que pide el test.
    private static T WithContent<T>(Func<FrameworkElement, T> read)
    {
        var gate = new SubscriptionGate(
            Substitute.For<ISubscriptionSource>(),
            Substitute.For<ISubscriptionCache>(),
            TimeProvider.System,
            NullLogger<SubscriptionGate>.Instance);
        var viewModel = new SubscriptionPromptViewModel(gate, Substitute.For<IWindowDragHandler>());
        var window = new SubscriptionWindow();

        // Una ventana sin mostrar no hace layout: se mide su contenido suelto.
        var content = (FrameworkElement)window.Content;
        window.Content = null;
        content.DataContext = viewModel;
        content.Measure(new Size(360, 400));
        content.Arrange(new Rect(0, 0, 360, 400));
        content.UpdateLayout();
        return read(content);
    }
}
