# Backlog — Overlay de Anotación en Pantalla (Windows)

> Aplicación de escritorio para Windows que muestra una capa transparente sobre toda la pantalla
> para dibujar y anotar encima de cualquier aplicación. Stack objetivo: **C# / .NET 9**.
>
> _Renombra el proyecto a tu gusto en este encabezado._

---

## Convenciones

### Formato de la historia (narrativa)
```
Como <rol>, quiero <acción>, para <beneficio>.
```
Toda historia debe responder a los tres elementos: **quién** (rol), **qué** (acción) y **para qué** (valor).

### Criterios de aceptación (Gherkin / BDD)
```
Escenario: <nombre del escenario>
  Dado <contexto inicial>
  Cuando <acción que ocurre>
  Entonces <resultado verificable>
  [Y <condición adicional>]
```
Los criterios deben ser **observables y medibles** (verdadero/falso), no descripciones vagas.

### Criterios INVEST
Cada historia busca ser: **I**ndependiente · **N**egociable · **V**aliosa · **E**stimable · **P**equeña (Small) · **C**omprobable (Testable).

### Prioridad (MoSCoW)
- **Must** — imprescindible para el MVP.
- **Should** — importante, pero el MVP funciona sin ello.
- **Could** — deseable; va después.
- **Won't (por ahora)** — fuera de alcance de esta versión.

### Estimación (story points, escala Fibonacci)
`1` · `2` · `3` · `5` · `8` · `13` — esfuerzo relativo, no horas.

---

## Épicas

| ID | Épica | Descripción |
|----|-------|-------------|
| EP-01 | Núcleo del overlay | Capa transparente, click-through y ciclo de dibujo básico. |
| EP-02 | Herramientas de dibujo | Colores, grosor, deshacer, formas. |
| EP-03 | Integración con el sistema | Bandeja, atajos globales, multi-monitor. |
| EP-04 | Salida y captura | Guardar la pantalla anotada. |

---

## Historias de usuario

### MVP esencial (Must) — el "caminar mínimo"

---

#### HU-01 — Activar/desactivar el overlay con atajo global
- **Épica:** EP-01 · **Prioridad:** Must · **Estimación:** 5
- **Narrativa:**
  Como usuario, quiero activar y desactivar una capa de dibujo a pantalla completa con un atajo global, para poder anotar sobre cualquier aplicación sin cambiar de ventana ni perder el foco.

**Criterios de aceptación**
```
Escenario: Activar la capa
  Dado que la aplicación está corriendo en segundo plano
  Cuando presiono el atajo global de activación (ej. Ctrl+Alt+D)
  Entonces aparece una capa transparente que cubre toda la pantalla
  Y la capa queda siempre por encima de las demás ventanas.

Escenario: Desactivar la capa
  Dado que la capa de dibujo está activa
  Cuando presiono nuevamente el atajo global
  Entonces la capa desaparece
  Y vuelvo a la aplicación que estaba usando.

Escenario: El atajo funciona sin importar la app en foco
  Dado que tengo cualquier aplicación en primer plano
  Cuando presiono el atajo global
  Entonces la capa se activa sin necesidad de hacer foco previo en la app.
```
**Notas técnicas:** ventana sin bordes `TopMost`, estilos extendidos `WS_EX_LAYERED` + `WS_EX_TOOLWINDOW` (fuera del Alt-Tab). Atajo global con `RegisterHotKey`.

---

#### HU-02 — Click-through cuando no se está dibujando
- **Épica:** EP-01 · **Prioridad:** Must · **Estimación:** 3
- **Narrativa:**
  Como usuario, quiero que cuando no estoy dibujando los clics atraviesen la capa hacia la aplicación de abajo, para seguir trabajando con normalidad sin cerrar la herramienta.

**Criterios de aceptación**
```
Escenario: El modo normal deja pasar los clics
  Dado que la capa está visible pero en modo "normal" (sin dibujar)
  Cuando hago clic en un elemento de la app que está debajo
  Entonces el clic llega a esa app
  Y la capa no lo intercepta.

Escenario: El modo dibujo captura los clics
  Dado que activé el modo dibujo
  Cuando hago clic y arrastro sobre la capa
  Entonces el clic es capturado por la capa para dibujar
  Y no pasa a la app de abajo.
```
**Notas técnicas:** alternar el flag `WS_EX_TRANSPARENT` según el modo (normal = activo, dibujo = inactivo).

---

#### HU-03 — Dibujar trazos a mano alzada
- **Épica:** EP-01 · **Prioridad:** Must · **Estimación:** 5
- **Narrativa:**
  Como usuario, quiero trazar líneas a mano alzada manteniendo presionado el botón del mouse, para resaltar o señalar elementos en pantalla.

**Criterios de aceptación**
```
Escenario: Dibujar un trazo
  Dado que el modo dibujo está activo
  Cuando mantengo presionado el botón izquierdo y muevo el mouse
  Entonces se renderiza una línea continua que sigue el recorrido del cursor.

Escenario: Finalizar el trazo
  Dado que estoy dibujando una línea
  Cuando suelto el botón del mouse
  Entonces el trazo queda fijo en pantalla.

Escenario: Fluidez del trazo
  Dado que dibujo moviendo el mouse rápidamente
  Cuando se renderiza la línea
  Entonces no se perciben saltos ni retardo notorio (latencia objetivo < 50 ms).
```
**Notas técnicas:** prototipar con GDI+; si la fluidez no alcanza, migrar el render a Direct2D (Vortice.Windows / Silk.NET).

---

#### HU-04 — Limpiar toda la pantalla
- **Épica:** EP-01 · **Prioridad:** Must · **Estimación:** 2
- **Narrativa:**
  Como usuario, quiero borrar todos los trazos con una sola tecla, para limpiar la pantalla rápidamente.

**Criterios de aceptación**
```
Escenario: Borrar trazos existentes
  Dado que hay uno o más trazos en pantalla
  Cuando presiono la tecla de limpiar (ej. Esc)
  Entonces se eliminan todos los trazos
  Y la capa queda vacía.

Escenario: Limpiar una capa ya vacía
  Dado que la capa no tiene trazos
  Cuando presiono la tecla de limpiar
  Entonces no ocurre ningún error
  Y la capa permanece vacía.
```

---

### MVP+ (Should) — lo que la vuelve útil de verdad

---

#### HU-05 — Cambiar el color del trazo con atajos
- **Épica:** EP-02 · **Prioridad:** Should · **Estimación:** 3
- **Narrativa:**
  Como usuario, quiero cambiar el color del trazo con atajos de teclado, para diferenciar mis anotaciones.

**Criterios de aceptación**
```
Escenario: Seleccionar un color
  Dado que el modo dibujo está activo
  Cuando presiono el atajo de un color (ej. Ctrl+1 … Ctrl+4)
  Entonces el siguiente trazo que dibuje usará ese color.

Escenario: Los trazos previos conservan su color
  Dado que cambié de color
  Cuando dibujo un nuevo trazo
  Entonces los trazos anteriores mantienen su color original.
```

---

#### HU-06 — Ajustar el grosor del trazo
- **Épica:** EP-02 · **Prioridad:** Should · **Estimación:** 2
- **Narrativa:**
  Como usuario, quiero ajustar el grosor del trazo, para dar más o menos énfasis a lo que resalto.

**Criterios de aceptación**
```
Escenario: Cambiar el grosor
  Dado que el modo dibujo está activo
  Cuando aumento o disminuyo el grosor (atajo o rueda del mouse)
  Entonces el siguiente trazo refleja el nuevo grosor.

Escenario: Límites de grosor
  Dado que el grosor está en su valor mínimo o máximo
  Cuando intento sobrepasarlo
  Entonces el valor se mantiene dentro del rango definido.
```

---

#### HU-07 — Deshacer el último trazo
- **Épica:** EP-02 · **Prioridad:** Should · **Estimación:** 3
- **Narrativa:**
  Como usuario, quiero deshacer el último trazo, para corregir un error sin borrar todo.

**Criterios de aceptación**
```
Escenario: Deshacer con trazos presentes
  Dado que hay varios trazos en pantalla
  Cuando presiono Ctrl+Z
  Entonces se elimina únicamente el último trazo dibujado
  Y los demás permanecen intactos.

Escenario: Deshacer sin trazos
  Dado que no hay trazos en pantalla
  Cuando presiono Ctrl+Z
  Entonces no ocurre ningún error.
```

---

#### HU-08 — Vivir en la bandeja del sistema
- **Épica:** EP-03 · **Prioridad:** Should · **Estimación:** 3
- **Narrativa:**
  Como usuario, quiero que la app viva en la bandeja del sistema, para tenerla disponible sin ocupar espacio en la barra de tareas.

**Criterios de aceptación**
```
Escenario: Inicio en segundo plano
  Dado que inicio la aplicación
  Cuando termina de cargar
  Entonces aparece un ícono en la bandeja del sistema
  Y no se muestra ninguna ventana en la barra de tareas.

Escenario: Menú contextual
  Dado que la app está en la bandeja
  Cuando hago clic derecho en el ícono
  Entonces se muestra un menú con opciones (activar/desactivar dibujo, salir).

Escenario: Salir de la aplicación
  Dado que el menú de la bandeja está abierto
  Cuando elijo "Salir"
  Entonces la app se cierra
  Y libera los atajos globales registrados.
```
> **Cambio por HU-24.** Al iniciar ya no queda solo en segundo plano: se muestran la capa y la barra en modo dibujo. El icono de la bandeja y su menú se mantienen (ver [`specs/08-modo-puntero.md`](./specs/08-modo-puntero.md)).

---

### Después (Could) — no bloquea el MVP

---

#### HU-09 — Soporte multi-monitor
- **Épica:** EP-03 · **Prioridad:** Could · **Estimación:** 8
- **Narrativa:**
  Como usuario con varios monitores, quiero dibujar en cualquiera de mis pantallas, para anotar donde esté trabajando.

**Criterios de aceptación**
```
Escenario: Cobertura de todas las pantallas
  Dado un setup con varios monitores
  Cuando activo la capa
  Entonces la capa cubre todas las pantallas conectadas.

Escenario: DPI mixto sin desfase
  Dado monitores con distinto escalado DPI
  Cuando dibujo sobre cualquiera de ellos
  Entonces el trazo aparece exactamente bajo el cursor, sin desfase de posición.
```
**Notas técnicas:** declarar la app como Per-Monitor V2 DPI-aware. Es el punto históricamente más problemático en herramientas similares (ej. gInk).

---

#### HU-10 — Barra de herramientas flotante
- **Épica:** EP-02 · **Prioridad:** Could · **Estimación:** 5
- **Narrativa:**
  Como usuario, quiero una barra flotante para elegir herramienta y color con el mouse, para no depender solo de los atajos.

**Criterios de aceptación**
```
Escenario: Mostrar la barra
  Dado que el modo dibujo está activo
  Cuando aparece la capa
  Entonces se muestra una barra con herramientas (color, grosor, borrar, deshacer).

Escenario: Seleccionar una herramienta
  Dado que la barra está visible
  Cuando selecciono una herramienta
  Entonces se aplica al siguiente trazo.

Escenario: Mover la barra
  Dado que la barra estorba el área de dibujo
  Cuando la arrastro a otra posición
  Entonces la barra se reubica y no interfiere con el dibujo.
```

---

#### HU-11 — Dibujar formas (línea, flecha, rectángulo)
- **Épica:** EP-02 · **Prioridad:** Could · **Estimación:** 8
- **Narrativa:**
  Como usuario, quiero dibujar líneas rectas, flechas y rectángulos, para hacer anotaciones más limpias que las de mano alzada.

**Criterios de aceptación**
```
Escenario: Dibujar una flecha
  Dado que seleccioné la herramienta "flecha"
  Cuando hago clic en un punto inicial y arrastro hasta un punto final
  Entonces se dibuja una flecha del punto inicial al final.

Escenario: Dibujar un rectángulo
  Dado que seleccioné la herramienta "rectángulo"
  Cuando hago clic y arrastro
  Entonces se dibuja un rectángulo definido por el área arrastrada.
```

---

#### HU-12 — Guardar la pantalla anotada como imagen
- **Épica:** EP-04 · **Prioridad:** Could · **Estimación:** 5
- **Narrativa:**
  Como usuario, quiero guardar la pantalla con mis anotaciones como imagen, para compartirla después.

**Criterios de aceptación**
```
Escenario: Capturar pantalla anotada
  Dado que tengo trazos sobre la pantalla
  Cuando presiono el atajo de captura
  Entonces se guarda un archivo PNG que contiene el contenido de la pantalla más los trazos.
```
> **Reemplazada por HU-23.** El atajo ya no guarda el escritorio completo: abre el recorte de Windows para elegir el área (ver [`specs/07-recorte-de-pantalla.md`](./specs/07-recorte-de-pantalla.md)).

---

#### HU-13 — Anotar con texto
- **Épica:** EP-02 · **Prioridad:** Could · **Estimación:** 8
- **Narrativa:**
  Como usuario, quiero escribir texto sobre la pantalla, para etiquetar o explicar con palabras además de dibujar.

**Criterios de aceptación**
```
Escenario: Colocar un cuadro de texto
  Dado que seleccioné la herramienta "texto"
  Cuando hago clic en un punto de la pantalla
  Entonces aparece un cursor de edición en ese punto listo para escribir.

Escenario: Confirmar el texto
  Dado que estoy escribiendo en un cuadro de texto
  Cuando hago clic fuera del cuadro o presiono Esc
  Entonces el texto queda fijo en pantalla en esa posición.

Escenario: El texto usa el estilo activo
  Dado que tengo un color seleccionado
  Cuando escribo un texto nuevo
  Entonces el texto se renderiza con ese color
  Y los textos anteriores conservan su color original.

Escenario: Deshacer y limpiar afectan al texto
  Dado que hay uno o más textos en pantalla
  Cuando deshago o limpio
  Entonces el texto se quita igual que un trazo.
```
**Notas técnicas:** `ToolKind.Text` e `Icon.Text` ya existen (placeholder `IsEnabled=false` en `ToolbarViewModel.BuildTools`). Reto arquitectónico: la `StrokeCollection` del `InkCanvas` solo almacena `Stroke` y `UndoStack` opera sobre ella; el texto necesita un modelo paralelo o un behavior dedicado (`EditingMode` no cubre la entrada de texto nativamente). El overlay **sí puede recibir foco de teclado** (no tiene `WS_EX_NOACTIVATE`, a diferencia de la barra). Integrar con `OverlayBroadcaster` (limpiar = todas las panes, deshacer = pane del cursor). El tamaño de fuente puede derivarse del grosor activo.

---

#### HU-14 — Mover anotaciones
- **Épica:** EP-02 · **Prioridad:** Could · **Estimación:** 8
- **Narrativa:**
  Como usuario, quiero agarrar un trazo, forma o texto ya dibujado para moverlo o borrarlo, para corregir sin deshacer todo lo posterior.

**Criterios de aceptación**
```
Escenario: Agarrar y mover con la mano
  Dado que seleccioné la herramienta "mover"
  Cuando aprieto sobre un trazo, forma o texto y arrastro
  Entonces se reubica en el mismo gesto
  Y el resto permanece intacto.

Escenario: Mover varios con el lazo
  Dado que seleccioné la herramienta "mover"
  Cuando arrastro desde un sitio vacío rodeando varias anotaciones
  Entonces quedan seleccionadas
  Y al arrastrarlas se mueven juntas.

Escenario: Mover con Ctrl desde cualquier herramienta
  Dado que tengo activa una herramienta de dibujo
  Cuando mantengo Ctrl y arrastro una anotación
  Entonces se reubica sin dibujar nada
  Y al soltar sigo con la misma herramienta.

Escenario: Borrar la selección
  Dado que tengo anotaciones seleccionadas con la herramienta "mover"
  Cuando presiono Supr
  Entonces solo se elimina lo seleccionado
  Y el resto permanece.

Escenario: Deshacer un movimiento o un borrado
  Dado que moví o borré anotaciones
  Cuando deshago
  Entonces vuelven a donde estaban.
```
> **Cambio por HU-24.** El botón con el icono `mouse-pointer-2` pasó a ser **Puntero** (salir del modo dibujo).
>
> **Cambio por SPEC 11 (2026-11-01).** «Seleccionar» pasó a ser **«Mover»**, con icono de mano y Ctrl mantenido, como ScreenBrush. Se eligió tras comparar siete apps de dibujar en pantalla (Zoom, Teams, Epic Pen, ppInk, ScreenBrush, Presentify, ZoomIt); la comparación está en el spec.

**Notas técnicas:** Spec en [`specs/11-elipse-mover-y-vidrio.md`](./specs/11-elipse-mover-y-vidrio.md). Botón «Mover» (`ToolKind.Move`, `Icon.Move` = Lucide *hand*), primero de las herramientas, atajo `Ctrl+M`, fuera del ciclo. El asa de la barra pasa a «Mover barra». `Supr` es un atajo fijo que solo se registra en modo dibujo con Mover activa. Sin tiradores de tamaño. Mover y borrar se integran con **Deshacer**, que pasa a revertir cualquier acción (también el Borrador). Fuera de alcance: cambiar tamaño, girar, copiar/pegar, mover entre monitores y lazo con Ctrl.

---

#### HU-15 — Puntero láser
- **Épica:** EP-02 · **Prioridad:** Could · **Estimación:** 2
- **Narrativa:**
  Como usuario, quiero un puntero láser, para señalar regiones en vivo sin dejar marcas permanentes.

**Criterios de aceptación**
```
Escenario: Señalar con el láser
  Dado que seleccioné la herramienta "láser"
  Cuando muevo el puntero sobre la pantalla
  Entonces aparece un punto luminoso que sigue al cursor
  Y deja una estela breve que se desvanece sola.

Escenario: No deja trazo permanente
  Dado que estuve señalando con el láser
  Cuando dejo de moverme o cambio de herramienta
  Entonces el punto y la estela desaparecen por completo
  Y no queda nada que deshacer en el historial.

Escenario: Respeta el color de tinta activo
  Dado que cambié el color
  Cuando uso el láser
  Entonces el punto y la estela reflejan ese color (con brillo/halo).
```
**Notas técnicas:** Reemplaza al antiguo "resaltador". El láser es **efímero**: no genera `Stroke` persistente ni entra al `UndoStack` (a diferencia del resto de herramientas). Requiere: `ToolKind.Laser` en el enum (renombrar `Marker`), entrada en la barra, `Icon.Laser` (Lucide *pointer* / *target*) portado a `Resources/Icons.xaml`. Implementación sugerida: capa de overlay propia que renderice un punto con halo (radial gradient) siguiendo el cursor + estela con puntos que decaen por tiempo (timer/animación), separada del `InkCanvas`. El `EditingMode` debe inhibir el dibujo de tinta mientras el láser está activo. Decidir si entra al `ToolRing` (ciclo `Ctrl+Alt+Espacio`).

---

#### HU-16 — Dibujar elipses / círculos
- **Épica:** EP-02 · **Prioridad:** Could · **Estimación:** 3
- **Narrativa:**
  Como usuario, quiero dibujar elipses y círculos, para encerrar y resaltar regiones.

**Criterios de aceptación**
```
Escenario: Dibujar una elipse
  Dado que seleccioné la herramienta "elipse"
  Cuando hago clic y arrastro
  Entonces se dibuja una elipse inscrita en el rectángulo definido por el arrastre.

Escenario: La elipse es un único trazo
  Dado que dibujé una elipse
  Cuando deshago una vez
  Entonces la elipse se quita entera
  Y respeta el color y grosor activos.
```
**Notas técnicas:** Spec en [`specs/11-elipse-mover-y-vidrio.md`](./specs/11-elipse-mover-y-vidrio.md). Caso `Ellipse` en `ShapeBuilder.Build` (polilínea cerrada, un punto cada ~4 DIP de perímetro, entre 24 y 180), `Ellipse` en `ShapeDrawingBehavior.IsShapeTool`, botón después de Rectángulo con `Icon.Ellipse` (Lucide *circle*), atajo `Ctrl+O` y en el `ToolRing` después de Rectángulo. Con **Mayús**, círculo (`ShapeConstraint.Square`). Bajo riesgo: reutiliza el pipeline de formas existente.

---

#### HU-17 — Rehacer el último trazo deshecho
> **Descartada (2026-11-01).** El usuario no quiere Rehacer. No se implementa (ver [`specs/11-elipse-mover-y-vidrio.md`](./specs/11-elipse-mover-y-vidrio.md)).

- **Épica:** EP-02 · **Prioridad:** Could · **Estimación:** 3
- **Narrativa:**
  Como usuario, quiero rehacer un trazo que deshice, para recuperarlo si me arrepentí.

**Criterios de aceptación**
```
Escenario: Rehacer tras deshacer
  Dado que deshice un trazo
  Cuando presiono el atajo de rehacer
  Entonces el último trazo eliminado vuelve a aparecer.

Escenario: Un trazo nuevo invalida el rehacer
  Dado que deshice un trazo
  Cuando dibujo un trazo nuevo
  Entonces ya no es posible rehacer el trazo anterior.

Escenario: Rehacer sin nada que rehacer
  Dado que no hay trazos deshechos pendientes
  Cuando presiono el atajo de rehacer
  Entonces no ocurre ningún error.
```
**Notas técnicas:** HU-07 dejó rehacer **fuera de alcance** explícitamente. `UndoStack` (Presentation) hoy solo quita el último; ampliarlo con pila de rehacer (o sustituirlo). Nuevo `HotkeyAction.Redo` + fila en `HotkeyBindingTable` (p. ej. `Ctrl+Alt+Y`), enrutado por `OverlayBroadcaster` a la pane del cursor; conectar el botón "rehacer" de la barra si está como placeholder. "Limpiar todo" debe vaciar también la pila de rehacer.

---

#### HU-18 — Blur acrílico/Mica real en la barra
> **Descartada (2026-11-02).** La prueba de SPEC 11 falló el primer criterio: con la barra inactiva (nunca se activa, para no robar el foco) Windows 11 no pinta el acrílico, sino un fondo gris oscuro opaco. El usuario prefiere el vidrio translúcido actual (`Chrome.Glass`). La rama `spike-18-vidrio-real` no se integra; la barra queda como estaba.

- **Épica:** EP-03 · **Prioridad:** Could · **Estimación:** 5
- **Narrativa:**
  Como usuario, quiero que la barra tenga un fondo con desenfoque real (acrílico), para que se sienta nativa de Windows 11 y discreta sobre cualquier fondo.

**Criterios de aceptación**
```
Escenario: Acrílico real en Windows compatible
  Dado un Windows 11 con soporte de backdrop del sistema
  Cuando se muestra la barra
  Entonces su fondo presenta acrílico/Mica real (no solo un brush translúcido).

Escenario: Degradación elegante
  Dado un Windows sin soporte de backdrop
  Cuando se muestra la barra
  Entonces cae al glass opaco de respaldo sin romperse
  Y los popovers y las esquinas redondeadas siguen funcionando.
```
**Notas técnicas:** hoy el `DwmSetWindowAttribute(DWMWA_SYSTEMBACKDROP_TYPE)` es best-effort y **no compone** con `AllowsTransparency=True` (esquinas redondeadas). Trade-off a evaluar: el acrílico real exige quitar `AllowsTransparency`, lo que afecta esquinas redondeadas y los `Popup` de color/grosor → riesgo. Consultar el design system (`/acetato-design`) para el look glass de marca.

> **SPEC 11 (2026-11-01).** Se resuelve con una **prueba de 1 día** en rama aparte y seis condiciones de adopción (acrílico con la barra inactiva, sin robar el foco, popovers/plegado/arrastre intactos, fuera de los recortes, encima del dibujo y radio de Windows aceptado). Resultado (2026-11-02): **descartada**, ver la nota al inicio de esta historia. Ver [`specs/11-elipse-mover-y-vidrio.md`](./specs/11-elipse-mover-y-vidrio.md).

---

#### HU-19 — Trazo estilo ScreenBrush
- **Épica:** EP-02 · **Prioridad:** Could · **Estimación:** 8
- **Narrativa:**
  Como usuario, quiero flechas a mano alzada con punta, rectángulos de esquinas redondeadas y un modo de degradado neón, para que mis anotaciones se vean vivas y se distingan unas de otras sin esfuerzo.

**Criterios de aceptación**
```
Escenario: Flecha a mano alzada
  Dado que seleccioné la herramienta "flecha"
  Cuando trazo una curva y suelto
  Entonces queda una flecha suavizada con punta abierta de dos alas
  Y la punta apunta según el tramo final del recorrido
  Y crece con el grosor activo.

Escenario: Flecha demasiado corta
  Dado que seleccioné la herramienta "flecha"
  Cuando hago un clic suelto o un trazo más corto que la punta
  Entonces no queda nada en pantalla
  Y no se añade ninguna entrada al historial.

Escenario: La flecha es un único trazo
  Dado que dibujé una flecha
  Cuando deshago una vez o paso el borrador por el cuerpo
  Entonces se quita la flecha entera (cuerpo y punta).

Escenario: Rectángulo con esquinas redondeadas
  Dado que seleccioné la herramienta "rectángulo"
  Cuando arrastro en cualquier dirección
  Entonces las esquinas salen redondeadas
  Y el radio crece con el grosor sin pasar de la mitad del lado menor.

Escenario: Activar el modo Degradado
  Dado que abrí el popover de color
  Cuando elijo la muestra de degradado o presiono Ctrl+Alt+7
  Entonces el modo Degradado queda activo
  Y el botón Color de la barra muestra el degradado.

Escenario: Cada trazo con un par distinto
  Dado que el modo Degradado está activo
  Cuando dibujo con lápiz, línea, flecha o rectángulo
  Entonces el trazo sale con un par neón al azar
  Y nunca repite el par del trazo anterior
  Y conserva su par aunque cambie de modo después.

Escenario: Dirección del degradado
  Dado que el modo Degradado está activo
  Cuando dibujo una línea o flecha
  Entonces el degradado va del color inicial al final del trazo
  Y en un rectángulo corre en diagonal.

Escenario: Vista en vivo
  Dado que el modo Degradado está activo
  Cuando arrastro una línea o un rectángulo
  Entonces veo el degradado mientras arrastro
  Y con lápiz y flecha libre veo el primer color del par hasta soltar.

Escenario: Salir del modo
  Dado que el modo Degradado está activo
  Cuando elijo una tinta sólida (popover o Ctrl+Alt+1…6)
  Entonces el modo se apaga y los trazos siguientes salen sólidos
  Y los trazos en degradado ya hechos no cambian.

Escenario: Texto y láser no usan el degradado
  Dado que el modo Degradado está activo
  Cuando escribo texto o uso el láser
  Entonces usan la última tinta sólida elegida.

Escenario: Integración con captura y multi-monitor
  Dado que dibujé trazos nuevos en uno o varios monitores
  Cuando capturo con Ctrl+Alt+S
  Entonces el PNG incluye flechas, esquinas redondeadas y degradados tal como se ven
  Y el par no se repite al alternar de monitor.
```
**Notas técnicas:** Spec en [`specs/03-trazo-estilo-screenbrush.md`](./specs/03-trazo-estilo-screenbrush.md). La flecha libre **reemplaza** a la flecha recta por arrastre. Requiere un trazo propio (`StyledStroke`) que guarde el par de degradado y la punta, `GradientPicker` y `ArrowHeadBuilder` en Domain, pares neón como tokens `Ink.*` en `Tokens.xaml` y `HotkeyAction.ColorGradient` (`Ctrl+Alt+7`). Fuera de alcance: degradado siguiendo el recorrido o en vivo para lápiz/flecha, degradado en texto y láser, editar pares, recordar el modo entre sesiones, reconocimiento de formas y halo neón.

---

#### HU-20 — Trazo libre en vivo y flecha suavizada
- **Épica:** EP-02 · **Prioridad:** Could · **Estimación:** 8
- **Narrativa:**
  Como usuario, quiero ver la punta y el degradado del lápiz y la flecha mientras trazo, y que mis flechas salgan con curvas limpias aunque mi pulso no sea bueno, para que la anotación se vea final desde el primer momento.

**Criterios de aceptación**
```
Escenario: Degradado en vivo
  Dado que el modo Degradado está activo
  Cuando trazo con el lápiz o la flecha
  Entonces veo el degradado mientras trazo, con el color final en la punta del trazo
  Y al soltar queda igual a lo que vi.

Escenario: Punta de flecha en vivo
  Dado que seleccioné la herramienta "flecha"
  Cuando trazo un recorrido más largo que la punta
  Entonces la punta aparece mientras trazo y sigue la dirección del tramo final.

Escenario: Flecha suavizada
  Dado que seleccioné la herramienta "flecha"
  Cuando trazo una curva con temblor y suelto
  Entonces la flecha queda con una curva continua y sin dientes
  Y una esquina marcada se conserva
  Y el lápiz no recibe este suavizado.

Escenario: Trazo interrumpido
  Dado que estoy trazando con el lápiz o la flecha
  Cuando paso a click-through u oculto el overlay a mitad del trazo
  Entonces lo dibujado queda fijo y no quedan restos en pantalla.

Escenario: Cierre limpio
  Dado que la app está en la bandeja
  Cuando elijo "Salir"
  Entonces el proceso Acetato.exe termina en menos de 2 segundos
  Y los atajos globales quedan liberados.
```
**Notas técnicas:** Spec en [`specs/04-trazo-en-vivo-y-cierre-limpio.md`](./specs/04-trazo-en-vivo-y-cierre-limpio.md). Lápiz y flecha pasan a captura propia con una capa de pintado en vivo (`LiveStrokeLayer`); la flecha se suaviza con un filtro en vivo y un ajuste a curvas Bézier (Schneider) al soltar. El cierre se colgaba porque el hilo de atajos filtraba `WM_QUIT`. Fuera de alcance: suavizado del lápiz, presión del lápiz digital, degradado siguiendo el recorrido y reconocimiento de formas.

---

#### HU-21 — Atajos configurables
- **Épica:** EP-03 · **Prioridad:** Could · **Estimación:** 13
- **Narrativa:**
  Como usuario, quiero ver, cambiar, quitar y restaurar los atajos de Acetato, y que los atajos de dibujo sean cortos sin quitarles `Ctrl+Z` o `Ctrl+S` a mis otras apps, para usar Acetato con las combinaciones que me resultan cómodas.

**Atajos por defecto**

| Acción | Atajo | Activo |
|--------|-------|--------|
| Mostrar/ocultar | `Ctrl+Alt+D` | Siempre |
| Modo dibujo | `Ctrl+Alt+E` | Siempre |
| Tintas | `Ctrl+1…6` | Solo al dibujar |
| Degradado | `Ctrl+7` | Solo al dibujar |
| Deshacer | `Ctrl+Z` | Solo al dibujar |
| Limpiar todo | `Ctrl+Retroceso` | Solo al dibujar |
| Siguiente herramienta | `Ctrl+Espacio` | Solo al dibujar |
| Texto | `Ctrl+T` | Solo al dibujar |
| Láser | `Ctrl+L` | Solo al dibujar |
| Captura | `Ctrl+S` | Solo al dibujar |

**Criterios de aceptación**
```
Escenario: Atajos cortos solo al dibujar
  Dado que el overlay está oculto o en click-through
  Cuando pulso Ctrl+Z en el Bloc de notas
  Entonces el Bloc de notas deshace
  Y al pasar a modo dibujo, Ctrl+Z deshace el último trazo de Acetato.

Escenario: Cambiar un atajo
  Dado que abrí Ajustes desde la barra o la bandeja
  Cuando hago clic en el atajo de Deshacer y pulso Alt+Z
  Entonces Deshacer queda en Alt+Z al instante, sin pulsar Guardar.

Escenario: Combinación no válida
  Dado que estoy capturando un atajo
  Cuando pulso Z sola, Mayús+Z, Alt+F4 o Ctrl+ñ
  Entonces veo el motivo del rechazo y el atajo anterior se conserva.

Escenario: Conflicto con otra acción
  Dado que Láser usa Ctrl+L
  Cuando asigno Ctrl+L a Deshacer y elijo Reemplazar
  Entonces Deshacer queda en Ctrl+L
  Y Láser queda "Sin atajo".

Escenario: Combinación ocupada por otra app
  Dado que otra aplicación registró una combinación
  Cuando intento asignarla
  Entonces veo "En uso por otra aplicación" y no se asigna.

Escenario: Quitar y restaurar
  Dado que cambié o quité atajos
  Cuando elijo Restaurar en una fila o Restaurar todo y confirmo
  Entonces esas acciones vuelven a su atajo por defecto.

Escenario: Persistencia
  Dado que cambié un atajo
  Cuando reinicio Acetato
  Entonces el cambio sigue
  Y %AppData%\Acetato\settings.json solo guarda lo que difiere del predeterminado.

Escenario: Arranque con atajos ocupados
  Dado que otra app ocupa un atajo guardado
  Cuando arranco Acetato
  Entonces aparece la notificación "N atajos no están disponibles"
  Y al hacer clic se abre Ajustes con la fila marcada "No disponible".
```
**Notas técnicas:** Spec en [`specs/05-atajos-configurables.md`](./specs/05-atajos-configurables.md). El mapa de atajos vive en Application (`HotkeyCoordinator`) y se aplica al hilo de atajos mediante una cola; las combinaciones (`KeyChord`) y sus reglas están en Domain. Las combinaciones con `Win` que Windows intercepta antes (p. ej. `Win+E`) no se pueden capturar. Fuera de alcance: atajos en tooltips, otros ajustes, atajos para acciones nuevas, elegir el grupo de cada acción, teclas de símbolo e importar/exportar.

---

#### HU-22 — Atajos por herramienta
- **Épica:** EP-03 · **Prioridad:** Could · **Estimación:** 5
- **Narrativa:**
  Como presentador, quiero elegir cada herramienta y cambiar el grosor con su propio atajo, y ver el atajo de cada botón al pasar el mouse por la barra, para no tener que ciclar herramientas ni abrir Ajustes para descubrirlos.

**Atajos por defecto nuevos**

| Acción | Atajo | Activo |
|--------|-------|--------|
| Lápiz | `Ctrl+P` | Solo al dibujar |
| Borrador | `Ctrl+B` | Solo al dibujar |
| Línea | `Ctrl+I` | Solo al dibujar |
| Flecha | `Ctrl+F` | Solo al dibujar |
| Rectángulo | `Ctrl+R` | Solo al dibujar |
| Más grueso | `Ctrl+RePág` | Solo al dibujar |
| Más fino | `Ctrl+AvPág` | Solo al dibujar |

**Criterios de aceptación**
```
Escenario: Elegir herramienta con su atajo
  Dado que estoy en modo dibujo
  Cuando pulso Ctrl+R
  Entonces la herramienta activa es Rectángulo
  Y el botón Rectángulo de la barra aparece activo.

Escenario: Cambiar el grosor con el teclado
  Dado que estoy en modo dibujo con el grosor más grueso
  Cuando pulso Ctrl+RePág
  Entonces el grosor no cambia
  Y al pulsar Ctrl+AvPág baja un paso.

Escenario: Las otras apps conservan sus atajos
  Dado que el overlay está oculto o en click-through
  Cuando pulso Ctrl+P, Ctrl+F o Ctrl+R en otra aplicación
  Entonces esa aplicación imprime, busca o recarga con normalidad.

Escenario: Configurables como los demás
  Dado que abrí Ajustes
  Cuando miro el grupo Solo al dibujar
  Entonces veo las siete acciones nuevas
  Y puedo cambiarlas, quitarlas y restaurarlas.

Escenario: Atajo en el tooltip
  Dado que Deshacer usa Ctrl+Z
  Cuando paso el mouse sobre Deshacer en la barra
  Entonces el tooltip dice "Deshacer" y "Ctrl+Z" en monoespaciada
  Y si cambio el atajo en Ajustes, el tooltip muestra el nuevo sin reiniciar.
```
**Notas técnicas:** Spec en [`specs/06-atajos-por-herramienta.md`](./specs/06-atajos-por-herramienta.md). Reutiliza el catálogo, el coordinador y Ajustes de la HU-21: solo suma acciones y su presentación. Un `settings.json` existente recibe los atajos nuevos por defecto porque solo guarda diferencias. Fuera de alcance: atajos para Seleccionar y Elipse, atajos de una sola tecla, atajos en popovers y la captura de pantalla (SPEC 07).

---

#### HU-23 — Recortar la pantalla anotada
- **Épica:** EP-04 · **Prioridad:** Could · **Estimación:** 3
- **Narrativa:**
  Como presentador, quiero elegir qué área de la pantalla anotada guardar, para no llevarme todos los monitores pegados en una sola imagen.

**Criterios de aceptación**
```
Escenario: Recortar un área
  Dado que estoy en modo dibujo con trazos en pantalla
  Cuando pulso Ctrl+S
  Entonces se abre la selección de área de Windows
  Y puedo elegir un área de un solo monitor
  Y la imagen incluye los trazos pero no la barra de Acetato.

Escenario: Cancelar el recorte
  Dado que abrí el recorte con Ctrl+S
  Cuando presiono Esc
  Entonces no se guarda nada
  Y Acetato queda en modo puntero con los trazos (HU-24).

Escenario: Las otras apps conservan Ctrl+S
  Dado que el overlay está oculto o en click-through
  Cuando pulso Ctrl+S en otra aplicación
  Entonces esa aplicación guarda con normalidad.

Escenario: Configurable como los demás
  Dado que abrí Ajustes
  Cuando miro el grupo Solo al dibujar
  Entonces la acción se llama "Recortar"
  Y puedo cambiarla, quitarla y restaurarla.
```
**Notas técnicas:** Spec en [`specs/07-recorte-de-pantalla.md`](./specs/07-recorte-de-pantalla.md). Reemplaza a la HU-12: Acetato solo abre la herramienta Recortes de Windows (`ms-screenclip:`), que se encarga de la selección, el portapapeles y el aviso. Se elimina la captura propia (`Imágenes\Acetato` y el aviso «Captura guardada»). El valor interno `Capture` se conserva para que los `settings.json` existentes sigan valiendo. Fuera de alcance: recorte propio, guardar en una carpeta de Acetato, ítem en la bandeja y grabación de video.

---

#### HU-24 — Modo puntero y arranque en modo dibujo
- **Épica:** EP-01 · **Prioridad:** Should · **Estimación:** 5
- **Narrativa:**
  Como presentador, quiero que la app arranque lista para dibujar y salir del dibujo con un botón o con Esc sin ocultar la barra ni los trazos, para alternar rápido entre anotar y usar el computador.

**Criterios de aceptación**
```
Escenario: Arranque en modo dibujo
  Dado que la app está cerrada
  Cuando la abro
  Entonces aparecen la capa y la barra en modo dibujo con el Lápiz
  Y el icono de la bandeja sigue disponible.

Escenario: Salir del dibujo con el botón Puntero
  Dado que estoy en modo dibujo con trazos en pantalla
  Cuando hago clic en Puntero
  Entonces los clics llegan a las ventanas de abajo
  Y la barra y los trazos siguen visibles
  Y el botón Puntero aparece activo.

Escenario: Salir del dibujo con Esc
  Dado que estoy en modo dibujo
  Cuando presiono Esc
  Entonces pasa lo mismo que con el botón Puntero
  Y un segundo Esc llega a la aplicación en foco.

Escenario: Volver a dibujar
  Dado que estoy en modo puntero
  Cuando hago clic en una herramienta de la barra
  Entonces vuelvo al modo dibujo con esa herramienta.

Escenario: Esc mientras escribo un texto
  Dado que estoy escribiendo un Texto
  Cuando presiono Esc
  Entonces el texto se confirma y sigo en modo dibujo.

Escenario: Recortar con un solo Esc para cancelar
  Dado que estoy en modo dibujo
  Cuando pulso Recortar
  Entonces Acetato pasa a modo puntero y se abre el recorte de Windows
  Y un solo Esc cancela el recorte.
```
**Notas técnicas:** Spec en [`specs/08-modo-puntero.md`](./specs/08-modo-puntero.md). El Puntero no es una `ToolKind`: es el modo click-through de HU-02 llevado a la barra. `Esc` es un atajo fijo que solo se registra en modo dibujo y no aparece en Ajustes. Fuera de alcance: herramienta Seleccionar (HU-14), `Esc` configurable y arranque con Windows. El botón de ojo llegó después con la HU-25.

---

#### HU-25 — Plegar la barra con el ojo
- **Épica:** EP-02 · **Prioridad:** Should · **Estimación:** 3
- **Narrativa:**
  Como presentador, quiero plegar la barra a un solo botón y desplegarla cuando la necesite, para que no tape lo que presento mientras sigo dibujando.

**Criterios de aceptación**
```
Escenario: Plegar con el ojo
  Dado que la barra está desplegada
  Cuando hago clic en el ojo
  Entonces la barra queda en asa, separador y ojo tachado
  Y el asa y el ojo no se mueven de sitio
  Y se cierran los popovers abiertos.

Escenario: Desplegar con el ojo
  Dado que la barra está plegada
  Cuando hago clic en el ojo tachado
  Entonces vuelve la barra completa.

Escenario: Dibujar con la barra plegada
  Dado que la barra está plegada
  Cuando dibujo o uso un atajo
  Entonces funciona igual que con la barra desplegada.

Escenario: Atajo Ctrl+Alt+H
  Dado que la capa está visible, en modo dibujo o en modo puntero
  Cuando pulso Ctrl+Alt+H
  Entonces la barra se pliega o se despliega
  Y con la capa oculta el atajo no hace nada.

Escenario: Memoria de la sesión
  Dado que plegué la barra
  Cuando oculto la capa y la vuelvo a mostrar
  Entonces la barra sigue plegada
  Y al reiniciar la app arranca desplegada.
```
**Notas técnicas:** Spec en [`specs/09-barra-plegable-y-cursor-de-tinta.md`](./specs/09-barra-plegable-y-cursor-de-tinta.md). El estado vive en el puerto `IToolbarLayout` (Application), compartido por la barra y el atajo. El atajo se llama «Plegar barra» en Ajustes (grupo Siempre); si el usuario ya tenía `Ctrl+Alt+H` en otra acción, gana la suya. Fuera de alcance: recordar el estado entre sesiones y animar el pliegue.

---

#### HU-26 — Cursor de tinta
- **Épica:** EP-02 · **Prioridad:** Should · **Estimación:** 3
- **Narrativa:**
  Como presentador, quiero que el cursor muestre el color y el grosor con que voy a pintar, para no enterarme al soltar el primer trazo.

**Criterios de aceptación**
```
Escenario: Círculo de tinta
  Dado que tengo Lápiz, Línea, Flecha o Rectángulo en modo dibujo
  Cuando muevo el mouse sobre la capa
  Entonces el cursor es un círculo relleno de la tinta activa con aro de contraste
  Y mide lo mismo que el trazo, con un mínimo de 6 DIP
  Y el trazo empieza en su centro.

Escenario: Cambio al instante
  Dado que veo el círculo de tinta
  Cuando cambio la tinta o el grosor con un atajo, la rueda o la barra
  Entonces el círculo cambia sin mover el mouse.

Escenario: Modo degradado
  Dado que elegí el degradado
  Cuando miro el cursor
  Entonces muestra el par del próximo trazo
  Y cambia después de cada trazo.

Escenario: Otras herramientas
  Dado que elijo Texto, Láser o Borrador, o paso a modo puntero
  Cuando miro el cursor
  Entonces es el mismo de antes.
```
**Notas técnicas:** Spec en [`specs/09-barra-plegable-y-cursor-de-tinta.md`](./specs/09-barra-plegable-y-cursor-de-tinta.md). Es un cursor real de Windows (`.cur` de 32 bits creado en memoria y cacheado), no un dibujo en la capa, para que no se quede atrás del mouse. Cada monitor lo genera a su escala. Fuera de alcance: círculo para el Borrador y previsualizar la forma antes de hacer clic.

#### HU-27 — Tintas degradadas
- **Épica:** EP-02 · **Prioridad:** Could · **Estimación:** 3
- **Narrativa:**
  Como presentador, quiero que cada tinta pinte un degradado fijo hacia su tono vecino, para tener el acabado del degradado sin perder el control del color.

**Criterios de aceptación**
```
Escenario: Encender el interruptor
  Dado que abro Ajustes
  Cuando enciendo «Tintas degradadas» en el bloque Dibujo
  Entonces el siguiente trazo de Lápiz, Línea, Flecha o Rectángulo va de la tinta a su vecina
  Y roja va a rosa, azul a índigo, amarilla a naranja, verde a lima, blanca y negra a gris
  Y Texto y Láser siguen con la tinta plana.

Escenario: Lo que se ve
  Dado que el interruptor está encendido
  Cuando abro el popover de color o miro el cursor
  Entonces las muestras, el botón Color y el cursor enseñan el par de cada tinta.

Escenario: Modo neón
  Dado que el interruptor está encendido
  Cuando elijo el degradado neón (Ctrl+7)
  Entonces cada trazo sigue tomando un par neón al azar.

Escenario: Memoria
  Dado que encendí el interruptor
  Cuando reinicio la app
  Entonces sigue encendido
  Y «Restaurar todo» no lo apaga.

Escenario: Lo ya dibujado
  Dado que hay trazos en pantalla
  Cuando enciendo o apago el interruptor
  Entonces esos trazos no cambian.
```
**Notas técnicas:** Spec en [`specs/10-tintas-degradadas.md`](./specs/10-tintas-degradadas.md). Un solo tipo `GradientPair` (neón o tinta → vecina) recorre la tubería del degradado. La opción se guarda en la sección `drawing` de `settings.json`, que conserva los atajos. Fuera de alcance: elegir la vecina a mano, un atajo para el interruptor y degradado en Texto o Láser.

#### HU-28 — Redimensionar lo seleccionado
- **Épica:** EP-02 · **Prioridad:** Could · **Estimación:** 5
- **Narrativa:**
  Como presentador, quiero agrandar o achicar lo que seleccioné con Mover, para corregir un dibujo sin borrarlo y hacerlo de nuevo.

**Criterios de aceptación**
```
Escenario: Crecer parejo
  Dado que «Transformación libre» está apagado en Ajustes
  Y seleccioné un círculo con Mover
  Cuando jalo cualquiera de sus tiradores
  Entonces crece o se encoge sin dejar de ser círculo
  Y el grosor de su línea no cambia.

Escenario: Estirar libre
  Dado que «Transformación libre» está encendido
  Cuando jalo el tirador del lado derecho de un círculo
  Entonces se estira solo a lo ancho y queda un óvalo
  Y el grosor de su línea no cambia.

Escenario: Flecha y texto
  Dado que seleccioné una flecha y un texto
  Cuando los agrando
  Entonces la flecha se alarga y su punta conserva su tamaño
  Y la letra del texto crece sin deformarse.

Escenario: Deshacer
  Dado que cambié el tamaño de una selección
  Cuando pulso Ctrl+Z
  Entonces vuelve a su tamaño y su sitio.
```
**Notas técnicas:** Spec en [`specs/12-redimensionar-y-recordar-ajustes.md`](./specs/12-redimensionar-y-recordar-ajustes.md). Usa los tiradores del lienzo de Windows; el arrastre lo hace Acetato para ver el cambio en vivo y forzar la proporción. La punta de la flecha se rehace con `ArrowHeadBuilder`. El interruptor se guarda en la sección `drawing`. Fuera de alcance: rotar, escalar el grosor y redimensionar con Ctrl.

#### HU-29 — Recordar la última sesión
- **Épica:** EP-03 · **Prioridad:** Could · **Estimación:** 3
- **Narrativa:**
  Como presentador, quiero que Acetato abra con la tinta, el grosor, la herramienta y la barra como los dejé, para no configurarlo cada vez.

**Criterios de aceptación**
```
Escenario: Dibujo
  Dado que elegí tinta azul, el grosor más grueso y la Flecha
  Cuando cierro y vuelvo a abrir Acetato
  Entonces sigue la tinta azul, el grosor más grueso y la Flecha.

Escenario: Barra
  Dado que arrastré la barra y la plegué con el ojo
  Cuando cierro y vuelvo a abrir Acetato
  Entonces la barra aparece plegada donde la dejé.

Escenario: Monitor ausente
  Dado que dejé la barra en un monitor que ya no está conectado
  Cuando abro Acetato
  Entonces la barra aparece arriba al centro del monitor del cursor.
```
**Notas técnicas:** Spec en [`specs/12-redimensionar-y-recordar-ajustes.md`](./specs/12-redimensionar-y-recordar-ajustes.md). Sección `session` de `settings.json`. La posición va en píxeles físicos con su monitor y se guarda al salir; lo demás, al cambiar. Fuera de alcance: recordar los dibujos y el modo puntero.

#### HU-30 — Correr sobre .NET 10
- **Épica:** EP-03 · **Prioridad:** Must · **Estimación:** 2
- **Narrativa:**
  Como usuario, quiero que Acetato corra sobre una versión de .NET con soporte, para seguir recibiendo parches de seguridad después del 10-11-2026.

**Criterios de aceptación**
```
Escenario: Mismo comportamiento
  Dado que Acetato se compila con .NET 10
  Cuando lo abro y dibujo
  Entonces todo funciona igual que con .NET 9.

Escenario: Build limpio
  Dado el repositorio actualizado
  Cuando ejecuto dotnet build -warnaserror y dotnet test
  Entonces ambos terminan en verde sin reglas suprimidas nuevas.
```
**Notas técnicas:** Spec en [`specs/13-base-para-produccion.md`](./specs/13-base-para-produccion.md). Los 8 proyectos a `net10.0` / `net10.0-windows10.0.19041.0`, `global.json` al SDK 10 y `Microsoft.Extensions.*` a 10.0.x. Solo se actualizan los paquetes que .NET 10 exige.

#### HU-31 — Una sola copia abierta
- **Épica:** EP-03 · **Prioridad:** Should · **Estimación:** 2
- **Narrativa:**
  Como presentador, quiero que abrir Acetato cuando ya está abierto me lleve al modo dibujo, para no quedarme con una copia sin atajos.

**Criterios de aceptación**
```
Escenario: Abrir dos veces
  Dado que Acetato ya está abierto con la barra oculta
  Cuando lo abro otra vez
  Entonces no queda un segundo proceso abierto
  Y la barra aparece en modo dibujo
  Y los atajos siguen funcionando.

Escenario: Dos usuarios de Windows
  Dado que otro usuario tiene Acetato abierto en su sesión del mismo equipo
  Cuando lo abro en mi sesión
  Entonces se abre normalmente.
```
**Notas técnicas:** Spec en [`specs/13-base-para-produccion.md`](./specs/13-base-para-produccion.md). Mutex y señal con nombre en `Local\`; la segunda copia avisa a la primera y sale. Sin P/Invoke.

#### HU-32 — Registro y manejo de errores
- **Épica:** EP-03 · **Prioridad:** Should · **Estimación:** 5
- **Narrativa:**
  Como usuario que paga, quiero que un fallo no me cierre Acetato sin aviso y que quede anotado, para que soporte pueda ayudarme.

**Criterios de aceptación**
```
Escenario: Error menor
  Dado que ocurre un error inesperado en la interfaz
  Cuando sigo usando Acetato
  Entonces la app sigue abierta
  Y veo un aviso de Windows solo la primera vez en la sesión
  Y el error queda en el registro del día.

Escenario: Error grave
  Dado que ocurre un error del que Acetato no puede recuperarse
  Entonces veo un mensaje de que se va a cerrar
  Y el error queda en el registro.

Escenario: Retención
  Dado que hay registros de 9 días distintos
  Cuando abro Acetato
  Entonces quedan solo los últimos 7.
```
**Notas técnicas:** Spec en [`specs/13-base-para-produccion.md`](./specs/13-base-para-produccion.md). Serilog en `%LocalAppData%\Acetato\logs`, un archivo por día. Tres errores de interfaz en 10 s cierran la app. Nada sale del equipo. Fuera de alcance: enviar errores a un servidor.

#### HU-33 — Acerca de y Reportar problema
- **Épica:** EP-03 · **Prioridad:** Should · **Estimación:** 3
- **Narrativa:**
  Como usuario, quiero ver la versión de Acetato y armar un reporte con un clic, para enviarle a soporte todo lo que necesita.

**Criterios de aceptación**
```
Escenario: Versión
  Dado que abro Ajustes
  Entonces veo «Acetato 0.9.0» en el bloque «Acerca de»
  Y «Copiar versión» la deja en el portapapeles.

Escenario: Reporte
  Dado que pulso «Reportar problema»
  Entonces aparece un .zip en el escritorio con los registros, settings.json y la información del sistema
  Y se abre el Explorador con el archivo seleccionado
  Y ningún archivo contiene mi nombre de usuario ni el nombre del equipo.
```
**Notas técnicas:** Spec en [`specs/13-base-para-produccion.md`](./specs/13-base-para-produccion.md). Versión `0.9.0` en `Directory.Build.props`; la completa (con el commit) va al registro y al reporte. Fuera de alcance: «Acerca de» en la bandeja o en la barra, buscar actualizaciones.

#### HU-34 — Resaltador
- **Épica:** EP-02 · **Prioridad:** Should · **Estimación:** 3
- **Narrativa:**
  Como presentador, quiero marcar una frase con un marcador translúcido, para señalarla sin taparla.

**Criterios de aceptación**
```
Escenario: Resaltar
  Dado que elijo Resaltador
  Cuando paso el mouse sobre un texto con el botón apretado
  Entonces el texto sigue leyéndose a través de la marca
  Y la marca usa la tinta elegida con el grosor multiplicado por 3.

Escenario: Debajo de lo demás
  Dado que dibujé con el Lápiz sobre una zona
  Cuando después resalto esa zona
  Entonces el trazo del Lápiz queda por encima de la marca.

Escenario: Repasar
  Dado que resalté una frase
  Cuando paso otra vez por encima con la misma tinta
  Entonces la marca no se oscurece.
```
**Notas técnicas:** Spec en [`specs/14-resaltador-y-pizarra.md`](./specs/14-resaltador-y-pizarra.md). Herramienta nueva `ToolKind.Highlighter` con el resaltador de WPF (`DrawingAttributes.IsHighlighter`, 50 % fijo). Atajo `Ctrl+U`. Con el Degradado usa la última tinta sólida. Fuera de alcance: presión del lápiz, resaltador recto o con degradado, transparencia configurable.

#### HU-35 — Pizarra
- **Épica:** EP-02 · **Prioridad:** Should · **Estimación:** 5
- **Narrativa:**
  Como presentador, quiero una pizarra blanca o negra con su propia hoja, para explicar algo aparte sin la pantalla detrás y volver a ella intacta.

**Criterios de aceptación**
```
Escenario: Prender la pizarra
  Dado que estoy en modo dibujo
  Cuando pulso el botón Pizarra
  Entonces el monitor del cursor se cubre con una pizarra blanca vacía
  Y lo dibujado sobre la pantalla de ese monitor queda escondido.

Escenario: Ciclo de colores
  Dado que la pizarra está blanca
  Cuando pulso el botón Pizarra
  Entonces pasa a negra sin perder lo dibujado
  Y al pulsar otra vez se apaga y vuelve la pantalla con sus dibujos.

Escenario: Tinta contraria
  Dado que la tinta es blanca
  Cuando la pizarra pasa a blanca
  Entonces la tinta cambia a negra.

Escenario: Salir del modo dibujo
  Dado que la pizarra está prendida
  Cuando pulso Esc
  Entonces la pizarra se apaga y su hoja queda guardada.
```
**Notas técnicas:** Spec en [`specs/14-resaltador-y-pizarra.md`](./specs/14-resaltador-y-pizarra.md). Dos láminas por monitor, cada una con su historial. `WhiteboardController` aparte de `OverlayBroadcaster`. Colores propios `Board.*`. Atajo `Ctrl+W`. Fuera de alcance: pizarra en todos los monitores, más colores, varias páginas y recordarla entre sesiones.

#### HU-36 — Degradado en el texto
- **Épica:** EP-02 · **Prioridad:** Could · **Estimación:** 2
- **Narrativa:**
  Como presentador, quiero que el texto tome el degradado que tengo elegido, para que combine con mis trazos.

**Criterios de aceptación**
```
Escenario: Texto con degradado
  Dado que el modo Degradado o las Tintas degradadas están activos
  Cuando escribo un texto y lo fijo
  Entonces el texto se ve con el par de colores, en diagonal sobre su recuadro
  Y conserva ese par aunque luego cambie el modo.

Escenario: Texto vacío
  Dado que el modo Degradado está activo
  Cuando abro un texto y lo dejo vacío
  Entonces no queda nada
  Y el par del siguiente trazo no cambia.
```
**Notas técnicas:** Spec en [`specs/15-degradado-en-texto.md`](./specs/15-degradado-en-texto.md). `DiagonalGradientBrush` (compartido con el cursor de tinta) y `TextAnnotationBehavior`. Fuera de alcance: degradado en el láser, por letra y elegir el par aparte.

#### HU-37 — Abrir al iniciar Windows
- **Épica:** EP-03 · **Prioridad:** Should · **Estimación:** 3
- **Narrativa:**
  Como presentador, quiero que Acetato quede abierto y escondido desde que prendo el equipo, para usar sus atajos sin abrirlo antes.

**Criterios de aceptación**
```
Escenario: Apagado de entrada
  Dado que nunca toqué la opción
  Cuando abro Ajustes
  Entonces «Abrir al iniciar Windows» está apagado.

Escenario: Abrir escondido
  Dado que encendí «Abrir al iniciar Windows»
  Cuando inicio sesión en Windows
  Entonces Acetato abre solo con el ícono junto al reloj
  Y Ctrl+Alt+D lo muestra en modo dibujo.

Escenario: Desactivado desde Windows
  Dado que lo desactivé en el Administrador de tareas
  Cuando abro Ajustes
  Entonces la opción aparece apagada
  Y encenderla otra vez la deja habilitada en el Administrador de tareas.

Escenario: Abrirlo a mano estando escondido
  Dado que Acetato abrió escondido al iniciar sesión
  Cuando lo abro desde el menú Inicio
  Entonces se muestra en modo dibujo
  Y queda una sola copia abierta.

Escenario: Windows no acepta el cambio
  Dado que una política de la empresa bloquea la lista de arranque
  Cuando enciendo la opción
  Entonces el interruptor vuelve a su posición
  Y la pista dice «No se pudo cambiar».
```
**Notas técnicas:** Spec en [`specs/16-bienvenida-y-abrir-al-iniciar.md`](./specs/16-bienvenida-y-abrir-al-iniciar.md). Valor `Acetato` en `HKCU\…\CurrentVersion\Run` = `"<carpeta>\Acetato.exe" --background` (`RegistryStartupRegistration`); la marca del Administrador de tareas se lee en `…\Explorer\StartupApproved\Run` y se borra al encender. El estado lo guarda Windows, no `settings.json`. Con `--background` (`LaunchArguments`) no se muestran la capa ni la barra. Si Acetato cambió de carpeta, al arrancar se corrige la dirección. Bloque «Inicio» en Ajustes (`StartupOptionViewModel`). Fuera de alcance: el mecanismo de la Store (MSIX).

#### HU-38 — Bienvenida
- **Épica:** EP-03 · **Prioridad:** Should · **Estimación:** 3
- **Narrativa:**
  Como usuario nuevo, quiero ver al abrir Acetato por primera vez los atajos clave y dónde queda la app, para no quedarme atrapado en el modo dibujo.

**Criterios de aceptación**
```
Escenario: Primera vez
  Dado que nunca pulsé «Entendido», aunque ya usara Acetato
  Cuando aparece la barra
  Entonces debajo sale una tarjeta con Mostrar u ocultar, Volver a usar la pantalla y Plegar la barra, con mis atajos vigentes
  Y dice que Acetato sigue junto al reloj y que los atajos se cambian en Ajustes.

Escenario: Se usa con la tarjeta abierta
  Dado que la tarjeta está abierta
  Cuando dibujo, uso la barra, la arrastro o pulso Esc
  Entonces la tarjeta sigue ahí, pegada a la barra
  Y Ctrl+Alt+D la esconde y la vuelve a mostrar con la barra.

Escenario: Entendido
  Dado que la tarjeta está abierta
  Cuando pulso «Entendido» y reinicio Acetato
  Entonces la tarjeta ya no sale
  Y si cierro Acetato sin pulsarlo, vuelve a salir.

Escenario: Volver a verla
  Dado que ya cerré la tarjeta
  Cuando pulso «Ver bienvenida» en Ajustes
  Entonces la tarjeta vuelve a salir bajo la barra.
```
**Notas técnicas:** Spec en [`specs/16-bienvenida-y-abrir-al-iniciar.md`](./specs/16-bienvenida-y-abrir-al-iniciar.md). `WelcomeGuide` (Application) y sección `welcome` de `settings.json` (`JsonWelcomeStore`); sin la sección cuenta como no vista. `Popup` bajo la barra (`WelcomeCardViewModel`) que la sigue al arrastrarla, plegarla o desplegarla (`PopupFollowBehavior`, que la reabre al pasar a un monitor con otra escala), a 10 px del borde de la barra (`PopupGapBehavior`) y que Recortar no captura (`PopupWindowStyleBehavior`). Si Acetato abrió escondido, la tarjeta espera a que se muestre la barra. Fuera de alcance: recorrido paso a paso y «Ver bienvenida» en la bandeja.

#### HU-39 — Acetato en inglés
- **Épica:** EP-03 · **Prioridad:** Should · **Estimación:** 5
- **Narrativa:**
  Como presentador que no habla español, quiero ver Acetato en inglés, para usarlo sin adivinar qué hace cada botón.

**Criterios de aceptación**
```
Escenario: Como Windows
  Dado que nunca toqué el bloque «Idioma»
  Cuando abro Acetato con Windows en español
  Entonces sale en español
  Y con Windows en inglés u otro idioma que no sea español, sale en inglés.

Escenario: Cambiar al instante
  Dado que Ajustes está abierto
  Cuando toco «English»
  Entonces Ajustes, los textos de la barra, el menú del ícono junto al reloj y la tarjeta de bienvenida abierta cambian a inglés sin cerrarse
  Y los atajos se leen con nombres de teclas en inglés, como «Ctrl+Shift+Backspace».

Escenario: Se recuerda
  Dado que elegí «English»
  Cuando reinicio Acetato
  Entonces sigue en inglés.

Escenario: Quien ya usaba Acetato
  Dado un settings.json de antes de esta versión, o con un valor raro en «language»
  Cuando abro Acetato
  Entonces cuenta como «Como Windows».

Escenario: Avisos y reporte
  Dado que Acetato está en inglés
  Cuando sale un aviso de Windows o pulso «Report a problem»
  Entonces el aviso sale en inglés y el reporte se llama «Acetato-report-….zip»
  Y el registro de errores y el diagnóstico de adentro siguen en español.
```
**Notas técnicas:** Spec en [`specs/17-acetato-en-ingles.md`](./specs/17-acetato-en-ingles.md). Textos en `Localization/Texts.resx` (español, idioma base) y `Texts.en.resx` (inglés) de Application, leídos por `TextCatalog`. `LanguageSettings` resuelve «Como Windows» con el idioma de pantalla de Windows (`WindowsSystemLanguage`, leído al arrancar) y guarda la elección en la sección `language` de `settings.json` (`JsonLanguageStore`: `system`, `es`, `en`). En XAML, `{loc:T Clave}` enlaza con `Translations`, que avisa a las pantallas al cambiar el idioma. Bloque «Idioma» arriba de Ajustes (`LanguageOptionViewModel`). Dos tests guardianes: cada clave en los dos archivos y ningún texto escrito a mano en el XAML. Fuera de alcance: otros idiomas, el README, la ficha de la Store y la web en inglés.

#### HU-40 — Prueba de 7 días y suscripción
- **Épica:** EP-03 · **Prioridad:** Must · **Estimación:** 8
- **Narrativa:**
  Como dueño de Acetato, quiero que solo funcione con una suscripción activa o en prueba, para que el producto se pague sin un servidor propio.

**Criterios de aceptación**
```
Escenario: Sin suscripción
  Dado que no tengo suscripción ni prueba
  Cuando abro Acetato a mano
  Entonces sale la ventanita «Prueba Acetato 7 días gratis» y no salen la capa ni la barra
  Y cualquier atajo de Acetato abre la ventanita sin dibujar ni cambiar nada
  Y el menú del ícono junto al reloj solo trae «Suscripción de Acetato» y «Salir».

Escenario: Al iniciar Windows
  Dado que no tengo suscripción y Acetato abre al iniciar Windows
  Cuando inicio sesión
  Entonces no sale nada en pantalla: solo el ícono junto al reloj.

Escenario: Empezar la prueba
  Dado que la ventanita está abierta
  Cuando pulso «Empezar prueba»
  Entonces aparecen la capa y la barra sin reiniciar Acetato
  Y si nunca vi la bienvenida, sale justo después.

Escenario: Sin respuesta
  Dado que no se puede preguntar por la suscripción
  Cuando pulso «Ya tengo suscripción»
  Entonces la ventanita dice «No se pudo comprobar. Revisa tu conexión» y sigue abierta.

Escenario: Sin internet
  Dado que la última respuesta guardada tiene 7 días o menos
  Cuando abro Acetato sin poder preguntar
  Entonces funciona con esa respuesta
  Y con una de más de 7 días, o fechada en el futuro, queda bloqueado.

Escenario: Estado en Ajustes
  Dado que estoy en prueba
  Cuando abro Ajustes
  Entonces el bloque «Suscripción» dice «Prueba: termina el …» con la fecha
  Y «Administrar suscripción» abre la cuenta de Microsoft en el navegador.

Escenario: Vence con Acetato abierto
  Dado que la suscripción vence con Acetato abierto
  Cuando llega la pregunta diaria
  Entonces se esconden la capa y la barra en esa pregunta, nunca antes.
```
**Notas técnicas:** Spec en [`specs/18-prueba-y-suscripcion.md`](./specs/18-prueba-y-suscripcion.md). `SubscriptionGate` (Application) pregunta a `ISubscriptionSource` y guarda cada respuesta con su hora en `ISubscriptionCache`; sin respuesta usa la nota mientras `OfflineGrace` (Domain) diga que vale: 7 días y nunca fechada en el futuro. La nota va en `%AppData%\Acetato\subscription.dat`, cifrada con la llave del usuario de Windows (`ProtectedSubscriptionCache`). Quien responde: `DevSubscriptionSource` (`--suscripcion=prueba|activa|ninguna`, solo en la versión de desarrollo) o `InterimSubscriptionSource` (siempre «activa» en la versión de la tienda hasta el SPEC 20). En Presentation, `SubscriptionLock` decide qué se muestra al arrancar y frena atajos y menú; `DailySubscriptionCheck` pregunta cada 24 horas; `SubscriptionWindow` es la ventanita y `SubscriptionOptionViewModel` el bloque de Ajustes. Fuera de alcance: el paquete MSIX (SPEC 19), el cobro real de la Microsoft Store y el precio (SPEC 20), la prueba sin tarjeta, una versión gratis y el aviso del último día.

---

## Definition of Done (global)

Una historia se considera **terminada** cuando:

1. Cumple **todos** sus criterios de aceptación.
2. El código compila sin warnings nuevos.
3. Fue probada manualmente en **Windows 11** (y en multi-monitor cuando aplique).
4. Los atajos no chocan con atajos comunes del sistema operativo.
5. No hay fugas de memoria evidentes tras activar/desactivar la capa repetidas veces.
6. El commit sigue **Conventional Commits**.

---

## Roadmap sugerido

1. **Sprint 0 / Spike:** HU-01 → HU-02 → HU-03 → HU-04 (núcleo funcional usable).
2. **Iteración 1:** HU-05 → HU-06 → HU-07 (herramientas básicas de dibujo).
3. **Iteración 2:** HU-08 (integración con el sistema).
4. **Backlog futuro:** HU-09, HU-10, HU-11, HU-12.
5. **Iteración 5 — pulido de herramientas:** primero las rápidas HU-15, HU-16, HU-17
   (láser, elipse, rehacer —descartada—); luego las mayores HU-13, HU-14 (texto, mover);
   HU-18 (blur acrílico real) al final como pulido visual.