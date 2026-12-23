using System.Globalization;
using System.Text.Json;
using Acetato.Application.Subscription;
using Acetato.Domain;

namespace Acetato.Infrastructure.Subscription;

/// <summary>
/// Pasa la nota de la suscripción (HU-40) a su JSON pequeño y de vuelta. Las fechas van
/// en formato ISO y sin depender del idioma de Windows. Un JSON con un valor que no se
/// entiende lanza <see cref="FormatException"/> o <see cref="JsonException"/>.
/// </summary>
internal static class SubscriptionNoteCodec
{
    private const string DateFormat = "yyyy-MM-dd";
    private const string InstantFormat = "yyyy-MM-ddTHH:mm:sszzz";

    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public static byte[] Encode(CachedSubscription entry)
    {
        var note = new SubscriptionNoteJson(
            StateName(entry.Status.State),
            entry.Status.TrialEndsOn?.ToString(DateFormat, CultureInfo.InvariantCulture),
            entry.ConfirmedAt.ToString(InstantFormat, CultureInfo.InvariantCulture));
        return JsonSerializer.SerializeToUtf8Bytes(note, Options);
    }

    public static CachedSubscription Decode(byte[] json)
    {
        var note = JsonSerializer.Deserialize<SubscriptionNoteJson>(json, Options)
            ?? throw new FormatException("La nota está vacía");
        var endsOn = note.TrialEndsOn is null
            ? (DateOnly?)null
            : DateOnly.ParseExact(note.TrialEndsOn, DateFormat, CultureInfo.InvariantCulture);
        var confirmedAt = DateTimeOffset.ParseExact(
            note.ConfirmedAt ?? throw new FormatException("La nota no tiene fecha"),
            InstantFormat,
            CultureInfo.InvariantCulture);
        return new CachedSubscription(new SubscriptionStatus(ParseState(note.State), endsOn), confirmedAt);
    }

    private static string StateName(SubscriptionState state) => state switch
    {
        SubscriptionState.Trial => "trial",
        SubscriptionState.Active => "active",
        _ => "none",
    };

    private static SubscriptionState ParseState(string? name) => name switch
    {
        "trial" => SubscriptionState.Trial,
        "active" => SubscriptionState.Active,
        "none" => SubscriptionState.None,
        _ => throw new FormatException("Estado de suscripción desconocido"),
    };
}
