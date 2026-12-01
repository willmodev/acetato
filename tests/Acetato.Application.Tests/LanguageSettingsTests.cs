using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Acetato.Application.Tests;

/// <summary>Idioma de Acetato (HU-39): «Como Windows» y cuándo se avisa de un cambio.</summary>
public sealed class LanguageSettingsTests
{
    private readonly ILanguageStore _store = Substitute.For<ILanguageStore>();

    private LanguageSettings Create(LanguageChoice saved, string windowsCulture)
    {
        _store.Load().Returns(saved);
        var system = Substitute.For<ISystemLanguage>();
        system.IsSpanish.Returns(CultureNames.IsSpanish(windowsCulture));
        return new LanguageSettings(_store, system);
    }

    [Theory]
    [InlineData("es-CO", UiLanguage.Spanish)]
    [InlineData("es-ES", UiLanguage.Spanish)]
    [InlineData("es-MX", UiLanguage.Spanish)]
    [InlineData("es", UiLanguage.Spanish)]
    [InlineData("en-US", UiLanguage.English)]
    [InlineData("pt-BR", UiLanguage.English)]
    [InlineData("", UiLanguage.English)]
    public void Match_Windows_shows_spanish_only_with_windows_in_spanish(string culture, UiLanguage expected)
    {
        Create(LanguageChoice.System, culture).Current.Should().Be(expected);
    }

    [Theory]
    [InlineData(LanguageChoice.Spanish, "en-US", UiLanguage.Spanish)]
    [InlineData(LanguageChoice.English, "es-CO", UiLanguage.English)]
    public void An_explicit_choice_ignores_windows(LanguageChoice choice, string culture, UiLanguage expected)
    {
        Create(choice, culture).Current.Should().Be(expected);
    }

    [Fact]
    public void Starts_with_the_saved_choice()
    {
        Create(LanguageChoice.English, "es-CO").Choice.Should().Be(LanguageChoice.English);
    }

    [Fact]
    public void Select_saves_and_notifies_when_the_shown_language_changes()
    {
        var settings = Create(LanguageChoice.System, "es-CO");
        int changes = 0;
        settings.Changed += (_, _) => changes++;

        settings.Select(LanguageChoice.English);

        settings.Current.Should().Be(UiLanguage.English);
        changes.Should().Be(1);
        _store.Received(1).Save(LanguageChoice.English);
    }

    [Fact]
    public void Select_saves_but_does_not_notify_when_the_shown_language_stays()
    {
        var settings = Create(LanguageChoice.System, "en-US");
        int changes = 0;
        settings.Changed += (_, _) => changes++;

        settings.Select(LanguageChoice.English);

        changes.Should().Be(0);
        settings.Choice.Should().Be(LanguageChoice.English);
        _store.Received(1).Save(LanguageChoice.English);
    }

    [Fact]
    public void Selecting_the_same_choice_does_nothing()
    {
        var settings = Create(LanguageChoice.Spanish, "es-CO");

        settings.Select(LanguageChoice.Spanish);

        _store.DidNotReceive().Save(Arg.Any<LanguageChoice>());
    }
}
