# Windows Klassik-Themencenter (Windows Classic Theme Center)

<p align="center">
  <a href="../README.md">English</a> |
  <a href="README.zh-CN.md">简体中文</a> |
  <a href="README.zh-TW.md">繁體中文</a> |
  <a href="README.ja-JP.md">日本語</a> |
  <a href="README.ko-KR.md">한국어</a> |
  <b>Deutsch</b> |
  <a href="README.fr-FR.md">Français</a> |
  <a href="README.es-ES.md">Español</a> |
  <a href="README.ru-RU.md">Русский</a> |
  <a href="README.pt-BR.md">Português</a>
</p>

Ein All-in-One-Themencenter ohne Vorab-Abhängigkeiten für **Windows 10 / Windows 11 (x64)** — stellt **15 originalgetreue klassische Windows-Themen** (von Windows 95 bis Windows 8.1) 1:1 wieder her, inklusive **automatischer 10-Sprachen-Erkennung**, Ein-Klick-Laufzeit- & DWM-Symbol-Einrichtung, **portabler `.exe`- & Standard-`.msi`-Installer** sowie **automatischer CI/CD-Aktualisierung** bei neuen Upstream-Plugin-Releases.

- **Autor**: KKpoler ([@nomooner](https://github.com/nomooner))
- **Downloads**: [GitHub Releases](https://github.com/nomooner/Windows-Classic-Theme-Center/releases)

---

## 🖼️ Screenshots & Themenvorschau

### 1. Programmoberfläche & Mehrsprachige Anpassung
![UI Overview](screenshots/app_overview.jpg)

### 2. Klassische Startmenü- & Taskleisten-Beispiele

| **Windows Vista Aero** | **Windows 7 Aero** | **Windows Vista Basic** |
| :---: | :---: | :---: |
| ![Windows Vista Aero](screenshots/theme_vista_aero.jpg) | ![Windows 7 Aero](screenshots/theme_win7_aero.jpg) | ![Windows Vista Basic](screenshots/theme_vista_basic.jpg) |
| **Windows Longhorn 4074** | **Windows 8.1 Metro** | **Windows XP Luna Blue** |
| ![Windows Longhorn 4074](screenshots/theme_longhorn_4074.jpg) | ![Windows 8.1 Metro](screenshots/theme_win81_metro.jpg) | ![Windows XP Luna Blue](screenshots/theme_winxp_luna.jpg) |
| **Windows XP Olive Green** | **Windows XP Metallic Silver** | **Windows XP Royale** |
| ![Windows XP Olive Green](screenshots/theme_winxp_olive.jpg) | ![Windows XP Metallic Silver](screenshots/theme_winxp_silver.jpg) | ![Windows XP Royale](screenshots/theme_winxp_royale.jpg) |
| **Windows XP Zune / Noir** | **Windows Server 2003 Silver** | **Windows 2000 Professional** |
| ![Windows XP Zune / Noir](screenshots/theme_winxp_zune.jpg) | ![Windows Server 2003 Silver](screenshots/theme_win2003_silver.jpg) | ![Windows 2000 Professional](screenshots/theme_win2000_pro.jpg) |
| **Windows Me (Millennium)** | **Windows 98 Classic** | **Windows 95 Classic** |
| ![Windows Me](screenshots/theme_winme_classic.jpg) | ![Windows 98 Classic](screenshots/theme_win98_classic.jpg) | ![Windows 95 Classic](screenshots/theme_win95_classic.jpg) |

---

## 📦 Download-Pakete (Portabel `.exe` & Standard-Installer `.msi`)

| Pakettyp | Dateiname in Releases | Beschreibung |
| :--- | :--- | :--- |
| **Vollversion Portabel (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | Portables Einzeldatei-Programm mit allen 15 Themen, 3 Kern-Engines, 10 Sprachen & **26 neu gerenderten 2K/4K-Hintergründen**. |
| **Lite-Version Portabel (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | Kompakte Version (~16 MB) ohne Hintergrundbilder — behält Ihr aktuelles Hintergrundbild bei. |
| **Vollversion Installer (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | Standard-Windows-Installer (Startmenü-/Desktop-Verknüpfungen, nahtloses Upgrade & saubere Deinstallation). |
| **Lite-Version Installer (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | Standard-Windows-Installer (`.msi`) — Lite-Edition ohne Hintergrundbilder. |

---

## ✨ Hauptfunktionen

1. **15 detailgetreue Windows-Themen (1:1)**: `Vista Aero`, `Win7 Aero`, `Vista Basic`, `Longhorn 4074`, `Win8.1 Metro`, `WinXP (Blau / Olivgrün / Silber / Royale / Zune)`, `Server 2003 Silber`, `Win2000`, `WinMe`, `Win98`, `Win95`.
2. **Unabhängiger Taskleistenstil & Skalierung**: Nur Symbole / Kompakt / Klassisch breit, `120% (2K-Standard)`, Multi-Monitor-Synchronisierung und Ein-Klick-Wiederherstellung des nativen Desktops (Autostart standardmäßig deaktiviert).
3. **10-Sprachen-Automatik mit Englisch-Fallback**: Erkennt automatisch die Windows-Anzeigesprache; fehlt für ein Plugin eine lokale Übersetzung, fällt es sauber auf Englisch zurück.
4. **Automatische Upstream-Anpassung & Release-Pipeline**: GitHub Actions überwacht täglich neue Versionen von `RetroBar`, `Open-Shell` und `DWMBlurGlass`, integriert diese unter Beibehaltung aller benutzerdefinierten Themen und veröffentlicht automatisch neue `.exe`- und `.msi`-Releases.

---

## ⚙️ Funktionsweise (Invasionsfreie 4-Schichten-Architektur)

Im Gegensatz zu tief eingreifenden Transformationspaketen **verändert diese Software keinerlei Windows-Systemdateien (kein DLL-Patching, kein `uxtheme.dll`-Hack)**. Stattdessen orchestriert ein abhängigkeitsfreier Host alle User-Mode-Komponenten atomar:

```mermaid
flowchart TD
    Host["Windows Classic Theme Center (.NET 4.8 Host ohne Abhängigkeiten)"]
    Lang["Win32 UI-Spracherkennung (10 Sprachen + Englisch-Fallback)"]
    Env["Bereitstellungs-Engine (Offline-Paket / winget-Runtimes / DWM-Symbole)"]
    RB["1. Taskleisten-Schicht: RetroBar + Dynamischer XAML-Compiler"]
    OS["2. Startmenü-Schicht: Open-Shell Registry & SkinOptions-Injektion"]
    DWM["3. Aero-Glass-Schicht: DWMBlurGlass In-Memory-Titelleisten-Hook"]
    WP["4. Desktop-Schicht: 2K/4K HD-Hintergründe & High-DPI-Skalierung"]

    Host --> Lang
    Host --> Env
    Host --> RB
    Host --> OS
    Host --> DWM
    Host --> WP
```

1. **Abhängigkeitsfreier Host & Berechtigungstrennung**: Auf Basis des in Windows 10/11 vorinstallierten `.NET Framework 4.8` startet die Oberfläche sofort auf jedem neuen PC. Standarddateien werden nach `%LOCALAPPDATA%` entpackt, während `DWMBlurGlass` automatisch nach `%ProgramData%\DWMBlurGlass` (außerhalb des Benutzerordners) installiert wird, um DWM-Isolationsfehler zuverlässig zu verhindern.
2. **Dynamischer XAML-Taskleisten-Compiler (`RetroBar`)**: Nutzt die offizielle `SHAppBarMessage`-Schnittstelle ohne Eingriff in `explorer.exe` und erzeugt über einen integrierten **dynamischen XAML-Compiler** live abgeleitete Layouts (Nur Symbole / Kompakt / Klassisch breit, `120%` 2K-Skalierung) inklusive eigener Erweiterungsthemen (`Windows Server 2003 Silver`, `Windows 8 Metro`, `Windows 7 Aero`, `Windows 95`).
3. **Atomare Startmenü- & SkinOptions-Steuerung (`Open-Shell`)**: Blendet die separate Open-Shell-Schaltfläche aus (`EnableStartButton=0`), sodass der authentische RetroBar-Startknopf das Menü direkt öffnet, und schreibt die exakte Epochen-Topologie (`Classic1` / `Classic2` / `Win7`) samt kalibrierter `SkinOptions`-Bitmasken in die Registry.
4. **Bedarfsgesteuerte DWM-Aero-Glass-Synthese (`DWMBlurGlass`)**: Lädt für Glas-Epochen (`Vista`, `Win7`, `Longhorn`) passende Microsoft-PDB-Symbole für Gaußsche Unschärfe, Glasreflexionen und leuchtende Titelleistenschaltflächen im Speicher und deaktiviert den Hook automatisch bei klassischen Nicht-Glas-Themen (`XP`, `2000`, `98`).

---

## 🚀 Technische Vorteile im Vergleich

| Kriterium | **Windows Classic Theme Center** | Tiefe Transformationspakete (z. B. `Revert8Plus`) | Manuelle Einzelinstallation (3 Tools) |
| :--- | :--- | :--- | :--- |
| **Systemsicherheit & Windows-Update-Stabilität** | **100 % ohne Systemdatei-Änderungen**; immun gegen Bluescreens/Blackscreens nach Win11 24H2/25H2-Updates | Patcht System-DLLs & Rechte; hohes Crash-Risiko bei Windows-Updates | Sicher, aber häufige DWM-Pfad- und Berechtigungsfehler |
| **Wiederherstellung des Original-Desktops** | **Verlustfreie 1-Sekunden-Wiederherstellung** per Klick | Aufwendige Deinstallation, oft verbleibende Registry-/Icon-Reste | Prozesse und Einstellungen müssen einzeln zurückgesetzt werden |
| **Epochen-Abdeckung & Konsistenz** | **15 Epochen (Win95 → Win8.1)** mit atomarer Synchronisierung von Taskleiste, Menü, Glas, DPI & HD-Wallpaper | Meist auf ein einziges Zielsystem (z. B. nur Win7) festgelegt | Häufige Abweichungen zwischen Taskleiste, Startkugel und Menü-Skin |
| **Out-of-the-Box, RAM & Wartung** | Sofortstart per `.exe`/`.msi`, `winget`-Setup, 10 Sprachen, **0 MB Hintergrund-RAM** nach dem Schließen, tägliche GitHub-Actions-CI/CD | Strenge Build-Abhängigkeiten & Hintergrunddienste | Manuelle Pflege von Runtimes, PDB-Symbolen und 3 Sprachpaketen |

---

## 🎨 Hinweis zu neu gerenderten Hintergrundbildern & Urheberrecht

Alle in der **Vollversion** enthaltenen klassischen Hintergrundbilder sind für moderne hochauflösende 2K/4K-Bildschirme **neu gezeichnete und neu gerenderte HD-Grafiken**. Die ursprünglichen Bildkonzepte sowie sämtliche Betriebssystem-Marken- und Urheberrechte liegen bei **Microsoft Corporation** und dienen ausschließlich nichtkommerziellen Nostalgie- und Bildungszwecken.

---

## 🙏 Open-Source-Quellen & Danksagung

| Komponente | Autor | Lizenz | Offizielles Repository |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
