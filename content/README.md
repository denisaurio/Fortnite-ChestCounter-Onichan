# content.json

Datos de la búsqueda del tesoro que el contador no puede leer de las repeticiones: semanas y premios, probabilidades,
horas del tesoro y mensajes que se muestran a todos los jugadores. OpenChestForToken descarga este archivo de la rama
`main` al iniciar y después cada 2 horas, para que un cambio llegue a todos los jugadores sin publicar una versión nueva.

Una copia está incluida en el ejecutable (se usa si no se puede acceder a GitHub) y la última copia descargada se guarda en
`%APPDATA%\ChestCounter\content.json`.

## Antes de subir un cambio

1. **Aumenta `revision` en 1.** El contador de un jugador solo acepta un archivo cuya revisión sea mayor que la que ya tiene.
2. **Comprueba el archivo.** La validación es estricta: si algo está mal (fecha inválida, valor de campo desconocido, texto
   que falta), se ignora el archivo completo y se sigue usando el anterior. Para probarlo en local, ejecuta el contador con
   una carpeta de datos de prueba y `CHESTCOUNTER_CONTENT_URL` apuntando al archivo (cualquier URL que lo sirva, por
   ejemplo `python -m http.server`).
3. Las fechas van en UTC (`2026-11-15T14:00:00Z`).

## Avisos (mensajes encima de la ventana)

Un aviso se muestra encima de todas las pestañas de la ventana y de `report.html`, entre `from` y `to`.

```json
"notices": [
  {
    "id": "replays-fortnite-1115",
    "level": "warning",
    "from": "2026-11-15T09:00:00Z",
    "to": "2026-11-22T00:00:00Z",
    "maxVersion": "1.5.0",
    "title": {
      "fr": "Coffres non comptés depuis la mise à jour Fortnite de ce matin",
      "en": "Chests not counted since this morning's Fortnite update",
      "es": "Cofres no contados desde la actualización de Fortnite de esta mañana"
    },
    "text": {
      "fr": "Tes parties sont gardées et seront comptées dès la version 1.5.1, en préparation.",
      "en": "Your matches are kept and will be counted as soon as version 1.5.1, in progress.",
      "es": "Tus partidas se conservan y se contarán desde la versión 1.5.1, en preparación."
    },
    "link": "https://github.com/LED-N/Fortnite-ChestCounter/issues"
  }
]
```

| Campo | Obligatorio | Significado |
|---|---|---|
| `id` | sí | Letras minúsculas, dígitos y `-` (máx. 40). Debe ser único: un aviso cerrado se recuerda por su id. |
| `level` | sí | `warning` (rojo, no se puede cerrar: para un problema) o `info` (dorado, el jugador puede cerrarlo). |
| `from`, `to` | sí | Cuándo se muestra. |
| `text` | sí | `fr`, `en`, `es` (máx. 600 caracteres cada uno). Si falta un idioma se usa el inglés. |
| `title` | no | Primera línea en negrita, `fr` / `en` / `es` (máx. 100 caracteres). |
| `link` | no | Una página `https://` que abre el botón **Más información** (issue, release...). |
| `minVersion`, `maxVersion` | no | Solo ven el aviso las versiones de este rango. Un problema corregido en 1.5.1: `"maxVersion": "1.5.0"`. |

Se leen como máximo 10 avisos. Elimina los antiguos cuando pase su fecha `to`.

## Las otras partes

- `weeks[].prizes[]`: `id` (único), `kind` (`outfit`, `pickaxe`, `car`, `jam`, `loading`), `name`, `image` (URL; el
  contador descarga primero `assets/treasures/<nombre de archivo>` de este repositorio), `prizeIds` (los identificadores
  que lleva el cofre dorado, p. ej. `DelilahPrize:dpid_item14`; mientras se desconoce se muestra como
  «Recompensa de cofre dorado (dpid_itemN)»).
- `treasureHours[]`: `start`, `end` (máx. 24 h), `boosts` (tipo → multiplicador, de 1 a 100), `confirmed` (false muestra
  «previsto, aún no anunciado»).
- `odds[]`: `kind`, `oneIn` (1 de N por cofre), `weekly`.
- `sources` (opcional): `odds` (dónde publicó Epic Games las probabilidades), `treasureHours` (de dónde salen los horarios
  de las horas del tesoro). Enlaces https, mostrados bajo **Tus probabilidades** en el informe.
