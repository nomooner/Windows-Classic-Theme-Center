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

### 2. All 15 Classic Windows Themes (Clean English Start Menu & Taskbar)

| **Windows Vista Aero** | **Windows 7 Aero** | **Windows Vista Basic** |
| :---: | :---: | :---: |
| ![Windows Vista Aero](docs/screenshots/theme_vista_aero.jpg) | ![Windows 7 Aero](docs/screenshots/theme_win7_aero.jpg) | ![Windows Vista Basic](docs/screenshots/theme_vista_basic.jpg) |
| **Windows Longhorn 4074** | **Windows 8.1 Metro** | **Windows XP Luna Blue** |
| ![Windows Longhorn 4074](docs/screenshots/theme_longhorn_4074.jpg) | ![Windows 8.1 Metro](docs/screenshots/theme_win81_metro.jpg) | ![Windows XP Luna Blue](docs/screenshots/theme_winxp_luna.jpg) |
| **Windows XP Olive Green** | **Windows XP Metallic Silver** | **Windows XP Royale** |
| ![Windows XP Olive Green](docs/screenshots/theme_winxp_olive.jpg) | ![Windows XP Metallic Silver](docs/screenshots/theme_winxp_silver.jpg) | ![Windows XP Royale](docs/screenshots/theme_winxp_royale.jpg) |
| **Windows XP Zune / Noir** | **Windows Server 2003 Silver** | **Windows 2000 Professional** |
| ![Windows XP Zune / Noir](docs/screenshots/theme_winxp_zune.jpg) | ![Windows Server 2003 Silver](docs/screenshots/theme_win2003_silver.jpg) | ![Windows 2000 Professional](docs/screenshots/theme_win2000_pro.jpg) |
| **Windows Me (Millennium)** | **Windows 98 Classic** | **Windows 95 Classic** |
| ![Windows Me](docs/screenshots/theme_winme_classic.jpg) | ![Windows 98 Classic](docs/screenshots/theme_win98_classic.jpg) | ![Windows 95 Classic](docs/screenshots/theme_win95_classic.jpg) |

---

## 📦 Download Packages (Portable `.exe` & Standard `.msi`)

All packages are published on [**GitHub Releases**](https://github.com/nomooner/Windows-Classic-Theme-Center/releases):

| Package Type | Release Asset Filename | Description |
| :--- | :--- | :--- |
| **Portable Full (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | Single-file green portable edition bundling all 15 themes, 3 core engines, 10-language packs, and **26 HD 2K/4K remade wallpapers**. |
| **Portable Lite (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | Lightweight (~16 MB) single-file portable edition with all 15 themes & Aero Glass while **keeping your current wallpaper**. |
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

## ⚙️ How It Works (Zero-Invasion 4-Layer Architecture)

Unlike invasive transformation packs, **Windows Classic Theme Center modifies zero Windows system files (no DLL patching, no `uxtheme.dll` hacks, and no `TrustedInstaller` tampering)**. Instead, a zero-dependency host orchestrates user-mode components atomically:

```mermaid
flowchart TD
    Host["Windows Classic Theme Center (.NET 4.8 Zero-Dependency Host)"]
    Lang["Win32 OS UI Language Probe (10-Language Sync + English Fallback)"]
    Env["Cross-PC Provisioning Engine (Offline Payload / winget Runtimes / DWM Symbols)"]
    RB["1. Taskbar Layer: RetroBar + Dynamic XAML Theme Compiler"]
    OS["2. Start Menu Layer: Open-Shell Registry & SkinOptions Atomic Injection"]
    DWM["3. Window Glass Layer: DWMBlurGlass In-Memory Titlebar Compositor Hook"]
    WP["4. Desktop Visual Layer: 2K/4K Remade Wallpapers & High-DPI Alignment"]

    Host --> Lang
    Host --> Env
    Host --> RB
    Host --> OS
    Host --> DWM
    Host --> WP
```

1. **Zero-Dependency Host & Privilege-Aware Extraction**: Compiled against `.NET Framework 4.8` (pre-installed on every Windows 10/11 PC), the UI launches immediately on a brand-new machine with zero prerequisites. Its embedded `payload.zip` extractor automatically routes standard user-mode files to `%LOCALAPPDATA%` while deploying `DWMBlurGlass` to `%ProgramData%\DWMBlurGlass` (outside `%USERPROFILE%`), eliminating DWM UIPI/isolation failures caused by running from Desktop or Downloads folders.
2. **Dynamic XAML Taskbar Compilation & AppBar Layer (`RetroBar`)**: Registers a standard user-mode Windows `SHAppBarMessage` bar while cleanly hiding the stock Win10/11 taskbar without patching `explorer.exe`. Beyond upstream and custom-authored XAML themes (`Windows Server 2003 Silver`, `Windows 8 Metro`, `Windows 7 Aero`, `Windows 95`), an internal **Dynamic XAML Compiler** generates live derived themes on the fly for **Icons Only / Compact Labels / Classic Wide** modes paired with high-DPI scaling (`120%` default for 2K displays) and supersampled Start buttons/orbs.
3. **Atomic Start Menu Topology & Skin Bitmask Layer (`Open-Shell`)**: Disables Open-Shell's floating button (`EnableStartButton=0`) so RetroBar's era-accurate Start button triggers the menu natively, while writing exact era menu topologies (`Classic1` single-column for Win95–2000, `Classic2` two-column for XP/2003/Vista Basic, `Win7` modern style for Vista/Win7/8.1) and calibrated `SkinOptions` bitmasks directly to `HKCU\Software\Open-Shell\StartMenu\Settings`.
4. **On-Demand DWM Aero Glass Compositor Layer (`DWMBlurGlass`)**: For glass-era presets (`Vista Aero`, `Win7 Aero`, `Longhorn 4074`), matches Microsoft PDB symbols for `dwmcore.dll` / `udwm.dll` and injects in-memory Gaussian blur, Aero glass reflection textures, era-authentic RGBA titlebar tinting, and Win7 caption button glow; switching to non-glass eras (`XP`, `2003`, `2000`, `98`, `95`) cleanly unhooks DWM blur for authentic opaque frames.

---

## 🚀 Technical Advantages vs. Alternative Approaches

| Dimension | **Windows Classic Theme Center** | Invasive Transformation Packs (e.g. `Revert8Plus`) | Manual DIY Setup (3 Separate Tools) |
| :--- | :--- | :--- | :--- |
| **OS Safety & Windows Update Resilience** | **100% zero system file modification**; immune to Win11 24H2/25H2 update bootloops or black screens | Patches system DLLs & permissions; high risk of DWM crashes or broken boot after Windows Updates | Safe, but prone to DWM user-folder isolation errors |
| **One-Click Native Restore** | **Instant 1-second lossless restore** back to native Windows 11 desktop | Complex uninstallation; often leaves broken icons or registry remnants | Must manually kill processes, unhook DWM, and reset state |
| **Era Coverage & Visual Cohesion** | **15 eras (Win95 → Win8.1)** switching taskbar, Start menu, Aero Glass, DPI & HD wallpapers atomically | Locked into a single target OS (e.g. Win7 only); cannot hot-swap eras | Taskbar, Start orb, menu skin, and DPI scaling frequently mismatch |
| **Fresh-PC Out-of-the-Box Readiness** | Runs instantly via built-in `.NET 4.8`; offline bundle + 1-click `winget` runtime & DWM symbol setup | Strict Windows build number dependencies | Manual hunting for `.NET` runtimes, PDB symbols, and skins |
| **Localization & Background Footprint** | **Automatic 10-language sync** (with per-plugin English fallback); **0 background RAM** once closed; autostart OFF by default | Partial localization; persistent background services | Requires manually downloading & placing separate DLL/XML language packs |
| **Long-Term Maintenance** | **Daily GitHub Actions CI/CD** auto-adapts upstream plugin releases into fresh `.exe` & `.msi` packages | Quickly breaks when upstream stops updating | Requires tracking 3 separate repositories manually |

---

## 🎨 Wallpaper Remake & Copyright Attribution

All classic-style wallpapers bundled in the **Full Edition** are **high-definition 2K / 4K re-rendered and remade tribute graphics** adapted for modern high-DPI displays. Original visual designs, creative concepts, and operating system trademarks/copyrights belong to **Microsoft Corporation**. They are included strictly for non-commercial nostalgic and educational desktop customization. Users who prefer no bundled wallpapers may use the **Lite (No-Wallpaper) Edition**.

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
