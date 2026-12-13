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

| **Windows Vista Aero** *(Aurora 2K + Aero-Glaskugel & Menü)* | **Windows 7 Aero** *(Harmony 2K + 2-zeilige Uhr & Aero Peek)* |
| :---: | :---: |
| ![Windows Vista Aero](screenshots/theme_vista_aero.jpg) | ![Windows 7 Aero](screenshots/theme_win7_aero.jpg) |
| **Windows XP Luna Blau** *(Bliss 2K + Grüner Startknopf)* | **Windows Server 2003 Silber** *(Gebürstetes Titansilber)* |
| ![Windows XP Luna Blue](screenshots/theme_winxp_luna.jpg) | ![Windows Server 2003 Silver](screenshots/theme_win2003_silver.jpg) |

<p align="center">
  <b>Windows 98 Klassisch</b> <i>(3D-Schnellstartleiste & einspaltiges klassisches Startmenü)</i><br/>
  <img src="screenshots/theme_win98_classic.jpg" width="82%" alt="Windows 98 Classic"/>
</p>

---

## 📦 Download-Pakete (Portabel `.exe` & Standard-Installer `.msi`)

| Pakettyp | Dateiname in Releases | Beschreibung |
| :--- | :--- | :--- |
| **Vollversion Portabel (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | Portables Einzeldatei-Programm mit allen 15 Themen, 3 Kern-Engines, 10 Sprachen & **38 neu gerenderten 2K/4K-Hintergründen**. |
| **Lite-Version Portabel (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | Kompakte Version (~20 MB) ohne Hintergrundbilder — behält Ihr aktuelles Hintergrundbild bei. |
| **Vollversion Installer (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | Standard-Windows-Installer (Startmenü-/Desktop-Verknüpfungen, nahtloses Upgrade & saubere Deinstallation). |
| **Lite-Version Installer (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | Standard-Windows-Installer (`.msi`) — Lite-Edition ohne Hintergrundbilder. |

---

## ✨ Hauptfunktionen

1. **15 detailgetreue Windows-Themen (1:1)**: `Vista Aero`, `Win7 Aero`, `Vista Basic`, `Longhorn 4074`, `Win8.1 Metro`, `WinXP (Blau / Olivgrün / Silber / Royale / Zune)`, `Server 2003 Silber`, `Win2000`, `WinMe`, `Win98`, `Win95`.
2. **Unabhängiger Taskleistenstil & Skalierung**: Nur Symbole / Kompakt / Klassisch breit, `120% (2K-Standard)`, Multi-Monitor-Synchronisierung und Ein-Klick-Wiederherstellung des nativen Desktops (Autostart standardmäßig deaktiviert).
3. **10-Sprachen-Automatik mit Englisch-Fallback**: Erkennt automatisch die Windows-Anzeigesprache; fehlt für ein Plugin eine lokale Übersetzung, fällt es sauber auf Englisch zurück.
4. **Automatische Upstream-Anpassung & Release-Pipeline**: GitHub Actions überwacht täglich neue Versionen von `RetroBar`, `Open-Shell` und `DWMBlurGlass`, integriert diese unter Beibehaltung aller benutzerdefinierten Themen und veröffentlicht automatisch neue `.exe`- und `.msi`-Releases.

---

## 🎨 Hinweis zu neu gerenderten Hintergrundbildern & Urheberrecht

Alle in der **Vollversion** enthaltenen klassischen Hintergrundbilder sind für moderne hochauflösende 2K/4K-Bildschirme **neu gezeichnete und neu gerenderte HD-Grafiken**. Die ursprünglichen Bildkonzepte sowie sämtliche Betriebssystem-Marken- und Urheberrechte liegen bei den jeweiligen Rechteinhabern (**Microsoft**, **Apple**, **Canonical** usw.) und dienen ausschließlich nichtkommerziellen Nostalgie- und Bildungszwecken.

---

## 🙏 Open-Source-Quellen & Danksagung

| Komponente | Autor | Lizenz | Offizielles Repository |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
