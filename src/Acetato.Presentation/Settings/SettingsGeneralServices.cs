using Acetato.Application.Abstractions;
using Acetato.Application.Localization;

namespace Acetato.Presentation.Settings;

/// <summary>
/// Lo que necesitan los bloques generales de Ajustes: «Idioma» (HU-39) e «Inicio» (HU-37),
/// más el catálogo de textos de toda la ventana. Van juntos para no pasar de cinco
/// parámetros (S107).
/// </summary>
/// <param name="Startup">Abrir al iniciar Windows.</param>
/// <param name="Language">La elección de idioma, que cambia el bloque «Idioma».</param>
/// <param name="Texts">Los textos de la ventana en el idioma vigente.</param>
public sealed record SettingsGeneralServices(IStartupRegistration Startup, LanguageSettings Language, TextCatalog Texts);
