using System.Runtime.InteropServices;
using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using CommunityToolkit.WinUI.Notifications;
using Microsoft.Extensions.Logging;

namespace Acetato.Infrastructure.Settings;

/// <summary>
/// Notificación de Windows con los problemas de atajos al arrancar (HU-21). Lleva
/// el argumento <c>action=settings</c> y solo atiende ese argumento en el evento
/// global de activación de CommunityToolkit. Si el aviso no sale, se anota (HU-32). Sale
/// en el idioma vigente (HU-39); uno que ya está en pantalla no cambia.
/// </summary>
public sealed partial class ToastHotkeyNotifier : IHotkeyNotifier, IDisposable
{
    private const string ActionArgument = "action";
    private const string SettingsValue = "settings";

    private readonly ILogger _logger;
    private readonly TextCatalog _texts;

    public ToastHotkeyNotifier(ILogger<ToastHotkeyNotifier> logger, TextCatalog texts)
    {
        _logger = logger;
        _texts = texts;
        ToastNotificationManagerCompat.OnActivated += OnToastActivated;
    }

    public event EventHandler? SettingsRequested;

    public void NotifyStartupProblems(int unavailableCount, bool settingsWereReset)
    {
        if (unavailableCount <= 0 && !settingsWereReset)
        {
            return;
        }

        try
        {
            var builder = new ToastContentBuilder().AddArgument(ActionArgument, SettingsValue);
            foreach (string line in Lines(unavailableCount, settingsWereReset))
            {
                builder.AddText(line);
            }

            builder.Show();
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException)
        {
            // Best-effort: la fila «No disponible» en Ajustes sigue avisando.
            LogToastFailed(ex);
        }
    }

    public void Dispose() => ToastNotificationManagerCompat.OnActivated -= OnToastActivated;

    private List<string> Lines(int unavailableCount, bool settingsWereReset)
    {
        var lines = new List<string>(2);
        if (unavailableCount == 1)
        {
            lines.Add(_texts.Get("Hotkey.ToastOneUnavailable"));
        }
        else if (unavailableCount > 1)
        {
            lines.Add(_texts.Format("Hotkey.ToastManyUnavailable", unavailableCount));
        }

        if (settingsWereReset)
        {
            lines.Add(_texts.Get("Hotkey.ToastSettingsReset"));
        }

        return lines;
    }

    // Clic en el toast: solo los avisos de atajos piden Ajustes.
    private void OnToastActivated(ToastNotificationActivatedEventArgsCompat e)
    {
        var arguments = ToastArguments.Parse(e.Argument);
        if (arguments.Contains(ActionArgument, SettingsValue))
        {
            SettingsRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "No salió el aviso de Windows de los atajos")]
    private partial void LogToastFailed(Exception exception);
}
