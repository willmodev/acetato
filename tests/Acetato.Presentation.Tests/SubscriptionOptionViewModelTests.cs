using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using Acetato.Domain;
using Acetato.Presentation.ViewModels;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>El bloque «Suscripción» de Ajustes (HU-40): el estado y «Administrar suscripción».</summary>
public sealed class SubscriptionOptionViewModelTests
{
    private static readonly SubscriptionStatus TrialToDecember15 = SubscriptionStatus.Trial(new DateOnly(2026, 12, 15));

    private static string StateFor(SubscriptionStatus status, LanguageChoice language = LanguageChoice.Spanish)
    {
        using var option = new SubscriptionOptionViewModel(
            TestSubscription.Gate(status), TestLanguage.Catalog(language), Substitute.For<IWebLinkLauncher>());
        return option.State;
    }

    [Fact]
    public void Trial_shows_its_end_date()
    {
        StateFor(TrialToDecember15).Should().Be("Prueba: termina el 15 de diciembre");
    }

    [Fact]
    public void Trial_shows_its_end_date_in_english()
    {
        StateFor(TrialToDecember15, LanguageChoice.English).Should().Be("Trial: ends December 15");
    }

    [Fact]
    public void Trial_without_date_shows_only_trial()
    {
        StateFor(SubscriptionStatus.Trial(endsOn: null)).Should().Be("Prueba");
    }

    [Fact]
    public void Active_shows_active()
    {
        StateFor(SubscriptionStatus.Active).Should().Be("Activa");
        StateFor(SubscriptionStatus.Active, LanguageChoice.English).Should().Be("Active");
    }

    [Fact]
    public void None_shows_no_subscription()
    {
        StateFor(SubscriptionStatus.None).Should().Be("Sin suscripción");
        StateFor(SubscriptionStatus.None, LanguageChoice.English).Should().Be("No subscription");
    }

    [Fact]
    public void Manage_opens_the_microsoft_account()
    {
        var links = Substitute.For<IWebLinkLauncher>();
        using var option = new SubscriptionOptionViewModel(TestSubscription.Gate(SubscriptionStatus.Active), TestLanguage.Catalog(), links);

        option.ManageCommand.Execute(null);

        links.Received(1).Open(new Uri("https://account.microsoft.com/services"));
    }

    [Fact]
    public void The_state_changes_with_the_language()
    {
        var language = TestLanguage.Create();
        using var option = new SubscriptionOptionViewModel(
            TestSubscription.Gate(SubscriptionStatus.Active), new TextCatalog(language), Substitute.For<IWebLinkLauncher>());

        language.Select(LanguageChoice.English);
        option.RefreshTexts();

        option.State.Should().Be("Active");
    }
}
