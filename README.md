# Windows Classic Theme Center

<p align="center">
  <b>English</b> |
  <a href="docs/README.zh-CN.md">简体中文</a> |
  <a href="docs/README.zh-TW.md">繁體中文</a> |
  <a href="docs/README.ja-JP.md">日本語</a> |
  <a href="docs/README.ko-KR.md">한국어</a> |
  <a href="docs/README.de-DE.md">Deutsch</a> |
  <a href="docs/README.fr-FR.md">Français</a> |
  <a href="docs/README.es-ES.md">Español</a> |
  <a href="docs/README.ru-RU.md">Русский</a> |
  <a href="docs/README.pt-BR.md">Português</a>
</p>

An all-in-one, zero-dependency **Windows 10 / Windows 11 (x64)** classic desktop & Aero Glass theme center — restoring **15 authentic 1:1 classic Windows themes** (from Windows 95 to Windows 8.1) with automatic **10-language localization**, cross-PC one-click runtime & DWM symbol setup, **portable `.exe` & standard `.msi` installers**, and **automated CI/CD synchronization** with upstream plugin releases.

- **Author**: KKpoler ([@nomooner](https://github.com/nomooner))
- **Downloads**: [GitHub Releases](https://github.com/nomooner/Windows-Classic-Theme-Center/releases)

---

## 🖼️ Screenshots & Theme Previews

### 1. Application UI & 10-Language Auto-Adaptation
![Application UI Overview](docs/screenshots/app_overview.jpg)

### 2. Classic Start Menu & Taskbar Showcases

| **Windows Vista Aero** *(Aurora 2K + Aero Glass Orb & Menu)* | **Windows 7 Aero** *(Harmony 2K + Superbar 2-Line Clock & Peek)* |
| :---: | :---: |
| ![Windows Vista Aero](docs/screenshots/theme_vista_aero.jpg) | ![Windows 7 Aero](docs/screenshots/theme_win7_aero.jpg) |
| **Windows XP Luna Blue** *(Bliss 2K + Green Start & 2-Column Luna)* | **Windows Server 2003 Silver** *(Brushed Titanium-Silver Bar & Menu)* |
| ![Windows XP Luna Blue](docs/screenshots/theme_winxp_luna.jpg) | ![Windows Server 2003 Silver](docs/screenshots/theme_win2003_silver.jpg) |

<p align="center">
  <b>Windows 98 Classic</b> <i>(3D Beveled Quick Launch Taskbar & Single-Column Classic Menu)</i><br/>
  <img src="docs/screenshots/theme_win98_classic.jpg" width="82%" alt="Windows 98 Classic"/>
</p>

---

## 📦 Download Packages (Portable `.exe` & Standard `.msi`)

All packages are published on [**GitHub Releases**](https://github.com/nomooner/Windows-Classic-Theme-Center/releases):

| Package Type | Release Asset Filename | Description |
| :--- | :--- | :--- |
| **Portable Full (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | Single-file green portable edition bundling all 15 themes, 3 core engines, 10-language packs, and **38 HD 2K/4K remade wallpapers**. |
| **Portable Lite (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | Lightweight (~20 MB) single-file portable edition with all 15 themes & Aero Glass while **keeping your current wallpaper**. |
| **Installer Full (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | Standard Windows Installer (`Program Files` + Start Menu/Desktop shortcuts + clean uninstaller & seamless version upgrades) — Full Edition. |
| **Installer Lite (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | Standard Windows Installer (`.msi`) — Lightweight No-Wallpaper Edition. |

---

## ✨ Key Features

1. **15 Authentic 1:1 Classic Windows Themes**
   - **Aero & Modern Era**: `Windows Vista Aero`, `Windows 7 Aero` (2-line clock + Show Desktop Peek), `Windows Vista Basic`, `Windows Longhorn 4074 (Slate Aero)`, `Windows 8.1 Metro`
   - **XP & Server 2003 Era**: `Windows XP Luna Blue`, `Olive Green`, `Metallic Silver`, `Royale (Media Center)`, `Zune / Noir`, `Windows Server 2003 (Brushed Silver)`
   - **Classic 3D Era**: `Windows 2000 Professional`, `Windows Me (Millennium)`, `Windows 98`, `Windows 95`
2. **Independent Taskbar Style & DPI Scaling**
   - Live switch between **Icons Only**, **Compact Labels**, and **Classic Wide Labels** with `Auto / 100% / 120% (2K Default) / 125% / 150% (4K)` scaling, multi-monitor sync, and one-click **Restore Native Desktop**.
3. **10-Language Auto-Detection & Per-Plugin English Fallback**
   - Automatically detects Windows display language (`English`, `简体中文`, `繁體中文`, `日本語`, `한국어`, `Deutsch`, `Français`, `Español`, `Русский`, `Português`); any plugin lacking a local language pack automatically defaults cleanly to **English**.
4. **Automated Upstream Sync & Release Pipeline**
   - Scheduled GitHub Actions workflow automatically monitors official releases of `RetroBar`, `Open-Shell`, and `DWMBlurGlass`, adapts configurations while preserving custom 1:1 themes & language packs, rebuilds both `.exe` and `.msi` editions, and publishes updated GitHub Releases.

---

## 🎨 Wallpaper Remake & Copyright Attribution

All classic-style wallpapers bundled in the **Full Edition** are **high-definition 2K / 4K re-rendered and remade tribute graphics** adapted for modern high-DPI displays. Original visual designs, creative concepts, and operating system trademarks/copyrights belong to their respective copyright holders (including **Microsoft Corporation**, **Apple Inc.**, **Canonical Ltd.**, etc.). They are included strictly for non-commercial nostalgic and educational desktop customization. Users who prefer no bundled wallpapers may use the **Lite (No-Wallpaper) Edition**.

---

## 🙏 Open-Source Credits & Upstream Projects

This project integrates unmodified official upstream open-source tools in accordance with their respective licenses:

| Component | Author | License | Official Repository |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` *(fork of Classic Shell)* | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |

---

## 🛠️ Build from Source (`.exe` + `.msi`)

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -BuildMsi
```
