using Acetato.Infrastructure.Localization;
using FluentAssertions;
using Xunit;

namespace Acetato.Infrastructure.Tests;

/// <summary>Idioma de Windows para «Como Windows» (HU-39).</summary>
public sealed class WindowsSystemLanguageTests
{
    [Theory]
    [InlineData("es-CO", true)]
    [InlineData("es-ES", true)]
    [InlineData("en-US", false)]
    [InlineData("pt-BR", false)]
    public void Any_spanish_variant_counts_as_spanish(string culture, bool expected)
    {
        new WindowsSystemLanguage(culture).IsSpanish.Should().Be(expected);
    }
}
