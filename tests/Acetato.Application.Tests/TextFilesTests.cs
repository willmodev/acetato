using System.Collections;
using System.Globalization;
using System.Resources;
using Acetato.Application.Localization;
using FluentAssertions;
using Xunit;

namespace Acetato.Application.Tests;

/// <summary>
/// Guardián de los archivos de textos (HU-39): cada clave está en español y en inglés, y
/// ninguna está vacía. Así, un botón nuevo no puede salir solo en español sin que falle el
/// build. Lee los textos ya compilados, así que también falla si el inglés no viaja con el
/// programa.
/// </summary>
public sealed class TextFilesTests
{
    private static readonly ResourceManager Texts =
        new("Acetato.Application.Localization.Texts", typeof(TextCatalog).Assembly);

    private static Dictionary<string, string> Read(CultureInfo culture)
    {
        var set = Texts.GetResourceSet(culture, createIfNotExists: true, tryParents: false);
        set.Should().NotBeNull($"debe existir el archivo de textos de «{culture.Name}»");
        return set!.Cast<DictionaryEntry>().ToDictionary(entry => (string)entry.Key, entry => entry.Value as string ?? string.Empty, StringComparer.Ordinal);
    }

    [Fact]
    public void Every_key_is_in_both_languages()
    {
        var spanish = Read(CultureInfo.InvariantCulture);
        var english = Read(CultureInfo.GetCultureInfo("en"));

        english.Keys.Should().BeEquivalentTo(spanish.Keys);
    }

    [Fact]
    public void No_text_is_empty()
    {
        var all = Read(CultureInfo.InvariantCulture).Concat(Read(CultureInfo.GetCultureInfo("en")));

        all.Should().AllSatisfy(pair => pair.Value.Should().NotBeNullOrWhiteSpace($"la clave «{pair.Key}» no puede estar vacía"));
    }

    [Fact]
    public void Keys_have_no_commas_so_the_xaml_shortcut_can_use_them()
    {
        Read(CultureInfo.InvariantCulture).Keys.Should().AllSatisfy(key => key.Should().NotContain(","));
    }
}
