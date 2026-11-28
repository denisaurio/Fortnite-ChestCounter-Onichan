> 🌸 **OpenChestForToken — Edición Onichan v1.7.1** — mapa real de Battle Royale con chinchetas editables, seis compañeras kawaii, recompensas con imágenes, tutorial completo y overlay con tema.
> [**Descargar el .exe**](https://github.com/denisaurio/Fortnite-ChestCounter-Onichan/releases/latest) · [Novedades](README.onichan.md) · [Notas de la versión](RELEASE_NOTES.md)
> Basado en [LED-N/Fortnite-ChestCounter](https://github.com/LED-N/Fortnite-ChestCounter) v1.5.1 (MIT), adaptado por el fork [denisaurio/Fortnite-ChestCounter-Onichan](https://github.com/denisaurio/Fortnite-ChestCounter-Onichan).

<div align="center">

[English](README.md) · [Français](README.fr.md) · **Español**

<img src="docs/icon.png" alt="" width="88">

# OpenChestForToken

[![versión](https://img.shields.io/github/v/release/denisaurio/Fortnite-ChestCounter-Onichan?style=flat-square&label=versi%C3%B3n&color=e8b04b)](../../releases/latest) [![descargas](https://img.shields.io/github/downloads/denisaurio/Fortnite-ChestCounter-Onichan/total?style=flat-square&label=descargas&color=e8b04b)](../../releases) ![Windows 10 | 11](https://img.shields.io/badge/Windows-10%20%7C%2011-3a7bd5?style=flat-square) [![licencia](https://img.shields.io/github/license/denisaurio/Fortnite-ChestCounter-Onichan?style=flat-square&label=licencia&color=555)](LICENSE)

**Cuenta cada cofre que abres en Fortnite, partida tras partida, con una interfaz onichan y un overlay que se integra en el juego.**

<img src="docs/overlay-es.png" alt="Overlay entre dos partidas" height="150">&nbsp;&nbsp;&nbsp;&nbsp;<img src="docs/overlay-match-es.png" alt="Overlay durante una partida" height="150">

[**⬇ Descargar `OpenChestForToken By denisaurio.exe`**](../../releases/latest) · Windows 10 / 11 · gratis · un solo archivo, sin instalación

</div>

---

OpenChestForToken lee las repeticiones que Fortnite guarda después de cada partida y lleva la cuenta de los cofres que has abierto, además de los **tesoros de la búsqueda del tesoro** conseguidos con tus cofres. Un overlay transparente muestra tus cifras sobre el juego y la ventana guarda todo tu historial, tus probabilidades y tu colección. La pestaña **Mapa** muestra el mapa real de Battle Royale para planear tus caídas y rutas.

> Cuenta los cofres **que has abierto**. El mapa y sus chinchetas son una ayuda visual: no detectan cofres ni sustituyen a las repeticiones.

## Cómo funciona (y por qué es seguro)

Fortnite puede grabar un **archivo de repetición** de cada partida en tu PC. La app lee esos archivos cuando la partida termina, y nada más.

- ✅ **Solo lee las repeticiones**: los archivos `.replay` de `%LOCALAPPDATA%\FortniteGame\Saved\Demos`. Se abren en solo lectura y nunca se modifican.
- ✅ **Ninguna modificación del juego**: no se toca la carpeta de instalación de Fortnite ni se inyecta nada en el proceso del juego.
- ✅ **No se envía ningún dato**: sin inicio de sesión, sin acceso a tu cuenta de Epic, sin telemetría. Solo descarga de GitHub los datos de la búsqueda del tesoro y sus imágenes. El actualizador está desactivado en esta edición: el `.exe` nunca se sustituye automáticamente.
- ✅ **Nada abierto a la red**: la ventana sirve su página solo a tu PC (`127.0.0.1`, con una clave aleatoria).
- ✅ **Ligero y de un solo archivo**: prioridad baja, pausa entre partidas y recursos (mapa, retratos, recompensas y fuentes) incluidos en el ejecutable. No hacen falta archivos extra junto al `.exe`.

> [!IMPORTANT]
> **Las repeticiones deben estar activadas en Fortnite**: *Ajustes → Juego → Repeticiones → Grabar repeticiones: **Activado***. Sin repeticiones no hay nada que contar. Fortnite escribe la clave de descifrado al terminar la partida, así que los cofres se añaden **unos segundos después**, no durante la partida; mientras juegas, un punto rojo acompaña al total del overlay.

## Para empezar

1. Descarga **`OpenChestForToken By denisaurio.exe`** desde la [última release](../../releases/latest). Es el único archivo que necesitas.
2. Activa las repeticiones en Fortnite (ver arriba).
3. Ejecuta el `.exe`. Windows puede mostrar «Windows protegió tu PC» al no estar firmado: *Más información → Ejecutar de todas formas*.
4. Se abre la ventana. La tarjeta de bienvenida ajusta lo esencial (después lo cambias en **Ajustes**) y las repeticiones ya presentes se cuentan enseguida.
5. Deja la app abierta mientras juegas. Puedes minimizarla: sigue contando. Cierra Fortnite en **Pantalla completa en ventana** para ver el overlay sobre el juego.

<p align="center"><img src="docs/welcome-es.png" alt="Primer inicio: tarjeta de bienvenida" width="820"></p>

> [!TIP]
> Fortnite conserva solo un número limitado de repeticiones sin guardar y borra las más antiguas; una partida jugada con la app cerrada no se cuenta. **Abrir con Fortnite** sigue desactivado hasta que lo confirmes explícitamente en **Ajustes**.

## Las ocho pestañas

| Pestaña | Qué encontrarás |
|---|---|
| **Inicio** | Total, sesión, última partida, tesoros, avatar recortado (sin fondo cuadrado de color), botones del overlay y registro de actividad. |
| **Informe** | Estadísticas completas con estilo kawaii, probabilidades, colección y desglose de cofres del escuadrón. |
| **Mapa** | Mapa real de Battle Royale, chinchetas de POI, asistente de caída, ruta, cálculo aproximado y recompensas. |
| **Compañeras** | Seis compañeras, sus retratos, parámetros de voz y vista previa del overlay. |
| **Tutorial** | Guía paso a paso con controles de reproducción y estado de completado. |
| **Overlay** | Overlay en pantalla y página transparente para OBS. |
| **Ajustes** | Idioma, horas, área de notificación, arranque, carpeta de repeticiones y perfil. |
| **Ayuda** | Funcionamiento, carpeta de datos, registro de errores, enlace para informar de problemas y **Desinstalar**. |

Arriba, junto al nombre, ves tu cuenta y el estado (*Esperando una partida*, *Partida en curso*, *Contando los cofres…*). Volver a abrir `OpenChestForToken By denisaurio.exe` trae la ventana al frente.

<p align="center"><img src="docs/home-es.png" alt="Pestaña Inicio" width="820"></p>

## Mapa, asistente de caída y ruta

La pestaña **Mapa** usa una **imagen real del mapa de Fortnite Battle Royale**. Las chinchetas de lugares conocidos se colocan a partir de los datos de puntos de interés (POI) de **Fortnite.GG**. Puedes:

- **Arrastrar** una chincheta para recolocarla.
- **Renombrarla**, **añadir** chinchetas nuevas y **borrar** las que ya no quieras.
- **Guardar** el mapa en tu perfil: tus cambios se conservan entre sesiones.
- **Hacer clic en el mapa** para desplegarlo a pantalla completa: usa la rueda del ratón o los botones **+ / −** para acercar y alejar, arrastra la vista para moverte y **Ver mapa completo** para volver a encuadrarlo.
- **Descargar mapa con mis pines** para guardar un PNG del mapa real con todas tus chinchetas (y la ruta sugerida) dibujadas encima. Incluye también los pines que aún no hayas guardado.

El asistente de caída («¿Con qué espíritu caes?») sigue disponible y dibuja una **ruta sugerida** desde la zona elegida. Las chinchetas y la ruta son planificación; el recuento de cofres procede siempre de las repeticiones.

## Compañeras y voces

Seis compañeras onichan: **Bocchi, Ryo, Nijika, Kasane Teto, Kita Ikuyo y Kanon Shibuya**. Cada una tiene **arte recortado en formato cuadrado** y **parámetros de voz propios** (tono, velocidad y volumen). Elige una en **Compañeras** y prueba su reacción al abrir cofres.

- **Voces Fish Audio incluidas**: cada compañera tiene un **clip MP3 propio generado con fish.audio** y empaquetado dentro del ejecutable; funciona sin clave de API ni conexión. Bocchi, Ryo y Nijika usan clones propios (los clips de **Ryo Yamada** y **Nijika** se regeneraron desde sus modelos de fish.audio); Kasane Teto, Kita y Kanon usan voces públicas de la biblioteca de Fish Audio. **No se incluyen grabaciones de las actrices originales**.
- **Respaldo**: si el navegador no puede reproducir el clip, se usa la síntesis de voz de Windows con el tono, la velocidad y el volumen de cada personaje. No necesitas configurar nada.

## Recompensas

La pestaña **Mapa** incluye tarjetas de recompensas con **imágenes locales**, emparejadas por título o identificador de recompensa. Cubren las **semanas 1 a 4** e incluyen **marcadores provisionales para la semana 5** mientras se publican los datos definitivos. Marca **Tengo** y **Quiero** para organizar tu colección; se guarda en tu perfil.

<p align="center"><img src="docs/edit-es.png" alt="Edición de cifras y recompensas" width="820"></p>

## Tutorial

La pestaña **Tutorial** recorre la app paso a paso: activar repeticiones, dejar la app abierta, leer el Inicio, elegir compañera, usar Mapa y recompensas, y configurar el overlay con seguridad. Incluye **Siguiente** y **Anterior**, **puntos** para saltar a un paso, **reproducción automática**, **pausa**, **parar** y un **estado de completado**. No hay vídeo: las diapositivas se pueden leer o escuchar con la voz de tu compañera.

## Cofres manuales y botón Calcular

Haz clic en el **lápiz** de *Cofres en total* (Inicio o Informe) para añadir los cofres que abriste antes de usar la app. Cada número se suma a los anteriores (uno negativo resta) y la lista muestra cada añadido con una **×** para anularlo. Marca **Abiertos esta semana** para que cuenten en las probabilidades semanales.

El **cálculo aproximado** de la pestaña Mapa (partidas, jugadores, minutos abriendo cofres y segundos por cofre) usa el botón **Calcular**: tras la corrección de v1.7 el resultado se muestra como un número entero (**400**, no *400.00*), y puedes añadirlo al total o descartarlo con el lápiz.

## Cofres del escuadrón

El interruptor de **Inicio**, **Informe** y **Overlay** añade el total del escuadrón con **datos reales por jugador** de tus repeticiones (*Cofres reales por jugador*). El desglose muestra lo que cada compañero abrió en tu partida.

> [!WARNING]
> Una repetición solo registra lo que ocurre a unos **150 m** de tu jugador. Los cofres que un compañero abre más lejos (o después de que hayas salido de la partida) no aparecen en tus repeticiones: el total real del escuadrón puede ser mayor que el mostrado.

## El informe

La pestaña **Informe** se actualiza sola tras cada partida: total, partidas, media, récord, tesoros (y *1 tesoro cada N cofres*), cofres por día, tipos de cofres y procedencia de los tesoros. Su **estilo kawaii** combina con el resto de la interfaz. Las secciones largas se pliegan al hacer clic en el título.

<p align="center"><img src="docs/report-es.png" alt="Pestaña Informe" width="820"></p>

- **Tus probabilidades** (abierta): probabilidad de que cada tesoro te haya tocado ya, con una palabra que la resume (*Poco probable*, *Probable*, *Casi seguro*…). Los tesoros **semanales** cuentan solo los cofres de la semana, con imagen y cuenta atrás; el **acceso a la tienda pirata** y los artilugios cuentan toda la búsqueda. Probabilidades publicadas por Epic Games, con **horas del tesoro** en directo.
- **Lo consiguieron en tus partidas** (experimental) y **Tu colección**, semana a semana.
- **Tesoros encontrados** y **Últimas partidas**, de 10 en 10. El mismo informe se guarda en `report.html`.

<p align="center"><img src="docs/chances-es.png" alt="Tus probabilidades" width="820"></p>

## Tesoros

- **★★ Cofre dorado (seguro).** Un cofre que da una recompensa de la búsqueda lleva el identificador del premio; la app lo lee en la repetición y lo nombra.
- **★ Cada tesoro recibido (momento exacto).** Se registra con hora y cofre de origen, y solo cuenta si el cofre es tuyo. Si el tipo no consta en la repetición aparece como *Tesoro (tipo desconocido)*.
- **Tesoros del equipo (estimación).** Se deducen de los tesoros que recibes sin abrir un cofre; se pueden mostrar marcados con el icono de equipo y nunca cuentan en tus totales.
- Un tesoro procedente de otra cosa (caja de munición…) se marca con ⚑ y **fiabilidad baja**.

Los nombres, semanas, probabilidades y horas vienen de [`content/content.json`](content/content.json), descargado de GitHub al iniciar.

## Perfiles (varias cuentas en un mismo PC)

Si hay repeticiones de varias cuentas, cada una tiene su perfil con estadísticas, **chinchetas del mapa, recompensas y ajustes** propios. La lista junto al nombre, arriba de la ventana, cambia de perfil; tras una partida en otra cuenta, la app la sigue automáticamente.

## El overlay

Solo las cifras, contorneadas como las del juego y sin fondo: colócalo bajo el minimapa.

- **En grande**: total de cofres, con punto rojo si hay partida en curso.
- **Última**, **Sesión** y **★** tesoros. La compañera puede aparecer junto a los contadores con **su imagen real recortada** (Bocchi, Ryo, Nijika, Kasane Teto, Kita o Kanon), también en el overlay de OBS; ya no se dibuja un muñeco genérico.

| Atajo | Qué hace |
|---|---|
| **Ctrl+Mayús+O** | Mostrar / ocultar el overlay, incluso en el juego. |
| **Ctrl+Mayús+L** | Bloquear / desbloquear. Bloqueado: el ratón lo atraviesa. Desbloqueado: arrastra con el botón izquierdo y oculta con el derecho. |

La pestaña **Overlay** ajusta estilo (HUD o clásico), tamaño y opacidad, y el total del escuadrón. Para OBS, la app escribe `overlay.html` con fondo transparente cada 5 segundos: *Fuentes → + → Navegador → Archivo local*, ruta que copia el botón **Copiar la ruta**, 360 × 220 (450 × 300 en estilo clásico). Puedes desactivar el overlay en pantalla y seguir emitiendo solo en OBS.

<p align="center"><img src="docs/overlay-tab-es.png" alt="Pestaña Overlay" width="820"></p>

## Ajustes

<p align="center"><img src="docs/settings-es.png" alt="Pestaña Ajustes" width="820"></p>

| Ajuste | Qué hace |
|---|---|
| Idioma | Francés, inglés o español. |
| Horas mostradas en | Hora local (por defecto) o UTC, para semanas, horas del tesoro y partidas. |
| Reloj | Como Windows (por defecto), 12 o 24 horas. |
| Minimizar al área de notificación | Sí: junto al reloj (icono del cofre, a veces tras la flecha ^). No (por defecto): en la barra de tareas. |
| Abrir con Fortnite | **Desactivado por defecto.** Solo se activa si lo confirmas explícitamente; puedes desactivarlo aquí mismo. |
| Actualizaciones | **Desactivadas en esta edición**: el actualizador no sustituye el `.exe`. |
| Carpeta de repeticiones | Cámbiala solo si la has movido. |
| Cuenta (perfil) | Aparece cuando varias cuentas han grabado repeticiones en este PC. |

## Ayuda, datos y desinstalación

**Ayuda** muestra cómo funciona la app, abre la carpeta de datos y el registro de errores, enlaza con GitHub para informar de problemas y ofrece un botón **Desinstalar** claro: cierra la app, borra `OpenChestForToken By denisaurio.exe` y te deja elegir entre **conservar historial y ajustes** o **borrarlo todo**.

Todo se guarda en la carpeta de datos (ruta heredada `%APPDATA%\ChestCounter`, conservada por compatibilidad; **Ayuda → Abrir la carpeta de datos**):

| Archivo | Contenido |
|---|---|
| `data.json` | Todo tu historial. **Haz una copia** si cambias de PC. |
| `config.json` | Ajustes, perfil, posición del overlay, chinchetas y recompensas. |
| `report.html` | Informe para abrir en un navegador. |
| `overlay.html` | Overlay transparente para OBS. |
| `matches.csv` | Una línea por partida, para Excel o Google Sheets. |
| `content.json`, `images\` | Datos de la búsqueda y tesoros descargados de GitHub. |
| `webview\` | Datos del motor de visualización de la ventana. |
| `errors.log` | Repeticiones ilegibles, para adjuntar a un informe de error. |

Para empezar de cero, borra la carpeta (o conserva `data.json`). Si venías de ChestTracker, tu carpeta `%APPDATA%\ChestTracker` se recupera automáticamente.

## Preguntas frecuentes

**No se cuenta nada.** Comprueba que las repeticiones están activadas y que la app está abierta al terminar la partida. Arriba se indica si falta la carpeta de repeticiones y el Inicio explica por qué se ignoró una partida.

**¿Se cuentan las cajas de munición?** No. Las cajas de munición, comida y cañones de botín no cuentan; los cofres que destruyes sí. Un cofre rellenado y vuelto a abrir cuenta de nuevo; pasar cerca de uno ya abierto no lo cuenta dos veces.

**¿Qué modos se cuentan?** Solo **Battle Royale en el mapa de la temporada** (construcción, cero construcción, solo a escuadrones). No: clasificatoria, OG, Reload, Blitz, modos temporales, Creativo/UEFN, LEGO, Festival ni partidas privadas.

**¿Una partida con ⚠?** Fortnite no grabó lo que destruyó tu vehículo: desactiva *Grabar repeticiones de alta calidad* y reinicia el juego. Una repetición incompleta (Fortnite se cerró) no se puede contar.

**«No se puede leer esta repetición».** Una actualización de Fortnite puede cambiar el formato. Las partidas ya contadas se conservan; [abre una issue](../../issues) con `errors.log` (**Ayuda → Abrir el registro de errores**).

**¿Hay voces de Fish Audio incluidas?** Sí: seis clips MP3, uno por compañera, generados con fish.audio y dentro del `.exe`. No hace falta clave de API ni conexión; si el clip no se reproduce, se usa la voz de Windows.

**No puedo borrar el `.exe` («está abierto en otro programa»).** Si confirmaste **Abrir con Fortnite**, un proceso invisible sigue usándolo: desactiva la opción o usa **Ayuda → Desinstalar** y elige conservar datos o borrarlos todos.

**¿Dónde está la ventana?** Con *Minimizar al área de notificación* está junto al reloj; un clic la abre. Abrir de nuevo el `.exe` también la trae al frente.

**La ventana se queda en blanco.** Usa Microsoft Edge WebView2 (incluido en Windows 11); instálalo desde [Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/) si falta. Solo puede haber una instancia: abrir el `.exe` de nuevo enfoca la ventana existente.

**¿Se cuenta dos veces una partida?** No, aunque renombres o guardes la repetición.

## Opciones de línea de comandos

```
OpenChestForToken By denisaurio.exe --lang <fr|en|es>   cambiar el idioma
OpenChestForToken By denisaurio.exe --demos <carpeta>   otra carpeta de repeticiones
OpenChestForToken By denisaurio.exe --data <carpeta>    otra carpeta de datos
OpenChestForToken By denisaurio.exe --once              analizar las repeticiones terminadas y salir
OpenChestForToken By denisaurio.exe --reset-config      olvidar los ajustes (historial conservado)
OpenChestForToken By denisaurio.exe --overlay-preview <archivo.png>   guardar vistas previas del overlay y salir
```

## Compilarlo uno mismo

Instala el [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) (Windows x64) y haz doble clic en **`build.bat`**: se genera un único ejecutable, `OpenChestForToken By denisaurio.exe`, en `dist\`. Todos los recursos van dentro del archivo. El flujo de GitHub Actions compila el ejecutable en cada push y lo adjunta a una release etiquetada `v*`, usando el texto de [`RELEASE_NOTES.md`](RELEASE_NOTES.md).

## Licencia y créditos

[MIT](LICENSE). La lectura de repeticiones se basa en [FortniteReplayDecompressor](https://github.com/Shiqan/FortniteReplayDecompressor) de Shiqan (MIT), ligeramente modificado: ver [`lib/PATCHES.md`](lib/PATCHES.md). La ventana usa [Microsoft Edge WebView2](https://developer.microsoft.com/microsoft-edge/webview2/). Los títulos usan la fuente [Pirata One](https://fonts.google.com/specimen/Pirata+One) (SIL Open Font License, incluida entre los recursos). Imágenes y horarios de los tesoros: [fortnite.bot](https://fortnite.bot). Puntos de interés del mapa: [Fortnite.GG](https://fortnite.gg). Gracias a [koiseka](https://github.com/koiseka) por sus correcciones del recuento ([#6](../../pull/6)).

Este proyecto no está afiliado, respaldado ni patrocinado por Epic Games. Fortnite es una marca registrada de Epic Games, Inc.
