using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Acetato.Application.Abstractions;
using Acetato.Application.Drawing;
using Acetato.Presentation.Settings;
using Acetato.Presentation.ViewModels;
using Acetato.Presentation.Views;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>
/// Humo de la ventana Ajustes (HU-21): carga el XAML con los recursos reales de la
/// app y hace el layout SIN mostrarla. Detecta claves de recurso, estilos o
/// plantillas rotas que el build no ve. No abre nada en pantalla.
/// </summary>
public sealed class SettingsWindowSmokeTests
{
    [Fact]
    public void Settings_window_loads_and_lays_out_the_twenty_five_rows()
    {
        int texts = WpfTestHost.Run(() => WithContent(content => VisualTree.Descendants<TextBlock>(content).Count()));

        // 25 nombres + 25 combinaciones como mínimo.
        texts.Should().BeGreaterThanOrEqualTo(50);
    }

    [Fact]
    public void Settings_window_shows_the_start_and_drawing_blocks_with_their_switches_and_hints()
    {
        var (texts, switches) = WpfTestHost.Run(() => WithContent(content => (
            VisualTree.Descendants<TextBlock>(content).Select(text => text.Text).ToList(),
            VisualTree.Descendants<ToggleButton>(content).Count(toggle => toggle is not RadioButton))));

        texts.Should().ContainInOrder(
            "Inicio",
            "Abrir al iniciar Windows",
            "Se queda escondido junto al reloj",
            "Dibujo",
            "Tintas degradadas",
            "Cada tinta pasa a un tono vecino",
            "Transformación libre",
            "Estira según el tirador. Apagada, crece parejo",
            "Siempre activos");
        switches.Should().Be(3);
    }

    [Fact]
    public void Settings_window_starts_with_the_language_block_and_its_three_options()
    {
        var (texts, options) = WpfTestHost.Run(() => WithContent(content => (
            VisualTree.Descendants<TextBlock>(content).Select(text => text.Text).ToList(),
            VisualTree.Descendants<RadioButton>(content)
                .Select(option => (option.Content as string, option.IsChecked == true))
                .ToList())));

        texts.Should().ContainInOrder("Idioma", "Inicio");
        texts.IndexOf("Idioma").Should().BeLessThan(texts.IndexOf("Inicio"));
        // Los Ajustes de prueba empiezan con «Español» elegido.
        options.Should().Equal(("Como Windows", false), ("Español", true), ("English", false));
    }

    [Fact]
    public void Settings_window_ends_with_the_subscription_and_about_blocks()
    {
        var (texts, buttons) = WpfTestHost.Run(() => WithContent(content => (
            VisualTree.Descendants<TextBlock>(content).Select(text => text.Text).ToList(),
            VisualTree.Descendants<Button>(content).Select(button => button.Content as string).ToList())));

        texts.Should().ContainInOrder(
            "Solo al dibujar",
            "Suscripción",
            "Activa",
            "Acerca de",
            "Acetato 0.9.0",
            "Crea un .zip en el escritorio para enviarlo a soporte",
            "Ver bienvenida");
        texts[^1].Should().Be("Ver bienvenida");
        buttons.Should().Contain(["Administrar suscripción", "Copiar versión", "Reportar problema", "Ver bienvenida"]);
    }

    // Carga la ventana, hace el layout de su contenido y lee lo que pide el test.
    private static T WithContent<T>(Func<FrameworkElement, T> read)
    {
        using var coordinator = TestCoordinators.Started();
        using var settings = new SettingsViewModel(
            coordinator,
            Substitute.For<IWindowDragHandler>(),
            new SettingsDrawingServices(new DrawingSettings(), Substitute.For<IDrawingPreferencesStore>()),
            TestGeneral.Services(),
            TestAbout.Services());
        var window = new SettingsWindow();

        // Una ventana sin mostrar no hace layout: se mide su contenido suelto,
        // con el mismo DataContext y los recursos de la app.
        var content = (FrameworkElement)window.Content;
        window.Content = null;
        content.DataContext = settings;
        content.Measure(new Size(480, 600));
        content.Arrange(new Rect(0, 0, 480, 600));
        content.UpdateLayout();
        return read(content);
    }
}
