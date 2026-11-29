using System.IO;
using System.Text.Json.Nodes;
using Acetato.Infrastructure.Settings;
using FluentAssertions;
using Xunit;

namespace Acetato.Infrastructure.Tests;

/// <summary>
/// La sección <c>welcome</c> de settings.json (HU-38), cada test en su propia carpeta
/// temporal.
/// </summary>
public sealed class JsonWelcomeStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "Acetato.Tests", Guid.NewGuid().ToString("N"));

    private string SettingsPath => Path.Combine(_directory, "settings.json");

    private JsonWelcomeStore CreateStore() => new(_directory);

    private void WriteSettings(string json)
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(SettingsPath, json);
    }

    [Fact]
    public void Without_file_it_was_not_seen()
    {
        CreateStore().WasSeen().Should().BeFalse();
    }

    [Fact]
    public void File_from_before_this_version_counts_as_not_seen()
    {
        WriteSettings("""{ "version": 1, "hotkeys": {}, "drawing": { "inkPairs": true } }""");

        CreateStore().WasSeen().Should().BeFalse();
    }

    [Fact]
    public void Mark_seen_is_remembered()
    {
        CreateStore().MarkSeen();

        CreateStore().WasSeen().Should().BeTrue();
    }

    [Fact]
    public void Mark_seen_keeps_the_other_sections()
    {
        WriteSettings("""{ "version": 1, "hotkeys": { "Toggle": "Ctrl+Alt+D" }, "drawing": { "inkPairs": true }, "session": { "tool": "Pen" } }""");

        CreateStore().MarkSeen();

        var root = JsonNode.Parse(File.ReadAllText(SettingsPath))!.AsObject();
        root["hotkeys"]!["Toggle"]!.GetValue<string>().Should().Be("Ctrl+Alt+D");
        root["drawing"]!["inkPairs"]!.GetValue<bool>().Should().BeTrue();
        root["session"]!["tool"]!.GetValue<string>().Should().Be("Pen");
        root["welcome"]!["seen"]!.GetValue<bool>().Should().BeTrue();
    }

    [Theory]
    [InlineData("""{ "welcome": { "seen": false } }""")]
    [InlineData("""{ "welcome": { "seen": "yes" } }""")]
    [InlineData("""{ "welcome": true }""")]
    [InlineData("not json")]
    public void Odd_or_damaged_values_count_as_not_seen(string json)
    {
        WriteSettings(json);

        CreateStore().WasSeen().Should().BeFalse();
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
