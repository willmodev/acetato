using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using Acetato.Domain;
using Acetato.Presentation.Settings;
using NSubstitute;

namespace Acetato.Presentation.Tests;

/// <summary>Bloques «Idioma», «Inicio» y «Suscripción» de Ajustes (HU-39, HU-37, HU-40) con dobles.</summary>
internal static class TestGeneral
{
    /// <summary>
    /// Inicio apagado, un idioma que empieza en <paramref name="language"/> y la suscripción
    /// activa.
    /// </summary>
    public static SettingsGeneralServices Services(LanguageSettings? language = null)
    {
        var settings = language ?? TestLanguage.Create();
        return new SettingsGeneralServices(
            Substitute.For<IStartupRegistration>(),
            settings,
            new TextCatalog(settings),
            TestSubscription.Gate(SubscriptionStatus.Active),
            Substitute.For<IWebLinkLauncher>());
    }
}
