using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Acetato.Application.Tests;

/// <summary>Catálogo de textos (HU-39): da el texto del idioma vigente.</summary>
public sealed class TextCatalogTests
{
    private static (TextCatalog Catalog, LanguageSettings Settings) Create(LanguageChoice choice)
    {
        var store = Substitute.For<ILanguageStore>();
        store.Load().Returns(choice);
        var settings = new LanguageSettings(store, Substitute.For<ISystemLanguage>());
        return (new TextCatalog(settings), settings);
    }

    [Fact]
    public void Gives_the_spanish_text_in_spanish()
    {
        Create(LanguageChoice.Spanish).Catalog.Get("Tray.Exit").Should().Be("Salir");
    }

    [Fact]
    public void Gives_the_english_text_in_english()
    {
        // Si el archivo de textos en inglés no viajara con el programa, saldría «Salir».
        Create(LanguageChoice.English).Catalog.Get("Tray.Exit").Should().Be("Exit");
    }

    [Fact]
    public void Follows_the_language_when_it_changes()
    {
        var (catalog, settings) = Create(LanguageChoice.Spanish);
        int changes = 0;
        catalog.Changed += (_, _) => changes++;

        settings.Select(LanguageChoice.English);

        catalog.Language.Should().Be(UiLanguage.English);
        catalog.Get("Tray.Activate").Should().Be("Start drawing");
        changes.Should().Be(1);
    }

    [Fact]
    public void An_unknown_key_shows_the_key()
    {
        Create(LanguageChoice.Spanish).Catalog.Get("No.Existe").Should().Be("No.Existe");
    }
}
