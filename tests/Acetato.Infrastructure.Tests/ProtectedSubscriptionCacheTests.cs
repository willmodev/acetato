using System.IO;
using System.Text;
using Acetato.Application.Subscription;
using Acetato.Domain;
using Acetato.Infrastructure.Subscription;
using FluentAssertions;
using Xunit;

namespace Acetato.Infrastructure.Tests;

/// <summary>La nota cifrada de la suscripción (HU-40), cada test en su propia carpeta temporal.</summary>
public sealed class ProtectedSubscriptionCacheTests : IDisposable
{
    private static readonly CachedSubscription Trial = new(
        SubscriptionStatus.Trial(new DateOnly(2026, 12, 15)),
        new DateTimeOffset(2026, 12, 8, 9, 0, 0, TimeSpan.FromHours(-5)));

    private readonly string _directory = Path.Combine(Path.GetTempPath(), "Acetato.Tests", Guid.NewGuid().ToString("N"));

    private string FilePath => Path.Combine(_directory, "subscription.dat");

    private ProtectedSubscriptionCache CreateCache() => new(_directory);

    [Fact]
    public void Without_file_there_is_no_note()
    {
        CreateCache().Load().Should().BeNull();
    }

    [Fact]
    public void What_is_saved_reads_back_the_same()
    {
        CreateCache().Save(Trial);

        CreateCache().Load().Should().Be(Trial);
    }

    [Fact]
    public void An_active_note_without_trial_date_reads_back_the_same()
    {
        var active = new CachedSubscription(SubscriptionStatus.Active, Trial.ConfirmedAt);

        CreateCache().Save(active);

        CreateCache().Load().Should().Be(active);
    }

    [Fact]
    public void The_file_does_not_show_the_state_in_plain_sight()
    {
        CreateCache().Save(Trial);

        var bytes = File.ReadAllBytes(FilePath);
        Encoding.UTF8.GetString(bytes).Should().NotContain("trial");
        Encoding.Unicode.GetString(bytes).Should().NotContain("trial");
    }

    [Fact]
    public void A_damaged_file_counts_as_no_note()
    {
        CreateCache().Save(Trial);
        var bytes = File.ReadAllBytes(FilePath);
        bytes[bytes.Length / 2] ^= 0xFF;
        File.WriteAllBytes(FilePath, bytes);

        CreateCache().Load().Should().BeNull();
    }

    [Fact]
    public void A_file_edited_by_hand_counts_as_no_note()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(FilePath, """{ "state": "active", "confirmedAt": "2026-12-08T09:00:00-05:00" }""");

        CreateCache().Load().Should().BeNull();
    }

    [Fact]
    public void Saving_again_replaces_the_note()
    {
        CreateCache().Save(Trial);
        var active = new CachedSubscription(SubscriptionStatus.Active, Trial.ConfirmedAt.AddDays(1));

        CreateCache().Save(active);

        CreateCache().Load().Should().Be(active);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
