using Acetato.Application.Abstractions;
using Acetato.Presentation.ViewModels;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>Bloque «Inicio» de Ajustes (HU-37): el interruptor muestra lo que Windows tiene.</summary>
public sealed class StartupOptionViewModelTests
{
    private readonly IStartupRegistration _registration = Substitute.For<IStartupRegistration>();

    private StartupOptionViewModel Create(bool enabledInWindows)
    {
        _registration.IsEnabled.Returns(enabledInWindows);
        return new StartupOptionViewModel(_registration, TestLanguage.Catalog());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Shows_what_windows_has(bool enabledInWindows)
    {
        var option = Create(enabledInWindows);

        option.IsEnabled.Should().Be(enabledInWindows);
        option.Hint.Should().Be("Se queda escondido junto al reloj");
    }

    [Fact]
    public void Turning_on_adds_it_to_windows()
    {
        var option = Create(enabledInWindows: false);
        _registration.TryEnable().Returns(true);

        option.IsEnabled = true;

        _registration.Received(1).TryEnable();
        option.IsEnabled.Should().BeTrue();
    }

    [Fact]
    public void Turning_off_removes_it_from_windows()
    {
        var option = Create(enabledInWindows: true);
        _registration.TryDisable().Returns(true);

        option.IsEnabled = false;

        _registration.Received(1).TryDisable();
        option.IsEnabled.Should().BeFalse();
    }

    [Fact]
    public void Refused_change_goes_back_and_says_so()
    {
        var option = Create(enabledInWindows: false);
        _registration.TryEnable().Returns(false);
        var changed = new List<string?>();
        option.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        option.IsEnabled = true;

        option.IsEnabled.Should().BeFalse();
        option.Hint.Should().Be("No se pudo cambiar");
        changed.Should().Contain(nameof(StartupOptionViewModel.IsEnabled));
    }

    [Fact]
    public void A_later_change_that_works_clears_the_refusal()
    {
        var option = Create(enabledInWindows: false);
        _registration.TryEnable().Returns(false, true);

        option.IsEnabled = true;
        option.IsEnabled = true;

        option.IsEnabled.Should().BeTrue();
        option.Hint.Should().Be("Se queda escondido junto al reloj");
    }

    [Fact]
    public void Setting_the_same_value_does_not_touch_windows()
    {
        var option = Create(enabledInWindows: true);

        option.IsEnabled = true;

        _registration.DidNotReceive().TryEnable();
        _registration.DidNotReceive().TryDisable();
    }
}
