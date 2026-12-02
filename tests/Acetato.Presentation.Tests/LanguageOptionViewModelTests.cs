using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using Acetato.Presentation.ViewModels;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>Bloque «Idioma» de Ajustes (HU-39): tres botones pegados, siempre uno elegido.</summary>
public sealed class LanguageOptionViewModelTests
{
    private readonly ILanguageStore _store = Substitute.For<ILanguageStore>();

    private (LanguageOptionViewModel Option, LanguageSettings Settings) Create(LanguageChoice saved)
    {
        _store.Load().Returns(saved);
        var system = Substitute.For<ISystemLanguage>();
        system.IsSpanish.Returns(true);
        var settings = new LanguageSettings(_store, system);
        return (new LanguageOptionViewModel(settings), settings);
    }

    [Theory]
    [InlineData(LanguageChoice.System, true, false, false)]
    [InlineData(LanguageChoice.Spanish, false, true, false)]
    [InlineData(LanguageChoice.English, false, false, true)]
    public void Opening_settings_marks_the_saved_choice(LanguageChoice saved, bool system, bool spanish, bool english)
    {
        var (option, _) = Create(saved);

        (option.IsSystem, option.IsSpanish, option.IsEnglish).Should().Be((system, spanish, english));
    }

    [Fact]
    public void Touching_english_changes_the_language_and_saves_it()
    {
        var (option, settings) = Create(LanguageChoice.System);

        option.IsEnglish = true;

        settings.Current.Should().Be(UiLanguage.English);
        _store.Received(1).Save(LanguageChoice.English);
        (option.IsSystem, option.IsSpanish, option.IsEnglish).Should().Be((false, false, true));
    }

    [Fact]
    public void Turning_off_the_chosen_one_keeps_it_chosen()
    {
        var (option, settings) = Create(LanguageChoice.Spanish);
        var changed = new List<string?>();
        option.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        option.IsSpanish = false;

        settings.Choice.Should().Be(LanguageChoice.Spanish);
        option.IsSpanish.Should().BeTrue();
        changed.Should().Contain(nameof(LanguageOptionViewModel.IsSpanish));
        _store.DidNotReceive().Save(Arg.Any<LanguageChoice>());
    }
}
