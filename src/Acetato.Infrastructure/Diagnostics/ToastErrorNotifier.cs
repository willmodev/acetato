using System.IO;
using System.Runtime.InteropServices;
using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using CommunityToolkit.WinUI.Notifications;
using Microsoft.Extensions.Logging;

namespace Acetato.Infrastructure.Diagnostics;

/// <summary>
/// Aviso de Windows tras un error de la interfaz del que Acetato se recuperó (HU-32). No
/// lleva argumentos ni botones, así que hacer clic en él no abre nada. Nunca lanza: si los
/// avisos de Windows están apagados o fallan, el error ya quedó anotado y no pasa nada más.
/// Sale en el idioma vigente (HU-39). Se crea antes que el catálogo de textos, para anotar
/// los errores del arranque: hasta tenerlo, el aviso sale en español.
/// </summary>
public sealed partial class ToastErrorNotifier : IErrorNotifier
{
    private const string TitleKey = "Error.RecoveredTitle";
    private const string HintKey = "Error.RecoveredHint";

    private readonly ILogger _logger;
    private readonly Func<TextCatalog?> _texts;

    /// <param name="logger">Registro donde se anota si el aviso no sale.</param>
    /// <param name="texts">El catálogo de textos, o <c>null</c> mientras no exista.</param>
    public ToastErrorNotifier(ILogger<ToastErrorNotifier> logger, Func<TextCatalog?> texts)
    {
        _logger = logger;
        _texts = texts;
    }

    public void NotifyRecovered()
    {
        try
        {
            new ToastContentBuilder().AddText(Text(TitleKey)).AddText(Text(HintKey)).Show();
        }
        catch (Exception ex) when (ex is ExternalException or InvalidOperationException or UnauthorizedAccessException or IOException)
        {
            LogToastFailed(ex);
        }
    }

    private string Text(string key) => _texts()?.Get(key) ?? TextCatalog.Get(key, UiLanguage.Spanish);

    [LoggerMessage(Level = LogLevel.Warning, Message = "No salió el aviso de Windows del error")]
    private partial void LogToastFailed(Exception exception);
}
