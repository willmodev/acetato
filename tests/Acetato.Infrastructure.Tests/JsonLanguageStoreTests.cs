using System.IO;
using System.Text.Json.Nodes;
using Acetato.Application.Localization;
using Acetato.Infrastructure.Settings;
using FluentAssertions;
using Xunit;

namespace Acetato.Infrastructure.Tests;

/// <summary>
/// La sección <c>language</c> de settings.json (HU-39), cada test en su propia carpeta
/// temporal.
/// </summary>
public sealed class JsonLanguageStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "Acetato.Tests", Guid.NewGuid().ToString("N"));

    private string SettingsPath => Path.Combine(_directory, "settings.json");

    private JsonLanguageStore CreateStore() => new(_directory);

    private void WriteSettings(string json)
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(SettingsPath, json);
    }

    [Fact]
    public void Without_file_it_is_match_windows()
    {
        CreateStore().Load().Should().Be(LanguageChoice.System);
    }

    [Fact]
    public void File_from_before_this_version_is_match_windows()
    {
        WriteSettings("""{ "version": 1, "hotkeys": {}, "welcome": { "seen": true } }""");

        CreateStore().Load().Should().Be(LanguageChoice.System);
    }

    [Theory]
    [InlineData("""{ "language": { "choice": "fr" } }""")]
    [InlineData("""{ "language": { "choice": "EN" } }""")]
    [InlineData("""{ "language": { "choice": 2 } }""")]
    [InlineData("""{ "language": "en" }""")]
    [InlineData("not json")]
    public void Odd_or_damaged_values_are_match_windows(string json)
    {
        WriteSettings(json);

        CreateStore().Load().Should().Be(LanguageChoice.System);
    }

    [Theory]
    [InlineData(LanguageChoice.System, "system")]
    [InlineData(LanguageChoice.Spanish, "es")]
    [InlineData(LanguageChoice.English, "en")]
    public void The_choice_is_remembered_with_its_value(LanguageChoice choice, string value)
    {
        CreateStore().Save(choice);

        CreateStore().Load().Should().Be(choice);
        var root = JsonNode.Parse(File.ReadAllText(SettingsPath))!.AsObject();
        root["language"]!["choice"]!.GetValue<string>().Should().Be(value);
    }

    [Fact]
    public void Saving_keeps_the_other_sections()
    {
        WriteSettings("""{ "version": 1, "hotkeys": { "Toggle": "Ctrl+Alt+D" }, "drawing": { "inkPairs": true }, "welcome": { "seen": true } }""");

        CreateStore().Save(LanguageChoice.English);

        var root = JsonNode.Parse(File.ReadAllText(SettingsPath))!.AsObject();
        root["hotkeys"]!["Toggle"]!.GetValue<string>().Should().Be("Ctrl+Alt+D");
        root["drawing"]!["inkPairs"]!.GetValue<bool>().Should().BeTrue();
        root["welcome"]!["seen"]!.GetValue<bool>().Should().BeTrue();
        root["language"]!["choice"]!.GetValue<string>().Should().Be("en");
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
