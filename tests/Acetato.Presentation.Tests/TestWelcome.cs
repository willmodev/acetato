using Acetato.Application.Abstractions;
using Acetato.Application.Welcome;
using Acetato.Presentation.ViewModels;
using NSubstitute;

namespace Acetato.Presentation.Tests;

/// <summary>Tarjeta de bienvenida (HU-38) con un almacén falso.</summary>
internal static class TestWelcome
{
    /// <summary>
    /// Tarjeta ya vista por defecto: así los tests de la barra no abren su ventanita en
    /// pantalla al mostrar la capa.
    /// </summary>
    public static WelcomeCardViewModel Card(IOverlayController controller, ToolbarShortcuts shortcuts, bool seen = true) =>
        new(Guide(seen), controller, shortcuts, Substitute.For<IToolbarWindowStyler>());

    /// <summary>Guía con un almacén que dice si ya se vio.</summary>
    public static WelcomeGuide Guide(bool seen)
    {
        var store = Substitute.For<IWelcomeStore>();
        store.WasSeen().Returns(seen);
        return new WelcomeGuide(store);
    }
}
