# SPEC 17 — Acetato en inglés (HU-39)

> **Estado:** Implementado · **Depende de:** SPEC 05 (HU-21) — atajos configurables, SPEC 12 (HU-29) — `settings.json` por secciones, SPEC 13 (HU-32, HU-33) — avisos de error y «Acerca de», SPEC 16 (HU-37, HU-38) — bloque «Inicio» y bienvenida · **Fecha:** 2026-11-29
> **Objetivo:** Que Acetato muestre todos sus textos en inglés o en español según el idioma de Windows, y que el usuario pueda cambiarlo al instante desde Ajustes.

---

## Por qué existe este spec

- Todos los competidores tienen inglés. Sin inglés, Acetato solo se puede vender a quien habla español. Es el punto B3 de `docs/lanzamiento-y-monetizacion.md`.
- Hoy cada texto está escrito dentro de su pantalla: en la barra, en Ajustes, en la bandeja, en la bienvenida, en los avisos de Windows y en los nombres de las teclas. Para tener dos idiomas, esos textos tienen que salir a un lugar aparte, un archivo por idioma.
- Conviene hacerlo antes de la prueba gratis con suscripción (B2), para que sus pantallas nazcan ya en los dos idiomas.

---

## Alcance

### Dentro

- **Bloque nuevo «Idioma»** arriba de todo en Ajustes, encima de «Inicio». Tiene tres botones pegados: **«Como Windows | Español | English»**. Viene en «Como Windows». «Español» y «English» se escriben siempre en su propio idioma, para que cada quien encuentre el suyo aunque no entienda el otro.
- **«Como Windows»:** si Windows está en cualquier variante de español (de España, de Colombia, de México…), Acetato sale en español. Con cualquier otro idioma sale en inglés.
- **El cambio es instantáneo.** Al tocar un botón cambian enseguida, sin reiniciar:
  - Ajustes, que está abierto en ese momento.
  - Los textos que salen al pasar el mouse por los botones de la barra.
  - El menú del ícono junto al reloj.
  - La tarjeta de bienvenida, si está abierta.
  - Los nombres de las teclas en los atajos.
- **Los avisos de Windows** que ya están en pantalla se quedan como salieron; los siguientes salen en el idioma nuevo.
- **Se recuerda la elección** en `settings.json`, en una sección nueva, sin tocar las demás. Si la sección no existe o trae un valor que no se entiende, cuenta como «Como Windows». Así, quien ya usaba Acetato sigue viéndolo en español si su Windows está en español.
- **Se traduce todo lo que ve el usuario:**
  - La barra, Ajustes (títulos, filas, notas, botones y mensajes de error de los atajos), el menú de la bandeja y la tarjeta de bienvenida.
  - Los avisos de Windows de errores y de atajos.
  - Los nombres de las teclas: «Shift» en vez de «Mayús», «Backspace» en vez de «Retroceso», «Del» en vez de «Supr».
  - El nombre del reporte que queda en el escritorio: «Acetato-report-…zip».
- **Inglés de Estados Unidos**, siguiendo la lista de palabras clave de este spec.
- **Design system:** se agregan el bloque «Idioma» en el panel de Ajustes, las reglas para escribir en inglés y la lista de palabras clave. Se hace primero en el artefacto «Acetato» y luego en la copia del proyecto.
- **Backlog:** se crea la HU-39 en `BACKLOG.md` y se marca B3 como hecho en el plan de lanzamiento.

### Fuera de alcance (para otros specs)

- Otros idiomas, como portugués o francés.
- Versiones en inglés de los dibujos de muestra del design system.
- Traducir lo que solo lee soporte: el registro de errores y el archivo de diagnóstico dentro del reporte.
- El README, la ficha de la Store y la web en inglés, que son de las etapas 4 y 5 del lanzamiento.
- Seguir al instante un cambio del idioma de Windows con Acetato abierto. Ese cambio se nota al volver a abrir Acetato; Windows mismo pide cerrar sesión para cambiar su idioma.

---

## Modelo de datos y cambios por capa

La idea en una frase: los textos salen de las pantallas a **dos archivos de textos**, uno en español y otro en inglés. Cada pantalla pide «el texto de tal clave» en vez de tenerlo escrito. Es como un menú de restaurante impreso en dos idiomas: el plato es el mismo, solo cambia la hoja que se le entrega a cada cliente.

### Domain

Este spec no agrega nada a Domain.

### Application

```csharp
// Localization/LanguageChoice.cs — lo que el usuario eligió en Ajustes.
public enum LanguageChoice { System, Spanish, English }   // System = «Como Windows»

// Localization/UiLanguage.cs — el idioma que de verdad se muestra.
public enum UiLanguage { Spanish, English }

// Abstractions/ILanguageStore.cs — puerto: guardar y leer la elección.
public interface ILanguageStore
{
    LanguageChoice Load();               // sin sección o valor raro → System
    void Save(LanguageChoice choice);
}

// Abstractions/ISystemLanguage.cs — puerto: ¿Windows está en español?
public interface ISystemLanguage
{
    bool IsSpanish { get; }
}
```

- `Localization/LanguageSettings` (nuevo): tiene `Choice`, `Current` (el `UiLanguage` resultante), el evento `Changed` y `Select(choice)`, que guarda la elección y avisa solo si el idioma mostrado cambia. Sigue el mismo patrón que `DrawingSettings`.
- `Localization/Texts.resx` (español) y `Localization/Texts.en.resx` (inglés): los dos archivos de textos, con las mismas claves. Ejemplo: `Tool.Pencil` = «Lápiz» / «Pen». El español es el idioma base.
- `Localization/TextCatalog` (nuevo): `Get(key)` devuelve el texto en el idioma de `LanguageSettings.Current`. Lo usan las tres capas de arriba, así que vive en Application.

### Infrastructure

- `Settings/JsonLanguageStore` (nuevo): una sección nueva en `%AppData%\Acetato\settings.json`, escrita con el `SettingsFile` de siempre y sin tocar las demás:

```json
{ "version": 1, "hotkeys": { … }, "welcome": { … }, "language": { "choice": "system" } }
```

  Los valores posibles son `"system"`, `"es"` y `"en"`.
- `Localization/WindowsSystemLanguage` (nuevo): lee una sola vez, al arrancar, el idioma de pantalla de Windows (`CultureInfo.CurrentUICulture`). Responde «español» para cualquier variante `es-*`.
- `ToastErrorNotifier` y `ToastHotkeyNotifier` piden sus textos a `TextCatalog` en vez de tenerlos escritos.
- `ZipProblemReportWriter` arma el nombre del reporte con `TextCatalog`: «Acetato-reporte-…» o «Acetato-report-…». Su registro y `sistema.txt` siguen en español.

### Presentation

- `Localization/Translations` (nuevo): el puente entre los archivos de textos y las pantallas. Cuando cambia el idioma, avisa a todas las pantallas a la vez y cada texto se vuelve a pedir solo.
- `Localization/TExtension` (nuevo): una forma corta de escribir en XAML «el texto de esta clave», por ejemplo `Text="{loc:T Settings.Title}"`. Reemplaza cada texto escrito en `SettingsWindow.xaml`, `ToolbarWindow.xaml`, `OverlayWindow.xaml`, `TrayIcon.xaml`, `SettingsStyles.xaml` y la tarjeta de bienvenida.
- **Los textos armados en código** pasan a usar claves:
  - `ShortcutHint` recibe una clave en vez del texto.
  - `ToolbarShortcuts`, que ya rehace los textos de la barra cuando cambia un atajo, también los rehace cuando cambia el idioma.
  - Lo mismo en `HotkeyActionLabels`, `HotkeyMessages`, `KeyChordText` (los nombres de teclas), `StartupOptionViewModel` y los mensajes de reporte de `SettingsViewModel`.
- `ViewModels/LanguageOptionViewModel` (nuevo): los tres botones del bloque «Idioma», que llaman a `LanguageSettings.Select`. `SettingsViewModel` solo suma la propiedad que lo conecta.

---

## Palabras clave en inglés

Esta es la lista que se sigue al traducir el resto de los textos. Donde había más de una opción razonable, la última columna dice cuál se descartó y por qué.

### Barra y herramientas

| Español | Inglés | Nota |
|---|---|---|
| Mover | Move | |
| Lápiz | Pen | «Pencil» suena a trazo de grafito; Epic Pen, ZoomIt y Presentify usan «Pen». |
| Resaltador | Highlighter | |
| Láser | Laser | |
| Borrador | Eraser | |
| Línea · Flecha · Rectángulo · Elipse · Texto | Line · Arrow · Rectangle · Ellipse · Text | |
| Color · Tinta | Color · Ink | «Tinta roja» → «Red ink». |
| Grosor | Thickness | «Size» se confunde con el tamaño de la letra. |
| Degradado | Gradient | |
| Deshacer · Limpiar todo | Undo · Clear all | |
| Recortar | Snip | Es la palabra de la herramienta de recortes de Windows en inglés. «Crop» suena a recortar una imagen ya hecha. |
| Pizarra | Whiteboard | |
| Puntero | Pointer | |
| Plegar barra · Ocultar barra · Mostrar barra | Collapse toolbar · Hide toolbar · Show toolbar | |
| Ajustes · Cerrar | Settings · Close | |

### Ajustes, bandeja y bienvenida

| Español | Inglés |
|---|---|
| Idioma · Como Windows | Language · Match Windows |
| Inicio · Abrir al iniciar Windows | Startup · Start with Windows |
| Se queda escondido junto al reloj | Stays hidden next to the clock |
| Dibujo · Tintas degradadas · Transformación libre | Drawing · Gradient inks · Free transform |
| Siempre activos · Solo al dibujar | Always on · Only while drawing |
| Sin atajo · Restaurar todo | No shortcut · Reset all |
| Acerca de · Copiar versión · Reportar problema · Ver bienvenida | About · Copy version · Report a problem · Show welcome |
| Activar dibujo · Salir (bandeja) | Start drawing · Exit |
| Te damos la bienvenida a Acetato · Entendido | Welcome to Acetato · Got it |
| Acetato sigue abierto junto al reloj, aunque no se vea | Acetato stays open next to the clock, even when you can't see it |

### Teclas

| Español | Inglés |
|---|---|
| Mayús · Espacio · Retroceso · Supr | Shift · Space · Backspace · Del |
| Inicio · Fin · RePág · AvPág | Home · End · PgUp · PgDn |
| Ctrl · Alt · Win · Esc · Num 0–9 | sin cambio |

---

## Plan de implementación

Cada paso deja la app compilando, con `dotnet build -warnaserror` y `dotnet test` en verde, y se puede confirmar por separado.

1. **Design system, en el artefacto «Acetato».** Agregar al panel de Ajustes el bloque «Idioma» con sus tres botones pegados, y una sección «Writing in English» con las reglas para escribir en inglés y la lista de palabras clave aprobada.
2. **Design system, en la copia del proyecto.** Pasar lo mismo a `.claude/skills/acetato-design/`: `preview/settings-panel.html` y `README.md`. Las dos copias quedan iguales antes de tocar el código.
3. **La base del idioma.** En Application: `LanguageChoice`, `UiLanguage`, los puertos `ILanguageStore` e `ISystemLanguage`, `LanguageSettings`, `TextCatalog` y los dos archivos de textos, todavía con pocas claves. Tests:
   - «Como Windows» da español con `es-CO` y `es-ES`, e inglés con `en-US` y `pt-BR`.
   - `Select` solo avisa si cambia el idioma que se muestra.
   - El catálogo devuelve el texto del idioma vigente.
4. **Guardar la elección y leer Windows.** En Infrastructure: `JsonLanguageStore` y `WindowsSystemLanguage`, registrados en el contenedor de servicios. Tests:
   - Sin sección, la elección cuenta como «Como Windows».
   - Un valor raro también cuenta como «Como Windows».
   - Al guardar, el archivo conserva las demás secciones.
5. **El puente con las pantallas, empezando por la bandeja.** `Translations` y `TExtension` en Presentation, y el menú de la bandeja pasado a claves. Prueba rápida: con `"choice": "en"` escrito a mano en `settings.json`, el menú sale en inglés.
6. **Ajustes en dos idiomas.** Los textos de `SettingsWindow.xaml` y `SettingsStyles.xaml`, más `HotkeyActionLabels`, `HotkeyMessages`, `StartupOptionViewModel` y los mensajes del reporte, pasados a claves.
7. **La barra y la bienvenida en dos idiomas.** `ShortcutHint` recibe una clave, y `ToolbarShortcuts` rehace los textos cuando cambia el idioma. Se pasan a claves `ToolbarWindow.xaml`, `OverlayWindow.xaml` y la tarjeta de bienvenida. Test: al cambiar el idioma, el texto de un botón cambia y conserva su atajo.
8. **Nombres de teclas.** `KeyChordText` elige los nombres según el idioma. Tests: `Ctrl+Mayús+Retroceso` en español y `Ctrl+Shift+Backspace` en inglés.
9. **Avisos de Windows y nombre del reporte.** `ToastErrorNotifier`, `ToastHotkeyNotifier` y `ZipProblemReportWriter` piden sus textos a `TextCatalog`. Test: el nombre del reporte en cada idioma.
10. **Bloque «Idioma» en Ajustes.** `LanguageOptionViewModel` y los tres botones arriba de «Inicio». Tests: tocar «English» cambia el idioma y lo guarda, y la opción marcada coincide con lo guardado al abrir Ajustes.
11. **Guardianes contra olvidos.** Dos tests nuevos:
    - Cada clave existe en los dos archivos de textos y no está vacía.
    - Ningún archivo XAML tiene un texto visible escrito directamente.

    Así, si alguien agrega un botón con el texto escrito a mano, el build falla.
12. **Documentos.**
    - Crear la HU-39 en `BACKLOG.md`.
    - Marcar B3 en `docs/lanzamiento-y-monetizacion.md`.
    - En `CLAUDE.md`, cambiar la regla «UI en español» por «UI en español e inglés: todo texto visible va en los archivos de textos».
13. **Prueba manual, con permiso del usuario.** Con Ajustes abierto, la tarjeta de bienvenida visible y el menú de la bandeja a mano: cambiar a English y luego a Español, y reiniciar Acetato para ver que recuerda la elección.

---

## Criterios de aceptación

### Elegir el idioma

- [x] Ajustes muestra arriba de todo el bloque «Idioma» con «Como Windows | Español | English», y en una instalación nueva viene marcado «Como Windows».
- [x] Con «Como Windows» y Windows en español, Acetato sale en español.
- [x] Con «Como Windows» y Windows en inglés u otro idioma que no sea español, Acetato sale en inglés. Se comprueba con tests, porque cambiar el idioma de Windows exige cerrar sesión.
- [x] Tocar «English» con Ajustes abierto cambia Ajustes al instante, sin cerrarlo ni reiniciar.
- [x] Después de tocar «English», los textos de los botones de la barra salen en inglés y conservan su atajo.
- [x] Después de tocar «English», el menú de la bandeja dice «Start drawing», «Settings» y «Exit».
- [x] Con la tarjeta de bienvenida abierta, tocar «English» la cambia sin cerrarla.
- [x] Tocar «Español» devuelve todo lo anterior al español.
- [x] Al reiniciar Acetato, se mantiene el idioma elegido.
- [x] Con un `settings.json` anterior a esta versión y Windows en español, Acetato sigue en español y Ajustes marca «Como Windows».
- [x] Con un valor raro en la sección `language` de `settings.json`, Acetato arranca y cuenta como «Como Windows».

### Qué se traduce

- [x] En inglés, los atajos se leen con nombres de teclas en inglés, por ejemplo «Ctrl+Shift+Backspace».
- [x] En inglés, el aviso de Windows de un error recuperado sale en inglés.
- [x] En inglés, el aviso de atajos no disponibles al arrancar sale en inglés.
- [x] En inglés, «Report a problem» deja en el escritorio un archivo «Acetato-report-….zip».
- [x] El registro de errores y el diagnóstico dentro del reporte siguen en español en los dos idiomas.
- [x] Los textos en inglés usan las palabras clave aprobadas en este spec.
- [x] En inglés, ningún texto de Ajustes, la barra, la bandeja ni la bienvenida se corta ni se sale de su espacio.

### General

- [x] `dotnet build -warnaserror` y `dotnet test` en verde.
- [x] Hay un test que falla si una clave falta en uno de los dos archivos de textos o está vacía.
- [x] Hay un test que falla si un archivo XAML tiene un texto visible escrito directamente.
- [x] El artefacto «Acetato» y la copia del proyecto describen el bloque «Idioma», las reglas para escribir en inglés y la lista de palabras clave, y se actualizaron antes del código.
- [x] La HU-39 está en `BACKLOG.md`, B3 está marcado en el plan de lanzamiento y `CLAUDE.md` tiene la regla nueva de idioma.

---

## Decisiones tomadas y descartadas

1. **Sí: el idioma sale de Windows y además se puede elegir en Ajustes** (decisión del usuario). Así, alguien con Windows en inglés puede presentar en español. **No:** usar solo el idioma de Windows, porque esa persona no tendría salida.
2. **Sí: el cambio de idioma es instantáneo** (decisión del usuario). **No:** aplicarlo al volver a abrir Acetato, aunque era más simple de construir.
3. **Sí: con un idioma que no tenemos, Acetato sale en inglés** (decisión del usuario), porque lo entiende más gente. **No:** sacarlo en español.
4. **Sí: el spec trae una lista de palabras clave aprobada y el resto se traduce al programar** (decisión del usuario). **No:** una tabla con los 120 textos, que sería larga de revisar y quedaría vieja en cuanto se agregue un botón.
5. **Sí: se traduce todo lo que ve el usuario, incluido el nombre del reporte** (decisión del usuario). **No:** traducir el registro de errores ni el diagnóstico, que solo lee soporte. Así soporte siempre los lee en un solo idioma.
6. **Sí: un bloque propio «Idioma», arriba de todo en Ajustes** (decisión del usuario). **No:** una fila dentro de «Inicio», ni juntar ambos en un bloque «General».
7. **Sí: tres botones pegados en vez de una lista desplegable** (decisión del usuario). Con dos idiomas, todo se ve de un vistazo. **No:** la lista desplegable, que esconde las opciones y habría que diseñarla desde cero.
8. **Sí: inglés de Estados Unidos** (decisión del usuario), que es el que usan Windows y casi todos los competidores. **No:** el británico.
9. **Sí: «Español» y «English» se escriben siempre en su propio idioma.** Quien no entiende el idioma actual igual encuentra el suyo.
10. **Sí: los textos van en archivos `.resx`, uno por idioma.** Es el formato estándar de .NET para traducciones: los editores lo reconocen y, si falta un texto en inglés, cae al español en vez de dejar un hueco. **No:** un archivo JSON propio, que obliga a programar lo que `.resx` ya trae. **No:** diccionarios de recursos de WPF, que no sirven para los avisos de Windows, porque esos se arman fuera de las pantallas.
11. **Sí: el catálogo de textos vive en Application.** Lo usan las pantallas (Presentation) y los avisos de Windows (Infrastructure), y Application es la única capa que ambas pueden usar.
12. **Sí: el español es el idioma base de los archivos de textos.** Es el idioma en que se escribe y se diseña Acetato. Los tests impiden que falte una clave en inglés.
13. **Sí: el idioma de Windows se lee una sola vez, al arrancar.** Windows pide cerrar sesión para cambiar su idioma, así que seguirlo en vivo no aporta nada.
14. **Sí: dos tests guardianes**, uno que compara las claves de los dos archivos y otro que busca textos escritos a mano en el XAML. Sin ellos, el próximo botón nuevo saldría solo en español sin que nadie lo note.
15. **Sí: el design system se ajusta antes del código** (decisión del usuario). Primero el artefacto «Acetato», luego la copia del proyecto. **No:** versiones en inglés de cada dibujo de muestra.
16. **Sí: se crea la HU-39 y se marca B3** (decisión del usuario), como en los specs anteriores.
17. **Sí: spec y rama propios** (`spec-17-ingles`), partiendo de `main` con el SPEC 16 ya unido.

---

## Riesgos

| Riesgo | Mitigación |
|--------|------------|
| Algunos textos se arman una vez y se guardan como texto fijo, por ejemplo el que leen los lectores de pantalla. Esos no se enterarían del cambio de idioma y quedarían en español. | Todo texto visible pasa por `Translations` o por `ToolbarShortcuts`, que se rehacen al cambiar el idioma. El paso 7 tiene un test de que el texto de un botón cambia. |
| El texto en inglés vive en un archivo aparte que acompaña al programa (`en\Acetato.Application.resources.dll`). Si al empaquetar se queda afuera, Acetato sale en español sin ningún error. | Un test pide un texto en inglés y comprueba que no sale el español. En la prueba manual se usa el `.exe` compilado, no el que se lanza desde VS Code. Se revisa de nuevo en la etapa de empaquetado. |
| El proyecto tiene apagado el manejo de idiomas en casi todas sus partes, para ahorrar tamaño (`InvariantGlobalization`). Con eso apagado, .NET no encuentra el inglés. Ya pasó algo parecido con el lápiz, que dejó de funcionar hasta que se encendió en el programa. | Ya está encendido en el programa y en los tests de Presentation. Se enciende también en los proyectos de tests que prueben textos en inglés. |
| El aviso de atajos no disponibles sale al arrancar. Si sale antes de que Acetato sepa el idioma, saldría en el idioma equivocado. | `LanguageSettings` se carga primero en `App.OnStartup`, antes de los atajos y de cualquier aviso. |
| El menú de la bandeja no sabe bien de dónde sacar sus datos al arrancar, un fallo conocido de la librería `H.NotifyIcon`. Los textos traducidos podrían no aparecer. | Los textos del menú se piden directamente a `Translations` y no dependen de esos datos inestables. Se revisa en el paso 5. |
| Un texto en inglés puede ser más largo que en español y cortarse en Ajustes o en la bienvenida. | Hay un criterio de aceptación que revisa cada pantalla en inglés. Si algo se corta, se ajusta el texto en inglés antes que el diseño. |
| No se puede probar a mano «Como Windows» con Windows en inglés sin cambiar el idioma del equipo y cerrar sesión. | Lo cubren los tests de `LanguageSettings`, que simulan el idioma de Windows. A mano se prueba elegir «English» directamente. |

---

## Lo que **no** está en este spec

- Otros idiomas, como portugués o francés.
- Versiones en inglés de los dibujos de muestra del design system.
- Traducir el registro de errores y el diagnóstico del reporte.
- El README, la ficha de la Store y la web en inglés.
- Seguir al instante un cambio del idioma de Windows con Acetato abierto.

Cada uno, si llega, va en su propio spec.
