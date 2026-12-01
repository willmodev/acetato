using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using Acetato.Presentation.Settings;
using NSubstitute;

namespace Acetato.Presentation.Tests;

/// <summary>Bloques «Idioma» e «Inicio» de Ajustes (HU-39, HU-37) con dobles.</summary>
internal static class TestGeneral
{
    /// <summary>Inicio apagado y un idioma que empieza en <paramref name="language"/>.</summary>
    public static SettingsGeneralServices Services(LanguageSettings? language = null)
    {
        var settings = language ?? TestLanguage.Create();
        return new SettingsGeneralServices(Substitute.For<IStartupRegistration>(), settings, new TextCatalog(settings));
    }
}
