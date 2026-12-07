using System.Globalization;
using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using Acetato.Application.Subscription;
using Acetato.Domain;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Acetato.Presentation.ViewModels;

/// <summary>
/// Bloque «Suscripción» de Ajustes (HU-40): el estado («Prueba: termina el 15 de
/// diciembre», «Prueba», «Activa» o «Sin suscripción») y «Administrar suscripción», que
/// abre la cuenta de Microsoft en el navegador. La fecha sigue el idioma vigente, sin año.
/// </summary>
public sealed partial class SubscriptionOptionViewModel : ObservableObject, IDisposable
{
    /// <summary>Donde se administran las suscripciones de la Microsoft Store.</summary>
    public static readonly Uri ManageAddress = new("https://account.microsoft.com/services");

    private readonly SubscriptionGate _gate;
    private readonly TextCatalog _texts;
    private readonly IWebLinkLauncher _links;

    public SubscriptionOptionViewModel(SubscriptionGate gate, TextCatalog texts, IWebLinkLauncher links)
    {
        ArgumentNullException.ThrowIfNull(gate);
        ArgumentNullException.ThrowIfNull(texts);
        ArgumentNullException.ThrowIfNull(links);
        _gate = gate;
        _texts = texts;
        _links = links;
        _gate.Changed += OnGateChanged;
    }

    /// <summary>El estado de la suscripción, en el idioma vigente.</summary>
    public string State => StateText(_gate.Status);

    /// <summary>Rehace el estado en el idioma vigente.</summary>
    public void RefreshTexts() => OnPropertyChanged(nameof(State));

    public void Dispose() => _gate.Changed -= OnGateChanged;

    /// <summary>«Administrar suscripción».</summary>
    [RelayCommand]
    private void Manage() => _links.Open(ManageAddress);

    private string StateText(SubscriptionStatus status) => status switch
    {
        { State: SubscriptionState.Active } => _texts.Get("Subscription.StateActive"),
        { State: SubscriptionState.Trial, TrialEndsOn: { } endsOn } =>
            _texts.Format("Subscription.StateTrialEnds", endsOn.ToString(_texts.Get("Subscription.TrialDateFormat"), DateCulture())),
        { State: SubscriptionState.Trial } => _texts.Get("Subscription.StateTrial"),
        _ => _texts.Get("Subscription.StateNone"),
    };

    // Los nombres de los meses salen del idioma de la interfaz, no del de Windows.
    private CultureInfo DateCulture() =>
        CultureInfo.GetCultureInfo(_texts.Language == UiLanguage.English ? "en-US" : "es-ES");

    private void OnGateChanged(object? sender, EventArgs e) => RefreshTexts();
}
