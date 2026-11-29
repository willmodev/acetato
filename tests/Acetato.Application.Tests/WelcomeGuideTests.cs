using Acetato.Application.Abstractions;
using Acetato.Application.Welcome;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Acetato.Application.Tests;

/// <summary>Tarjeta de bienvenida (HU-38): cuándo sale y cuándo cuenta como vista.</summary>
public sealed class WelcomeGuideTests
{
    private readonly IWelcomeStore _store = Substitute.For<IWelcomeStore>();

    private WelcomeGuide Create(bool seen)
    {
        _store.WasSeen().Returns(seen);
        return new WelcomeGuide(_store);
    }

    [Fact]
    public void Starts_closed()
    {
        Create(seen: false).IsOpen.Should().BeFalse();
    }

    [Fact]
    public void Shows_the_first_time()
    {
        var guide = Create(seen: false);

        guide.ShowIfFirstTime();

        guide.IsOpen.Should().BeTrue();
    }

    [Fact]
    public void Does_not_show_once_seen()
    {
        var guide = Create(seen: true);

        guide.ShowIfFirstTime();

        guide.IsOpen.Should().BeFalse();
    }

    [Fact]
    public void Dismiss_closes_and_marks_it_seen()
    {
        var guide = Create(seen: false);
        guide.ShowIfFirstTime();

        guide.Dismiss();

        guide.IsOpen.Should().BeFalse();
        _store.Received(1).MarkSeen();
    }

    [Fact]
    public void After_dismiss_it_does_not_show_again_in_the_session()
    {
        var guide = Create(seen: false);
        guide.ShowIfFirstTime();
        guide.Dismiss();

        guide.ShowIfFirstTime();

        guide.IsOpen.Should().BeFalse();
    }

    [Fact]
    public void Show_opens_it_even_if_seen()
    {
        var guide = Create(seen: true);

        guide.Show();

        guide.IsOpen.Should().BeTrue();
    }

    [Fact]
    public void Only_dismiss_marks_it_seen()
    {
        var guide = Create(seen: false);

        guide.ShowIfFirstTime();
        guide.ShowIfFirstTime();

        _store.DidNotReceive().MarkSeen();
    }

    [Fact]
    public void Dismiss_while_closed_does_nothing()
    {
        var guide = Create(seen: false);

        guide.Dismiss();

        _store.DidNotReceive().MarkSeen();
    }

    [Fact]
    public void Reads_the_store_once_per_session()
    {
        var guide = Create(seen: true);

        guide.ShowIfFirstTime();
        guide.ShowIfFirstTime();

        _store.Received(1).WasSeen();
    }

    [Fact]
    public void Raises_changed_on_open_and_close_only()
    {
        var guide = Create(seen: false);
        int changes = 0;
        guide.Changed += (_, _) => changes++;

        guide.ShowIfFirstTime();
        guide.Show();
        guide.Dismiss();

        changes.Should().Be(2);
    }
}
