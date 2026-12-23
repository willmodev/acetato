# SPEC 18 — Prueba de 7 días y suscripción (HU-40)

> **Estado:** Implementado · **Depende de:** SPEC 13 (HU-31, HU-33) — una sola copia y bloque «Acerca de» en Ajustes, SPEC 16 (HU-37, HU-38) — arranque en segundo plano y bienvenida, SPEC 17 (HU-39) — archivos de textos en español e inglés · **Fecha:** 2026-12-07
> **Objetivo:** Que Acetato solo funcione con una suscripción activa o en prueba, que muestre una ventanita para empezar la prueba de 7 días cuando no la hay y que lo pueda probar todo sin la tienda gracias a un interruptor de desarrollo.

---

## Por qué existe este spec

- Es el punto B2 de `docs/lanzamiento-y-monetizacion.md`: sin cobro no hay producto.
- Se eligió **suscripción en la Microsoft Store con prueba de 7 días que pide tarjeta, y bloqueo total sin suscripción**. La tienda da una sola prueba por cuenta de Microsoft, así que reinstalar no la reinicia, y no hace falta un servidor propio.
- La tienda solo responde «¿tiene suscripción?» cuando Acetato está instalado desde ella, y hoy no hay ese instalador. Por eso el trabajo se divide en tres specs:
  - **SPEC 18 (este):** el bloqueo, las pantallas, el apunte que permite usar Acetato sin internet y un interruptor de desarrollo que hace de tienda.
  - **SPEC 19:** el paquete para la tienda (MSIX).
  - **SPEC 20:** la conexión con el cobro real de la tienda.

---

## Alcance

### Dentro

- Al abrir, Acetato pregunta si hay suscripción. Hay tres respuestas posibles: **activa**, **en prueba** (con su fecha de fin) o **ninguna**.
- La pieza que responde es intercambiable. En este spec responde el interruptor de desarrollo; en el SPEC 20 responderá la tienda.
- Hasta el SPEC 20, la versión que va a la tienda responde siempre «activa», para no bloquear a nadie mientras la tienda no esté conectada.
- Sin suscripción, Acetato queda bloqueado:
  - no aparecen la capa ni la barra;
  - pulsar cualquier atajo de Acetato abre la ventanita de suscripción, sin dibujar ni cambiar nada;
  - el menú del ícono junto al reloj solo ofrece «Suscripción de Acetato» y «Salir».
- La ventanita de bloqueo, centrada y sobria, con el título «Prueba Acetato 7 días gratis» y dos botones: «Empezar prueba» y «Ya tengo suscripción».
- Si Acetato arranca solo con Windows (`--background`) y no hay suscripción, no se muestra la ventanita: queda solo el ícono. Sale cuando la persona abre Acetato a mano o pulsa un atajo.
- La bienvenida con los atajos (SPEC 16) sale la primera vez que Acetato queda activo, no antes.
- El apunte de la última respuesta, con su fecha, en un archivo aparte y cifrado con la llave del usuario de Windows. Sin internet vale 7 días.
- Acetato vuelve a preguntar al abrirse y una vez al día si sigue abierto. Si la suscripción vence, se bloquea en esa siguiente pregunta, nunca a mitad de un trazo.
- Un bloque «Suscripción» en Ajustes con el estado («Prueba: termina el 15 de diciembre» o «Activa») y un enlace «Administrar suscripción» a la cuenta de Microsoft.
- Todos los textos nuevos en español y en inglés.
- El interruptor de desarrollo (`--suscripcion=prueba|activa|ninguna`). Solo existe en la versión de desarrollo; la versión que va a la tienda no lo trae.

### Fuera de alcance (para otros specs)

- El paquete para la tienda (SPEC 19).
- La conexión al cobro real y el precio mensual o anual, que se configuran en la tienda (SPEC 20).
- La prueba sin tarjeta y el servidor propio.
- Una versión gratis con menos funciones.
- Regalar Acetato o códigos promocionales: la tienda no los permite en suscripciones.
- Un aviso emergente el último día de prueba.
- La web, la política de privacidad y los términos de uso.

---

## Modelo de datos y cambios por capa

La idea en una frase: Acetato tiene un **portero** que, antes de dejar pasar, pregunta «¿tiene suscripción?» a quien sepa responder, que hoy es el interruptor y mañana la tienda. El portero anota la respuesta con la fecha en una libreta cerrada con llave. Si un día no puede preguntar, mira la libreta: si la nota tiene menos de 7 días, deja pasar; si no, cierra.

### Domain

```csharp
// SubscriptionState.cs — las tres respuestas posibles.
public enum SubscriptionState { None, Trial, Active }

// SubscriptionStatus.cs — la respuesta completa. TrialEndsOn solo va con Trial.
public sealed record SubscriptionStatus(SubscriptionState State, DateOnly? TrialEndsOn);

// OfflineGrace.cs — regla pura: ¿la nota de la libreta todavía vale?
public static class OfflineGrace
{
    public static readonly TimeSpan Limit = TimeSpan.FromDays(7);
    public static bool IsUsable(DateTimeOffset confirmedAt, DateTimeOffset now);
}
```

- `OfflineGrace.IsUsable` es verdadero solo si la nota tiene 7 días o menos. **Si la fecha de la nota queda en el futuro respecto al reloj actual, la nota no vale.** Así, atrasar el reloj de Windows no estira la prueba.

### Application

```csharp
// Abstractions/ISubscriptionSource.cs — puerto: quien sabe responder.
public interface ISubscriptionSource
{
    Task<SubscriptionStatus?> GetStatusAsync(CancellationToken ct);  // null = no se pudo preguntar
    Task<SubscriptionStatus?> StartTrialAsync(CancellationToken ct); // abre el pago de la prueba
}

// Abstractions/ISubscriptionCache.cs — puerto: la libreta.
public interface ISubscriptionCache
{
    CachedSubscription? Load();          // sin archivo o dañado → null
    void Save(CachedSubscription entry);
}

// Subscription/CachedSubscription.cs
public sealed record CachedSubscription(SubscriptionStatus Status, DateTimeOffset ConfirmedAt);
```

- `Subscription/SubscriptionGate` (nuevo), el portero:
  - tiene `Status`, `IsUnlocked` (prueba o activa) y el evento `Changed`;
  - `RefreshAsync()` pregunta. Si hay respuesta, la guarda en la libreta con la hora actual. Si no la hay, usa la libreta cuando `OfflineGrace` dice que vale y, si no, queda en `None`;
  - `StartTrialAsync()` pide la prueba y guarda el resultado;
  - usa `TimeProvider` para que los tests controlen la hora, como `CaptureService`.

### Infrastructure

- `Subscription/DevSubscriptionSource` (nuevo, **solo en la versión de desarrollo**, dentro de `#if DEBUG`):
  - lee `--suscripcion=prueba|activa|ninguna`; sin el argumento responde `None`;
  - «Empezar prueba» la pasa a `Trial` hasta hoy + 7 días, solo en memoria.
- `Subscription/InterimSubscriptionSource` (nuevo, versión de la tienda): responde siempre `Active` hasta el SPEC 20, que lo reemplaza por el adaptador de la tienda.
- `Subscription/ProtectedSubscriptionCache` (nuevo), la libreta:
  - vive en `%AppData%\Acetato\subscription.dat`, aparte de `settings.json`;
  - el contenido se cifra con la llave del usuario de Windows (`ProtectedData`, alcance `CurrentUser`; paquete `System.Security.Cryptography.ProtectedData`);
  - por dentro es un JSON pequeño: `{ "state": "trial", "trialEndsOn": "2026-12-15", "confirmedAt": "2026-12-08T09:00:00-05:00" }`;
  - si el archivo no se puede leer o descifrar, cuenta como que no hay nota. Nunca lanza.

### Presentation

- `Views/SubscriptionWindow.xaml` + `ViewModels/SubscriptionPromptViewModel` (nuevos): la ventanita con «Empezar prueba» y «Ya tengo suscripción». Si la tienda no responde, muestra «No se pudo comprobar. Revisa tu conexión».
- **`App`:**
  - al arrancar llama a `SubscriptionGate.RefreshAsync()` antes de mostrar la capa;
  - con la cuenta bloqueada no muestra la capa ni la barra, y la ventanita sale salvo si arrancó con `--background`;
  - un temporizador vuelve a preguntar cada 24 horas;
  - si el portero pasa a bloqueado, esconde la capa y la barra.
- **`HotkeyActionRouter`:** con la cuenta bloqueada, cualquier atajo abre la ventanita.
- **`TrayViewModel`:** con la cuenta bloqueada, el menú solo trae «Suscripción de Acetato» y «Salir».
- **Bienvenida:** sale la primera vez que el portero pasa a desbloqueado, si nunca se vio.
- `ViewModels/SubscriptionOptionViewModel` (nuevo): el bloque «Suscripción» de Ajustes, con el estado y el enlace «Administrar suscripción» a `https://account.microsoft.com/services`.
- **Textos:** claves nuevas `Subscription.*` en `Texts.resx` y `Texts.en.resx`.

---

## Plan de implementación

Cada paso deja la app compilando, con `dotnet build -warnaserror` y `dotnet test` en verde, y se puede confirmar por separado.

1. **Design system, en el artefacto «Acetato».** Agregar la ventanita de suscripción (título, texto breve, botón principal «Empezar prueba», botón secundario «Ya tengo suscripción» y el mensaje de error de conexión) y el bloque «Suscripción» del panel de Ajustes.
2. **Design system, en la copia del proyecto.** Pasar lo mismo a `.claude/skills/acetato-design/`: una vista previa nueva de la ventanita, `preview/settings-panel.html` y `README.md`. Las dos copias quedan iguales antes de tocar el código.
3. **Las reglas puras.** En Domain: `SubscriptionState`, `SubscriptionStatus` y `OfflineGrace`. Tests:
   - Una nota de 6 días vale y una de 8 no.
   - Una nota fechada en el futuro (reloj atrasado) no vale.
4. **El portero.** En Application: los puertos `ISubscriptionSource` e `ISubscriptionCache`, `CachedSubscription` y `SubscriptionGate`, todavía sin conectar a nada. Tests con una fuente y una libreta de mentira, y la hora controlada:
   - Con respuesta, la guarda en la libreta con la hora actual.
   - Sin respuesta y con una nota válida, usa la nota.
   - Sin respuesta y con una nota vieja o sin nota, queda bloqueado.
   - `StartTrialAsync` guarda la prueba y avisa el cambio.
5. **La libreta cifrada.** En Infrastructure: `ProtectedSubscriptionCache`. Tests:
   - Lo guardado se lee igual.
   - El archivo no contiene la palabra «trial» a simple vista.
   - Un archivo dañado cuenta como sin nota.
6. **Quien responde.** `InterimSubscriptionSource` (siempre «activa») y `DevSubscriptionSource` (solo en la versión de desarrollo), registrados en el contenedor de servicios. Acetato todavía no los consulta, así que nada cambia para el usuario. Test: el interruptor entiende `prueba`, `activa` y `ninguna`, y sin argumento responde `None`.
7. **La ventanita.** `SubscriptionWindow` y `SubscriptionPromptViewModel`, con sus textos en español e inglés. Se abre desde el menú del ícono junto al reloj, sin bloquear nada todavía. Test: «Empezar prueba» llama al portero y cierra la ventanita si queda desbloqueado.
8. **El bloqueo al arrancar.**
   - `App` pregunta al portero antes de mostrar la capa.
   - Con la cuenta bloqueada no salen la capa ni la barra, y sale la ventanita salvo con `--background`.
   - `HotkeyActionRouter` abre la ventanita con cualquier atajo, y el menú del ícono se reduce a «Suscripción de Acetato» y «Salir».
   - La bienvenida sale la primera vez que se desbloquea.
9. **La pregunta diaria.** Un temporizador de 24 horas llama a `RefreshAsync`. Si el portero pasa a bloqueado, se esconden la capa y la barra.
10. **El bloque «Suscripción» en Ajustes.** `SubscriptionOptionViewModel`, con el estado y el enlace «Administrar suscripción». Test: el texto del estado según prueba (con la fecha), activa o ninguna.
11. **Documentos.**
    - Crear la HU-40 en `BACKLOG.md`.
    - Marcar B2 como hecho en parte en `docs/lanzamiento-y-monetizacion.md` (falta la tienda, SPEC 19 y 20).
12. **Prueba manual, con permiso del usuario.** Abrir la versión de desarrollo con `--suscripcion=ninguna`, `prueba` y `activa`, y con y sin `--background`. Probar «Empezar prueba», los atajos bloqueados, el menú del ícono y el bloque de Ajustes.

---

## Criterios de aceptación

### Sin suscripción

- [x] Con `--suscripcion=ninguna`, al abrir Acetato a mano sale la ventanita centrada y no salen la capa ni la barra.
- [x] Con `--suscripcion=ninguna --background`, no sale nada en pantalla: solo el ícono junto al reloj.
- [x] Con la cuenta bloqueada, pulsar cualquier atajo de Acetato abre la ventanita y no dibuja ni cambia nada.
- [x] Con la cuenta bloqueada, el menú del ícono solo trae «Suscripción de Acetato» y «Salir».
- [x] Cerrar la ventanita no cierra Acetato: sigue el ícono junto al reloj.

### Empezar la prueba

- [x] «Empezar prueba» desbloquea Acetato sin reiniciarlo: aparecen la capa y la barra.
- [x] Si la bienvenida nunca se vio, sale justo después de desbloquear; si ya se vio, no sale.
- [x] «Ya tengo suscripción» vuelve a preguntar y, si la respuesta es activa o prueba, desbloquea igual. *(Que desbloquee: solo con pruebas automáticas.)*
- [x] Si no hay respuesta, la ventanita muestra «No se pudo comprobar. Revisa tu conexión» y sigue abierta. *(Solo con pruebas automáticas.)*

### Con suscripción

- [x] Con `--suscripcion=activa` o `prueba`, Acetato abre como siempre, sin ventanita.
- [x] En Ajustes, el bloque «Suscripción» dice «Prueba: termina el …» con la fecha correcta, o «Activa».
- [x] «Administrar suscripción» abre `https://account.microsoft.com/services` en el navegador.

### Sin internet y trampas

- [x] Sin respuesta y con una nota de 7 días o menos, Acetato funciona con esa nota. *(Solo con pruebas automáticas.)*
- [x] Sin respuesta y con una nota de más de 7 días, Acetato queda bloqueado. *(Solo con pruebas automáticas.)*
- [x] Con el reloj de Windows atrasado a antes de la fecha de la nota, la nota no vale. *(Solo con pruebas automáticas.)*
- [x] `subscription.dat` no se puede leer a simple vista, y si se edita a mano cuenta como sin nota. *(Editarlo a mano: solo con pruebas automáticas.)*
- [x] Si el portero pasa a bloqueado con Acetato abierto, la capa y la barra se esconden en la siguiente pregunta diaria, nunca antes. *(Solo con pruebas automáticas.)*

### General

- [x] La versión compilada para la tienda no contiene el interruptor: con `--suscripcion=ninguna` abre como activa.
- [x] Todos los textos nuevos están en español y en inglés, y pasan los dos tests guardianes del SPEC 17.
- [x] `dotnet build -warnaserror` y `dotnet test` en verde.
- [x] La ventanita y el bloque de Ajustes coinciden con el design system (artefacto y copia del proyecto iguales).

---

## Decisiones tomadas y descartadas

- **Sí:** suscripción en la Microsoft Store con prueba de 7 días. La tienda da una sola prueba por cuenta de Microsoft, así que reinstalar no la reinicia y cortar internet no sirve: el cobro del día 8 lo hace Microsoft.
- **No:** prueba de 14 días como Epic Pen. La tienda solo permite 1 semana o 1 mes para suscripciones, y la duración no se puede cambiar después de publicar.
- **No:** prueba de 1 mes. Daría para usar Acetato gratis en un curso corto y cancelar.
- **Sí:** bloqueo total sin suscripción, también antes de empezar la prueba. Es la decisión del dueño del producto.
- **No:** versión gratis con menos funciones (freemium). Se recomendó por las alternativas gratis (ZoomIt, Epic Pen), pero el dueño prefirió bloqueo total.
- **No:** prueba sin tarjeta llevada por Acetato. Sin un servidor no se puede impedir que alguien la reinicie reinstalando, y la tienda prohíbe esconder rastros que sobrevivan a la desinstalación.
- **No:** servidor propio para la prueba sin tarjeta. El plan gratis de Vercel prohíbe el uso comercial; Cloudflare alcanzaría, pero suma mantenimiento, datos del equipo en la política de privacidad y 2 o 3 días de trabajo.
- **Sí:** nota de la última respuesta válida 7 días sin internet. Quien ya pagó puede viajar sin conexión, y cortar internet da como mucho 7 días extra.
- **Sí:** nota cifrada con la llave del usuario de Windows y en un archivo aparte (`subscription.dat`). Editarla a mano la invalida.
- **Sí:** una nota fechada en el futuro no vale. Atrasar el reloj de Windows no estira la prueba.
- **Sí:** preguntar al abrir y una vez al día, y bloquear solo en esa pregunta, nunca a mitad de un trazo. Cortar en plena presentación va contra el principio de cero distracción.
- **Sí:** al arrancar con Windows y sin suscripción, no se muestra la ventanita, solo el ícono. No es lo primero que debe salir al prender el PC.
- **Sí:** la bienvenida sale después de desbloquear. Antes no hay nada que usar.
- **Sí:** estado de la prueba solo en Ajustes, sin aviso emergente el último día. Cero distracción.
- **Sí:** el nombre «Suscripción de Acetato», sin «Pro». No hay una versión sin Pro.
- **Sí:** interruptor de desarrollo (`--suscripcion=…`) solo dentro de `#if DEBUG`. Permite probar todo sin la tienda, y la versión de la tienda no lo trae.
- **Sí:** hasta el SPEC 20, la versión de la tienda responde siempre «activa». Sin la tienda conectada quedaría bloqueada para todos.
- **Sí:** quien responde es una pieza intercambiable (`ISubscriptionSource`). El SPEC 20 conecta la tienda sin tocar el resto, y si algún día se vende por web propia se agrega otra pieza.
- **Sí:** dividir en tres specs: este, el paquete para la tienda (SPEC 19) y el cobro real (SPEC 20). El cobro de la tienda solo responde con Acetato instalado desde ella.

---

## Riesgos

| Riesgo | Mitigación |
|--------|------------|
| La tienda responde distinto a lo supuesto (por ejemplo, no da la fecha de fin de la prueba o tarda en responder). | Quien responde es una pieza intercambiable: el SPEC 20 ajusta solo esa pieza. Si no hay fecha, Ajustes muestra «Prueba» sin fecha. |
| Un cliente que pagó queda bloqueado por un fallo de la tienda o de la red. | La nota de 7 días lo cubre, «Ya tengo suscripción» vuelve a preguntar y cada fallo queda en el registro de errores del SPEC 13 para soporte. |
| El bloqueo total aleja gente y trae malas reseñas. | Se mide en la tienda (instalaciones contra pruebas empezadas). Si hace falta, se puede agregar una versión gratis después sin tocar la prueba de la tienda, porque el bloqueo lo decide Acetato, no la tienda. |
| Alguien recibe una copia de la versión de desarrollo, que trae el interruptor, y la usa gratis. | Nunca se reparte la versión de desarrollo. El paquete del SPEC 19 se arma solo con la versión de la tienda, y un criterio comprueba que esa versión ignora el interruptor. |
| Windows no deja descifrar la nota (por ejemplo, tras restablecer el perfil del usuario). | Cuenta como sin nota: basta con tener internet al abrir. Nunca lanza un error. |
| El equipo se suspende y el temporizador de 24 horas se atrasa. | Solo retrasa la siguiente pregunta; la nota sigue limitada a 7 días por su fecha, no por el temporizador. |

---

## Lo que **no** está en este spec

- El paquete para la tienda (SPEC 19).
- La conexión al cobro real de la tienda y el precio (SPEC 20).
- La prueba sin tarjeta y el servidor propio.
- Una versión gratis con menos funciones.
- Regalar Acetato o códigos promocionales.
- Un aviso emergente el último día de prueba.
- La web, la política de privacidad y los términos de uso.

Cada uno de esos, si llega, va en su propio spec.
