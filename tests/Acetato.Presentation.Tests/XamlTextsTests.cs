using System.IO;
using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>
/// Guardián de las pantallas (HU-39): ningún archivo XAML tiene un texto visible escrito
/// directamente. Cada texto va en los archivos de textos y se pide con <c>{loc:T Clave}</c>;
/// si alguien agrega un botón con el texto escrito a mano, este test falla.
/// </summary>
public sealed partial class XamlTextsTests
{
    // Atributos que se ven en pantalla o los lee un lector de pantalla.
    [GeneratedRegex(
        @"\b(?<attribute>Text|Content|ToolTip|Header|Title|ToolTipText|AutomationProperties\.Name|AutomationProperties\.HelpText)=""(?<value>[^""]*)""",
        RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex VisibleAttribute();

    // Texto escrito entre etiquetas: <TextBlock>Hola</TextBlock>.
    [GeneratedRegex(
        """<(?<element>TextBlock|Run|Label|Button|MenuItem|ToolTip)\b[^>]*>(?<text>[^<]*\p{L}[^<]*)<""",
        RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex InnerText();

    [GeneratedRegex(@"\p{L}", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Letter();

    public static TheoryData<string> XamlFiles()
    {
        var data = new TheoryData<string>();
        foreach (string file in Directory.EnumerateFiles(PresentationDirectory(), "*.xaml", SearchOption.AllDirectories)
                     .Where(file => !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                                    && !file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
                     .Order(StringComparer.Ordinal))
        {
            data.Add(Path.GetRelativePath(PresentationDirectory(), file));
        }

        return data;
    }

    [Fact]
    public void The_screens_are_found()
    {
        XamlFiles().Should().HaveCountGreaterThan(5);
    }

    [Theory]
    [MemberData(nameof(XamlFiles))]
    public void No_visible_text_is_written_by_hand(string file)
    {
        // Los comentarios no se ven en pantalla.
        string xaml = Regex.Replace(
            File.ReadAllText(Path.Combine(PresentationDirectory(), file)),
            "<!--.*?-->",
            string.Empty,
            RegexOptions.Singleline | RegexOptions.CultureInvariant,
            TimeSpan.FromSeconds(1));

        var handWritten = VisibleAttribute().Matches(xaml)
            .Where(match => !match.Groups["value"].Value.StartsWith('{') && Letter().IsMatch(match.Groups["value"].Value))
            .Select(match => match.Value)
            .Concat(InnerText().Matches(xaml).Select(match => match.Value))
            .ToList();

        handWritten.Should().BeEmpty("cada texto visible va en los archivos de textos y se pide con {loc:T Clave}");
    }

    // Sube desde la carpeta de los tests hasta la raíz del repositorio.
    private static string PresentationDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Acetato.sln")))
        {
            directory = directory.Parent;
        }

        directory.Should().NotBeNull("los tests corren dentro del repositorio");
        return Path.Combine(directory!.FullName, "src", "Acetato.Presentation");
    }
}
