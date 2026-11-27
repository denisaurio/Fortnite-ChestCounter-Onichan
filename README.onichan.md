# Fortnite Chest Counter — Edición Onichan 🌸

[⬇ Descargar `ChestCounter.exe`](https://github.com/denisaurio/Fortnite-ChestCounter-Onichan/releases/latest) · Windows 10/11 · un solo archivo · sin instalación

Esta es una edición personalizada construida sobre la versión **v1.5.1** de [LED-N/Fortnite-ChestCounter](https://github.com/LED-N/Fortnite-ChestCounter) (licencia MIT, conservada en [`LICENSE`](LICENSE)).

## Qué añade esta edición

- **Seis compañeras anime** con imagen y voz distinta: Bocchi, Ryo, Nijika, Kasane Teto, Kita Ikuyo y Kanon Shibuya. Las voces se generan con el TTS de Windows (`pitch`, `rate` y `volume` propios); no se incluyen grabaciones de las personajes originales.
- **Interfaz kawaii/onichan**: paleta rosa, tarjetas redondeadas, destellos, corazones y avatares animados. El logo de la app es `Apertura del cofre dorado anime.png`.
- **Mapa esquemático editable**: zonas, cofres y bóvedas ajustables,selector de espíritu y ruta sugerida. No es una copia del mapa oficial.
- **Estimador rápido**: 350 partidas, squad de 4, 20 cofres/minuto y 8 minutos por partida (todo editable). El resultado se puede sumar al contador con la entrada manual.
- **Recompensas**: checklist «tengo / quiero» para organizar la colección.
- **Tutorial animado** con diapositivas, sin vídeo MP4.
- **Overlay** transparente con tema, retrato y pulso al abrir cofres; compatible con OBS.
- **Arranque seguro**: el auto-arranque con Fortnite permanece desactivado hasta que lo confirmes explícitamente.
- **Updater desactivado**: el `.exe` personalizado nunca es reemplazado por una versión automática.

Las imágenes son las que aportó el autor del fork. Antes de redistribuirlas públicamente, asegúrate de tener derecho a usarlas; el código y las frases son originales o derivados del proyecto MIT citado arriba.

## Uso

1. Descarga `ChestCounter.exe` desde la [última release](https://github.com/denisaurio/Fortnite-ChestCounter-Onichan/releases/latest).
2. Activa los replays en Fortnite: *Ajustes → Juego → Replays → Grabar replays: Activado*.
3. Ejecuta el `.exe`. Windows puede mostrar *«Windows protegió tu PC»* por no estar firmado: *Más información → Ejecutar de todos modos*.
4. En la pestaña **Compañeras** elige tema, animación y voz. En **Mapa**, **Recompensas** y **Tutorial** están las novedades.

## Compilar

```powershell
dotnet publish src\ChestCounter\ChestCounter.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -o dist
```

Las imágenes están incrustadas en el ejecutable y se sirven desde el servidor local (`/asset/...`), así que no hay archivos extra junto al `.exe`.

## Créditos

- Código base: LED-N, [Fortnite ChestCounter](https://github.com/LED-N/Fortnite-ChestCounter), MIT.
- Logo e ilustraciones: aportadas por el autor de este fork.
- Los nombres y personajes anime pertenecen a sus respectivos titulares; esta edición es un proyecto personal y no está afiliada a ellos.
