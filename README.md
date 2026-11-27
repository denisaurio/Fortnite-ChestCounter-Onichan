> 🌸 **OpenChestForToken — Onichan Edition v1.7.0** — real Battle Royale map with editable pins, six kawaii companions, reward cards, a complete tutorial and a themed overlay.
> [**Download the .exe**](https://github.com/denisaurio/Fortnite-ChestCounter-Onichan/releases/latest) · [What's new](README.onichan.md) · [Release notes](RELEASE_NOTES.md)
> Based on [LED-N/Fortnite-ChestCounter](https://github.com/LED-N/Fortnite-ChestCounter) v1.5.1 (MIT), adapted by the [denisaurio/Fortnite-ChestCounter-Onichan](https://github.com/denisaurio/Fortnite-ChestCounter-Onichan) fork. [Español (full guide)](README.es.md) · [Français](README.fr.md)

<div align="center">

**English** · [Français](README.fr.md) · [Español](README.es.md)

<img src="docs/icon.png" alt="" width="88">

# OpenChestForToken

[![version](https://img.shields.io/github/v/release/denisaurio/Fortnite-ChestCounter-Onichan?style=flat-square&label=version&color=e8b04b)](../../releases/latest) [![downloads](https://img.shields.io/github/downloads/denisaurio/Fortnite-ChestCounter-Onichan/total?style=flat-square&label=downloads&color=e8b04b)](../../releases) ![Windows 10 | 11](https://img.shields.io/badge/Windows-10%20%7C%2011-3a7bd5?style=flat-square) [![license](https://img.shields.io/github/license/denisaurio/Fortnite-ChestCounter-Onichan?style=flat-square&label=license&color=555)](LICENSE)

**Counts every chest you open in Fortnite, match after match, with a kawaii interface and an overlay that blends into the game.**

<img src="docs/overlay-en.png" alt="Overlay between two matches" height="150">&nbsp;&nbsp;&nbsp;&nbsp;<img src="docs/overlay-match-en.png" alt="Overlay during a match" height="150">

[**⬇ Download `OpenChestForToken By denisaurio.exe`**](../../releases/latest) · Windows 10 / 11 · free · one file, no install

</div>

---

OpenChestForToken reads the replays Fortnite saves after each match and keeps a running count of your opened chests and treasure hunt rewards. A transparent overlay shows the figures over the game; the window keeps your history, odds and collection. The **Mapa** tab shows the real Battle Royale map for planning drops and routes.

> It counts the chests **you opened**. The map and its pins are a visual aid, not a chest detector.

See the [Spanish README](README.es.md) for the full, detailed guide.

## Getting started

1. Download **`OpenChestForToken By denisaurio.exe`** from the [latest release](../../releases/latest). That single file is all you need; all art is embedded, no extra assets.
2. Enable replays in Fortnite: *Settings → Game → Replays → Record Replays: **On***.
3. Run the exe. Windows may show *"Windows protected your PC"* (unsigned): *More info → Run anyway*.
4. The welcome card sets the basics; replays already on your PC are counted right away. Chests are added **a few seconds after each match** (Fortnite writes the key only at the end).
5. Keep the app open while playing; you can minimize it. Use **Windowed Fullscreen** in Fortnite to see the overlay over the game.

> **Safety:** replays are read-only from `%LOCALAPPDATA%\FortniteGame\Saved\Demos`; no game changes, no memory access, no login, no telemetry. The window is served only to `127.0.0.1`. Updates are disabled in this edition, so the exe is never replaced automatically.

## The eight tabs

| Tab | What it contains |
|---|---|
| **Inicio** (Home) | Total, session, last match, treasures, overlay buttons, activity log and the cut-out avatar (no colored square backdrop). |
| **Informe** (Report) | Full statistics in the new kawaii style, odds, collection and squad breakdown. |
| **Mapa** (Map) | Real Fortnite Battle Royale map, POI pins, drop assistant, route, quick estimate and rewards. |
| **Compañeras** (Companions) | Six companions, square cutout art, voice parameters and overlay preview. |
| **Tutorial** | Step-by-step guide with next/previous, dots, auto-play, pause, stop and completion state. |
| **Overlay** | In-game overlay and transparent OBS page. |
| **Ajustes** (Settings) | Language, times, notification area, startup, replays folder, profile. |
| **Ayuda** (Help) | How it works, data folder, error log, issue link and a clear **Uninstall** button. |

## Map, companions, rewards and tutorial

- **Mapa:** a real Battle Royale map image. Pins are based on **Fortnite.GG** POI data; you can **drag** them, **rename** them, **add** and **delete** them, and **save** the result in your profile. The drop assistant and suggested route remain available. Pins only help you plan; counting still comes from replays.
- **Companions:** **Bocchi, Ryo, Nijika, Kasane Teto, Kita Ikuyo and Kanon Shibuya**, with new square cutout art, distinct voice parameters (pitch, rate, volume) and **one embedded fish.audio MP3 each**. Three clips come from synthetic samples cloned in Fish Audio; the other three use public library voices. No recordings of the original characters are included, no API key or connection is needed, and Windows TTS is the fallback.
- **Rewards:** local images matched by reward title/ID, covering **weeks 1–4** with **Week 5 placeholders**. Tick *Have/Want* to organize the collection; saved in your profile.
- **Tutorial:** step-by-step slides with **Next/Previous**, **dots** to jump between steps, **auto-play**, **pause**, **stop** and a **completion** state. No video file needed.

## Numbers, squad and report

- The pencil of *Chests in total* adds chests opened before using the app; each number is added to previous ones and can be undone with **×**. The quick **Calcular** button now works reliably and shows **integers** (400, not 400.00).
- Squad totals use **real per-player replay data** (*Cofres reales por jugador*). Caveat: a replay records only what happens within about **150 m** of your player, so distant teammates' chests are missing and the real squad total can be higher.
- **Informe** updates after each match: total, matches, average, best match, treasures, chests per day, chest types, odds (weekly and season treasures, Treasure Hours) and collection. Its styling now matches the rest of the kawaii UI.

## Overlay and settings

The overlay shows total (with a red dot during a match), last match, session and treasures; the companion can appear next to the counters. **Ctrl+Shift+O** shows/hides it; **Ctrl+Shift+L** locks/unlocks it (use Windowed Fullscreen in Fortnite). The **Overlay** tab sets style, size and opacity, and writes an OBS page (`overlay.html`, transparent, every 5 s) whose path the *Copy path* button copies.

**Ajustes:** language, local/UTC times, 12/24-hour clock, notification area, replays folder and profile. **Open with Fortnite stays off until you explicitly confirm it.** **Updates are disabled** in this custom edition.

**Ayuda:** data folder, error log, issue link and **Uninstall**: it closes the app, deletes `OpenChestForToken By denisaurio.exe`, and lets you keep your history and settings or delete everything.

Data lives in the legacy folder `%APPDATA%\ChestCounter` (kept for compatibility; open it from **Ayuda**) with `data.json`, `config.json`, `report.html`, `overlay.html`, `matches.csv`, `content.json`, `images\`, `webview\` and `errors.log`.

## FAQ

- **Nothing counted?** Enable replays and keep the app open at match end. The activity log explains skipped matches (only season Battle Royale counts; ranked, Creative, LEGO, etc. do not).
- **Ammo boxes?** Not counted. Destroyed chests are; refilled chests you reopen count again.
- **⚠ in a match?** Fortnite missed vehicle destruction in that replay; turn off high-quality replays and restart the game. Incomplete replays cannot be counted.
- **Fish Audio?** Optional: bring your own API key; otherwise Windows speech synthesis is used.
- **Can't delete the exe?** If you confirmed *Open with Fortnite*, turn it off in **Ajustes** or use **Ayuda → Uninstall**.
- **Blank window?** Install [WebView2](https://developer.microsoft.com/microsoft-edge/webview2/) if missing. Only one instance runs at a time.

## Command line and build

```
OpenChestForToken By denisaurio.exe --lang <fr|en|es>   change language
OpenChestForToken By denisaurio.exe --demos <folder>    alternate replays folder
OpenChestForToken By denisaurio.exe --data <folder>     alternate data folder
OpenChestForToken By denisaurio.exe --once              analyze finished replays, then quit
OpenChestForToken By denisaurio.exe --reset-config      forget settings (history kept)
OpenChestForToken By denisaurio.exe --overlay-preview <file.png>   save overlay previews, then quit
```

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (Windows x64) and double-click **`build.bat`** to produce the single-file `OpenChestForToken By denisaurio.exe` in `dist\`. GitHub Actions builds on every push and attaches the exe to `v*` releases with the text of [`RELEASE_NOTES.md`](RELEASE_NOTES.md).

## License and credits

[MIT](LICENSE). Replay reading is based on [FortniteReplayDecompressor](https://github.com/Shiqan/FortniteReplayDecompressor) by Shiqan (MIT), slightly modified: see [`lib/PATCHES.md`](lib/PATCHES.md). The window uses [Microsoft Edge WebView2](https://developer.microsoft.com/microsoft-edge/webview2/). Headings use the [Pirata One](https://fonts.google.com/specimen/Pirata+One) font (SIL Open Font License, included among the resources). Treasure pictures and schedule: [fortnite.bot](https://fortnite.bot). Map POI data: [Fortnite.GG](https://fortnite.gg). Thanks to [koiseka](https://github.com/koiseka) for counting fixes ([#6](../../pull/6)).

This project is not affiliated with, endorsed or sponsored by Epic Games. Fortnite is a trademark of Epic Games, Inc.
