# Windows Classic Theme Center | Windows 经典主题中心

An all-in-one, **zero-dependency single-file portable** classic Windows desktop & Aero Glass theme center for **Windows 10 / Windows 11 (x64)** — restoring **15 authentic 1:1 classic Windows themes** (from Windows 95 to Windows 8.1) with automatic **10-language localization**, cross-PC one-click runtime & DWM symbol setup, and selective online updates.

一款**单文件零依赖便携版** Windows 10 / 11 (x64) 经典桌面与 Aero 毛玻璃主题中心：一键 1:1 还原从 **Windows 95 到 Windows 8.1 共 15 款经典系统主题**，支持 **10 国语言根据系统环境自动识别切换**、跨新电脑一键部署运行环境与匹配本机 DWM 内核符号，以及内置插件与主程序在线自动更新。

- **Author / 作者**: KKpoler ([@nomooner](https://github.com/nomooner))
- **Releases / 下载发布页**: [GitHub Releases](https://github.com/nomooner/Windows-Classic-Theme-Center/releases)

---

## 🖼️ Screenshots & Theme Previews | 软件界面与经典主题效果预览

### 1. Application UI & Multi-Language Auto-Adaptation | 主程序界面与多语言自适应
![Application UI Overview](docs/screenshots/app_overview.jpg)

### 2. Classic Start Menu & Taskbar Showcases | 代表性经典主题（开始菜单 + 任务栏）式样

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

## 📦 Download Editions | 双版本下载说明

Download directly from [**Releases**](https://github.com/nomooner/Windows-Classic-Theme-Center/releases):

| Edition / 版本 | Release Asset / 文件名 | Description / 说明 |
| :--- | :--- | :--- |
| **Full Edition**<br>**完整带壁纸版** | `WindowsClassicThemeCenter_Full_x64.exe` | Includes all 15 classic themes, 3 core engines, multi-language packs, and **38 native 2K/4K classic OS wallpapers**.<br>内置全部 15 款主题、三大核心组件、多语言包及 **38 张历代系统原版 2K/4K 高清默认壁纸**。 |
| **Lite Edition**<br>**无壁纸精简版** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | Ultra-compact (~20 MB), includes all 15 themes & Aero Glass features while **preserving your current desktop wallpaper**.<br>体积精简（约 20 MB），包含全部 15 款主题与窗口毛玻璃功能，切换主题时**保留当前系统壁纸不变**。 |

---

## ✨ Key Features | 核心特性

1. **15 Authentic 1:1 Classic Windows Themes | 15 款 1:1 还原经典主题**
   - **Aero & Modern Era**: `Windows Vista Aero`, `Windows 7 Aero` (2-line clock + Show Desktop Peek), `Windows Vista Basic`, `Windows Longhorn 4074 (Slate Aero)`, `Windows 8.1 Metro`
   - **XP & Server 2003 Era**: `Windows XP Luna Blue`, `Windows XP Olive Green`, `Windows XP Metallic Silver`, `Windows XP Royale (Media Center)`, `Windows XP Zune / Noir`, `Windows Server 2003 (Brushed Silver)`
   - **Classic 3D Era**: `Windows 2000 Professional`, `Windows Me (Millennium)`, `Windows 98`, `Windows 95`
2. **Independent Taskbar Customization | 独立任务栏样式与缩放控制**
   - Switch live between **Icons Only**, **Compact Labels**, and **Classic Wide Labels**, with `Auto / 100% / 120% (2K Default) / 125% / 150% (4K)` scaling and multi-monitor sync.
   - One-click **Restore Native Desktop** safely exits classic components and restores native Windows 10/11 taskbar & wallpaper.
3. **10-Language Auto-Detection & Fallback | 10 国语言自动适配与英语回退**
   - Automatically detects Windows display language (`简体中文`, `繁體中文`, `English`, `日本語`, `한국어`, `Deutsch`, `Français`, `Español`, `Русский`, `Português`) and syncs UI + all 3 plugins; any plugin lacking a local translation automatically defaults cleanly to **English**.
4. **Cross-PC Zero-Setup Deployment & Safe Boot Policy | 跨电脑一键环境初始化（默认不开机自启）**
   - Built-in direct Microsoft CDN runtime installer (`.NET 9` / `.NET 10`, no Microsoft Store or `winget` required) and automatic current-OS build `dwmcore.dll` / `uDWM.dll` PDB symbol matcher.
   - All boot auto-start options remain **OFF by default** unless explicitly enabled by the user.

---

## 🙏 Open-Source Credits & Upstream Projects | 开源组件来源与致谢

This project integrates unmodified official upstream open-source tools with curated 1:1 theme configurations in accordance with their respective open-source licenses:

本项目遵循各上游项目开源协议集成以下三大核心开源工具，特此向原作者及社区贡献者致谢：

| Component / 组件 | Author / 作者 | License / 协议 | Official Repository / 官方项目地址 |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` *(fork of Classic Shell by Ivo Beltchev)* | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |

---

## 🛠️ Build from Source | 源码构建

No Visual Studio or external SDK installation is required — uses the built-in Windows `.NET Framework 4.x (x64)` compiler:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```
