using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using NSubstitute;

namespace Acetato.Presentation.Tests;

/// <summary>Idioma de prueba (HU-39), con Windows en español y sin archivo.</summary>
internal static class TestLanguage
{
    /// <summary>Un idioma que empieza en <paramref name="choice"/>.</summary>
    public static LanguageSettings Create(LanguageChoice choice = LanguageChoice.Spanish)
    {
        var store = Substitute.For<ILanguageStore>();
        store.Load().Returns(choice);
        var system = Substitute.For<ISystemLanguage>();
        system.IsSpanish.Returns(true);
        return new LanguageSettings(store, system);
    }

    /// <summary>Un catálogo de textos que empieza en <paramref name="choice"/>.</summary>
    public static TextCatalog Catalog(LanguageChoice choice = LanguageChoice.Spanish) => new(Create(choice));
}
