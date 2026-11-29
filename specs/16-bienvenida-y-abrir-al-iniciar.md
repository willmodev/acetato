# SPEC 16 — Bienvenida y abrir al iniciar Windows (HU-37, HU-38)

> **Estado:** Implementado · **Depende de:** SPEC 05 (HU-21) — atajos configurables, SPEC 08 (HU-24) — modo puntero y arranque en modo dibujo, SPEC 09 (HU-25) — plegar la barra, SPEC 13 (HU-31, HU-33) — una sola copia y «Acerca de» · **Fecha:** 2026-11-13
> **Objetivo:** Que quien abre Acetato por primera vez vea en una tarjeta bajo la barra cómo usarlo, y que quien quiera pueda hacer que abra escondido junto al reloj al iniciar Windows.

---

## Por qué existe este spec

- **Bienvenida:** la primera vez que se abre Acetato, la pantalla queda lista para dibujar y no hay ninguna pista de cómo volver a usarla, cómo esconder Acetato ni dónde quedó. Todo funciona con atajos que el usuario todavía no conoce. Es el punto B8 de `docs/lanzamiento-y-monetizacion.md`: una tarjeta breve reduce las desinstalaciones del primer día.
- **Abrir al iniciar Windows:** quien presenta a diario quiere que `Ctrl+Alt+D` funcione desde que prende el equipo, sin abrir Acetato antes. Es el punto B7 del mismo documento.
- Primero se descartó por molesto y luego se pidió como **opción apagada de entrada**, con una condición: si abre solo, queda **escondido** y no toma la pantalla.

---

## Alcance

### Abrir al iniciar Windows (HU-37)

**Dentro:**

- **Bloque nuevo «Inicio»** en Ajustes, arriba de «Dibujo», con el interruptor **«Abrir al iniciar Windows»** y la nota «Se queda escondido junto al reloj».
- **Viene apagado.** Encenderlo no abre ni cambia nada en ese momento: solo cuenta en el próximo inicio de sesión.
- **Al iniciar sesión** con el interruptor encendido, Acetato abre **escondido**: no se ven ni la barra ni la capa de dibujo, solo el ícono en la bandeja, junto al reloj. Los atajos ya funcionan: `Ctrl+Alt+D` o «Activar dibujo» en la bandeja lo muestran en modo dibujo, como siempre.
- **Abrirlo a mano** (menú Inicio o acceso directo) funciona igual que hoy: arranca visible en modo dibujo. Si ya estaba abierto escondido, se muestra y no queda una segunda copia (HU-31).
- Vale solo para el **usuario actual** y no pide permisos de administrador.
- **El interruptor muestra lo que Windows tiene de verdad.** Si el usuario lo desactiva desde el Administrador de tareas › Aplicaciones de arranque, Ajustes lo muestra apagado, y encenderlo desde Ajustes lo reactiva.
- **Si Acetato cambia de carpeta** (por ejemplo, una versión nueva instalada en otro lugar), cada vez que abre con el interruptor encendido corrige la dirección que Windows usa para abrirlo.
- **Si Windows no deja cambiarlo** (por ejemplo, por una política de la empresa), el interruptor vuelve a su posición, la nota dice «No se pudo cambiar» y queda una advertencia en el registro de errores (HU-32).

### Bienvenida (HU-38)

**Dentro:**

- **Tarjeta de vidrio pegada debajo de la barra**, con el mismo vidrio, borde y sombra que los menús de tinta y grosor. Si la barra está tan abajo que no cabe, la tarjeta sale encima.
- **Contenido**, en este orden:
  1. Título «Te damos la bienvenida a Acetato».
  2. Tres filas con el atajo y lo que hace: `Ctrl+Alt+D` Mostrar u ocultar · `Esc` Volver a usar la pantalla · `Ctrl+Alt+H` Plegar la barra.
  3. «Acetato sigue abierto junto al reloj, aunque no se vea.»
  4. «Puedes cambiar los atajos en Ajustes.»
  5. Botón **«Entendido»**.
- **Los atajos son los vigentes.** Si el usuario cambió uno en Ajustes, la tarjeta muestra el suyo y se actualiza sin cerrarla. Una acción que quedó sin atajo muestra «Sin atajo».
- **Cuándo sale:** la primera vez que la barra se ve. Si Acetato abrió escondido al iniciar Windows, espera a que el usuario lo muestre.
- **Solo «Entendido» la cierra.** Mientras está abierta se puede dibujar, usar la barra, plegarla y arrastrarla; al arrastrar la barra, la tarjeta la sigue. `Esc` solo sale del modo dibujo, y la barra y la tarjeta siguen visibles.
- **Solo «Entendido» la da por vista.** Si se cierra Acetato antes, vuelve a salir la próxima vez.
- **Al esconder Acetato** (`Ctrl+Alt+D`), la tarjeta se esconde con la barra, y vuelve al mostrarlo si todavía no se pulsó «Entendido».
- **Quien ya usaba Acetato también la ve una vez**, aunque ya tenga sus ajustes guardados.
- **Volver a verla:** enlace **«Ver bienvenida»** en Ajustes › «Acerca de», debajo de «Reportar problema». La abre bajo la barra aunque ya se haya visto.
- **Recortar no la captura**, igual que no captura la barra.

### Fuera de alcance (para otros specs)

- Un recorrido paso a paso por cada botón de la barra.
- La casilla «Abrir al iniciar Windows» dentro de la tarjeta: queda solo en Ajustes.
- «Ver bienvenida» en el menú de la bandeja.
- Abrir al iniciar desde la versión de la Store: allá Windows usa otro mecanismo, que se resuelve en la etapa de empaquetado.
- Textos en inglés (B3).

---

## Modelo de datos y cambios por capa

### Domain

Este spec no agrega nada a Domain.

### Application

```csharp
// Abstractions/IStartupRegistration.cs — puerto: Windows guarda si abre al iniciar.
public interface IStartupRegistration
{
    bool IsEnabled { get; }   // lo que Windows tiene de verdad
    bool TryEnable();         // false = Windows no aceptó el cambio
    bool TryDisable();
    void RefreshPath();       // corrige la dirección si Acetato cambió de carpeta
}

// Abstractions/IWelcomeStore.cs — puerto: ¿ya se pulsó «Entendido»?
public interface IWelcomeStore
{
    bool WasSeen();
    void MarkSeen();
}

// Startup/LaunchMode.cs — cómo se abrió Acetato, leído de la línea de comandos.
public enum LaunchMode { Normal, Background }   // "--background" → Background
```

- `Welcome/WelcomeGuide` (nuevo): el estado de la tarjeta. Tiene `IsOpen`, el evento `Changed`, `ShowIfFirstTime()`, `Show()` (para «Ver bienvenida», aunque ya se haya visto) y `Dismiss()` (cierra y llama a `MarkSeen`).

### Infrastructure

- `Startup/RegistryStartupRegistration` (nuevo): la lista de arranque del usuario en el registro de Windows.
  - Valor `Acetato` en `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` = `"<carpeta de Acetato>\Acetato.exe" --background`.
  - Para saber si el usuario lo apagó desde el Administrador de tareas, lee `HKCU\…\Explorer\StartupApproved\Run`. Al encenderlo desde Ajustes, borra esa marca.
  - La clave base se pasa por constructor, así los tests trabajan sobre `HKCU\Software\Acetato.Tests` y nunca sobre la lista real.
- `Settings/JsonWelcomeStore` (nuevo): sección `welcome` de `%AppData%\Acetato\settings.json`, escrita con el `SettingsFile` que ya existe y sin tocar las demás secciones:

```json
{ "version": 1, "hotkeys": { … }, "drawing": { … }, "session": { … }, "welcome": { "seen": true } }
```

  Si la sección no existe, la tarjeta cuenta como no vista. Así la ve una vez quien ya usaba Acetato.

### Presentation

- `App.OnStartup`: lee `LaunchMode` de los argumentos. Con `Background` no muestra la capa ni la barra; la bandeja, los atajos y la regla de una sola copia arrancan igual. Si el interruptor está encendido, llama a `RefreshPath()`.
- `ViewModels/WelcomeCardViewModel` (nuevo): arma las tres filas con `ToolbarShortcuts.Hint`, que ya actualiza el texto cuando cambia un atajo. También tiene `DismissCommand` e `IsOpen`, que es verdadero solo si la guía está abierta y la barra se ve.
- `Views/ToolbarWindow.xaml`: un `Popup` bajo la barra con el estilo `PopoverSurface` de los menús y `StaysOpen="True"`. `ToolbarViewModel` solo suma la propiedad `Welcome`.
- `Behaviors/PopupFollowBehavior` (nuevo): mueve la tarjeta cuando la barra se arrastra o cambia de tamaño.
- `SettingsViewModel` y `Views/SettingsWindow.xaml`: el bloque «Inicio» con el interruptor y su nota, y el enlace «Ver bienvenida» en «Acerca de».

---

## Plan de implementación

Cada paso deja la app compilando, con `dotnet build -warnaserror` y `dotnet test` en verde, y se puede confirmar por separado.

1. **Design system, en el artefacto «Acetato».** Agregar el componente «Tarjeta de bienvenida» (vidrio, título, tres filas de atajo, dos notas y el botón «Entendido») y, en el panel de Ajustes, el bloque «Inicio» con su interruptor y la nota. También el enlace «Ver bienvenida» en «Acerca de».
2. **Design system, en la copia del proyecto.** Pasar lo mismo a `.claude/skills/acetato-design/`: un `preview/welcome-card.html` nuevo, `preview/settings-panel.html` y el `README.md`. Las dos copias quedan iguales antes de tocar el código.
3. **Abrir escondido.** `LaunchMode` en Application y `App.OnStartup` que no muestra la capa ni la barra con `--background`. Tests: lectura de los argumentos. Prueba rápida: `Acetato.exe --background` deja solo el ícono de la bandeja y `Ctrl+Alt+D` lo muestra.
4. **Lista de arranque de Windows.** `IStartupRegistration` y `RegistryStartupRegistration`, registrados en el contenedor de servicios. Tests sobre `HKCU\Software\Acetato.Tests`: encender, apagar, apagado desde el Administrador de tareas, reactivar y dirección corregida.
5. **Interruptor en Ajustes.** El bloque «Inicio» en `SettingsWindow.xaml` y `SettingsViewModel`, y `RefreshPath()` al arrancar con el interruptor encendido. Tests: el interruptor refleja el estado real y vuelve atrás con «No se pudo cambiar» si Windows se niega.
6. **Recordar si la bienvenida se vio.** `IWelcomeStore`, `JsonWelcomeStore` y `WelcomeGuide`. Tests: sin sección cuenta como no vista; `Dismiss` la marca; `Show` la abre aunque ya se haya visto; el archivo conserva las demás secciones.
7. **La tarjeta bajo la barra.** `WelcomeCardViewModel`, el `Popup` en `ToolbarWindow.xaml` y la llamada a `ShowIfFirstTime()` la primera vez que la barra se ve. La tarjeta se esconde y vuelve con la barra. Tests: las tres filas con los atajos vigentes, «Sin atajo» y que se actualizan al cambiar un atajo.
8. **La tarjeta sigue a la barra.** `PopupFollowBehavior` la reubica cuando la barra se arrastra, se pliega o se despliega.
9. **«Ver bienvenida» en Ajustes.** El enlace en «Acerca de», que llama a `WelcomeGuide.Show()`. Test del comando.
10. **Documentos.** Ajustar la HU-37 y la HU-38 en `BACKLOG.md` a este spec, y marcar B7 y B8 en `docs/lanzamiento-y-monetizacion.md`.
11. **Prueba manual, con permiso del usuario:** cerrar sesión en Windows y volver a entrar con el interruptor encendido, y luego con el interruptor apagado.

---

## Criterios de aceptación

### Abrir al iniciar Windows

- [x] Ajustes muestra el bloque «Inicio» arriba de «Dibujo», con «Abrir al iniciar Windows» apagado y la nota «Se queda escondido junto al reloj».
- [x] Con el interruptor encendido, al iniciar sesión en Windows Acetato abre y solo se ve su ícono en la bandeja.
- [x] Abierto escondido, `Ctrl+Alt+D` lo muestra en modo dibujo.
- [x] Abierto escondido, «Activar dibujo» en la bandeja lo muestra en modo dibujo.
- [x] Abierto escondido, abrirlo desde el menú Inicio lo muestra y queda una sola copia en el Administrador de tareas.
- [x] Abierto a mano, arranca visible en modo dibujo, como antes.
- [x] Con el interruptor apagado, al iniciar sesión Acetato no abre.
- [x] Después de desactivarlo en el Administrador de tareas › Aplicaciones de arranque, Ajustes lo muestra apagado.
- [x] Encenderlo otra vez en Ajustes lo deja «Habilitado» en el Administrador de tareas.
- [x] Si Windows no acepta el cambio, el interruptor vuelve a su posición y la nota dice «No se pudo cambiar».
- [x] Si Acetato se abre desde otra carpeta con el interruptor encendido, el siguiente inicio de sesión abre el de la carpeta nueva.

### Bienvenida

- [x] La primera vez que se ve la barra aparece la tarjeta debajo, con el título, las tres filas, las dos notas y «Entendido».
- [x] Si se cambia en Ajustes el atajo de «Plegar barra», la tarjeta abierta muestra el nuevo sin cerrarla.
- [x] Una acción sin atajo aparece como «Sin atajo».
- [x] Con la barra pegada abajo de la pantalla, la tarjeta sale encima de la barra.
- [x] Con la tarjeta abierta se puede dibujar y usar los botones de la barra.
- [x] Al arrastrar la barra, la tarjeta la sigue; al plegarla o desplegarla, la tarjeta queda pegada debajo.
- [x] `Esc` sale del modo dibujo y la tarjeta sigue visible.
- [x] `Ctrl+Alt+D` esconde la tarjeta con la barra, y al pulsarlo otra vez vuelven las dos.
- [x] Después de «Entendido», al reiniciar Acetato la tarjeta no sale.
- [x] Si se cierra Acetato sin pulsar «Entendido», al reabrirlo la tarjeta sale.
- [x] Con un `settings.json` anterior a esta versión, la tarjeta sale una vez.
- [x] «Ver bienvenida» en Ajustes › «Acerca de» abre la tarjeta aunque ya se haya visto.
- [x] Recortar no captura la tarjeta.

### General

- [x] `dotnet build -warnaserror` y `dotnet test` en verde.
- [x] Ningún test toca la lista de arranque real del equipo.
- [x] El artefacto «Acetato» y la copia del proyecto describen la tarjeta, el bloque «Inicio» y «Ver bienvenida», y se actualizaron antes del código.

---

## Decisiones tomadas y descartadas

1. **Sí: la bienvenida es una tarjeta bajo la barra** (decisión del usuario). Muestra dónde está todo sin tapar el centro de la pantalla. **No:** una ventana al centro, porque es más grande y rompe el principio de cero distracción.
2. **Sí: trae los atajos clave, dónde está el ícono y que los atajos se cambian en Ajustes** (decisión del usuario). Sin esas tres cosas, el usuario se queda atrapado en el modo dibujo o pierde la app de vista.
3. **Sí: se puede volver a ver desde Ajustes › «Acerca de»** (decisión del usuario), para quien la cerró sin leer. **No:** el enlace en el menú de la bandeja, que tiene solo dos opciones y así se queda.
4. **Sí: solo «Entendido» cierra la tarjeta** (decisión del usuario). Nadie la pierde por un clic sin querer al empezar a dibujar. **No:** cerrarla con el primer clic para dibujar.
5. **Sí: solo «Entendido» la da por vista** (decisión del usuario). Si se cierra Acetato sin pulsarlo, vuelve a salir. **No:** darla por vista apenas aparece, porque un cierre por error la perdería para siempre.
6. **Sí: quien ya usaba Acetato la ve una vez** (decisión del usuario). Sirve para probarla sin borrar los ajustes y se cierra con un clic. **No:** mostrarla solo en instalaciones desde cero.
7. **Sí: el título es «Te damos la bienvenida a Acetato»** (decisión del usuario), porque no supone el género de quien lee. **No:** «Bienvenido a Acetato» (en masculino) ni «Así funciona Acetato» (sin saludo).
8. **Sí: abrir al iniciar Windows es una opción apagada de entrada** (decisión del usuario, que primero lo descartó por molesto). Nadie la encuentra activada sin haberla pedido, y cumple lo que exige la Store. **No:** abrir siempre al iniciar, ni quitar la función.
9. **Sí: al abrir solo, queda escondido junto al reloj** (decisión del usuario). Abrir en modo dibujo al entrar a Windows tomaría la pantalla antes de que el usuario haga nada.
10. **Sí: el interruptor va en un bloque nuevo «Inicio», arriba de «Dibujo»** (decisión del usuario). Es lo primero que se ve al abrir Ajustes. **No:** ponerlo dentro de «Acerca de», donde queda debajo de todos los atajos. **No:** una casilla en la tarjeta de bienvenida, porque se activaría sin querer en el primer minuto.
11. **Sí: si abre al iniciar lo guarda Windows, no `settings.json`.** Una sola fuente impide que Ajustes diga «encendido» después de que el usuario lo apagó en el Administrador de tareas.
12. **Sí: se usa la lista de arranque del usuario en el registro** (`HKCU\…\Run`). No pide permisos de administrador y es lo que usan las apps de bandeja que no vienen de la Store. **No:** un acceso directo en la carpeta de Inicio, que se rompe si alguien mueve archivos. **No por ahora:** el mecanismo de la Store, que se cambiará en la etapa de empaquetado tocando solo Infrastructure.
13. **Sí: la dirección del programa sale de su carpeta + `Acetato.exe`.** Al probarlo desde VS Code el proceso es `dotnet.exe`, y Windows abriría ese programa al iniciar sesión.
14. **Sí: la tarjeta se esconde y vuelve con la barra.** Si se quedara sola, flotaría sobre otras apps sin la barra.
15. **Sí: Recortar no captura la tarjeta**, igual que no captura la barra, para no ensuciar la imagen que se comparte.
16. **Sí: la tarjeta tiene su propio ViewModel.** `ToolbarViewModel` va en 382 líneas, cerca del límite de 400, y solo suma la propiedad que la conecta.
17. **Sí: abrir escondido se programa antes que la lista de arranque.** Se prueba a mano con `--background` sin tocar el arranque real del equipo.
18. **Sí: el design system se ajusta antes del código** (decisión del usuario). Primero el artefacto «Acetato», luego la copia del proyecto.
19. **Sí: spec y rama propios** (`spec-16-bienvenida-e-inicio`), partiendo de `main` con el SPEC 15 ya unido.

---

## Riesgos

| Riesgo | Mitigación |
|--------|------------|
| Cuando se arrastra la barra, la tarjeta no la sigue sola: es una ventanita aparte (`Popup`) y quedaría flotando donde estaba. | `PopupFollowBehavior` la reubica cada vez que la barra se mueve, se pliega o se despliega (paso 8). |
| Una tarjeta configurada para no cerrarse con clics de afuera (`StaysOpen="True"`) sigue visible aunque se esconda la barra. | La tarjeta está abierta solo si la barra se ve. Al esconder la barra se cierra, y vuelve al mostrarla. |
| Los tests podrían tocar la lista de arranque real del equipo. | El adaptador recibe la clave del registro por constructor. Los tests usan `HKCU\Software\Acetato.Tests` y la borran al terminar. |
| Al iniciar sesión, la bandeja de Windows a veces no está lista y el ícono podría no aparecer. | `H.NotifyIcon` vuelve a crear el ícono cuando el escritorio termina de arrancar. Se revisa en la prueba manual del paso 11. |
| Un antivirus o una política de la empresa puede bloquear la escritura en la lista de arranque. | El interruptor vuelve atrás, la nota dice «No se pudo cambiar» y queda una advertencia en el registro de errores. |
| La tarjeta puede quedar en otro monitor o desfasada si la barra está en un monitor con distinto escalado. | La tarjeta se ubica respecto de la barra misma y no de la pantalla. Se revisa en la prueba manual con dos monitores. |
| La versión de la Store no podrá usar la lista de arranque del registro. | El resto del código solo conoce `IStartupRegistration`. En la etapa de empaquetado se reemplaza el adaptador de Infrastructure y nada más. |

---

## Lo que **no** está en este spec

- Un recorrido paso a paso por cada botón de la barra.
- La casilla «Abrir al iniciar Windows» dentro de la tarjeta.
- «Ver bienvenida» en el menú de la bandeja.
- Abrir al iniciar desde la versión de la Store.
- Textos en inglés.

Cada uno, si llega, va en su propio spec.
