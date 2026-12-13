# Windows 经典主题中心 (Windows Classic Theme Center)

<p align="center">
  <a href="../README.md">English</a> |
  <b>简体中文</b> |
  <a href="README.zh-TW.md">繁體中文</a> |
  <a href="README.ja-JP.md">日本語</a> |
  <a href="README.ko-KR.md">한국어</a> |
  <a href="README.de-DE.md">Deutsch</a> |
  <a href="README.fr-FR.md">Français</a> |
  <a href="README.es-ES.md">Español</a> |
  <a href="README.ru-RU.md">Русский</a> |
  <a href="README.pt-BR.md">Português</a>
</p>

一款面向 **Windows 10 / Windows 11 (x64)** 的全合一零依赖经典桌面与 Aero 毛玻璃主题中心：一键 1:1 还原从 **Windows 95 到 Windows 8.1 共 15 款经典系统主题**，支持 **10 国语言根据系统环境自动识别切换**、跨新电脑一键部署运行环境与匹配本机 DWM 内核符号，同时提供**单文件便携 `.exe`** 与**标准 `.msi` 安装包**，并支持**跟随上游插件更新自动适配打包发布**。

- **项目作者**：KKpoler ([@nomooner](https://github.com/nomooner))
- **下载发布页**：[GitHub Releases](https://github.com/nomooner/Windows-Classic-Theme-Center/releases)

---

## 🖼️ 软件界面与经典主题效果预览

### 1. 主程序界面与多语言自适应
![主程序界面总览](screenshots/app_overview.jpg)

### 2. 代表性经典主题（开始菜单 + 任务栏）式样

| **Windows Vista Aero** *(极光 2K + 黑曜毛玻璃圆球与菜单)* | **Windows 7 Aero** *(Harmony 2K + 双行时钟与桌面预览)* |
| :---: | :---: |
| ![Windows Vista Aero](screenshots/theme_vista_aero.jpg) | ![Windows 7 Aero](screenshots/theme_win7_aero.jpg) |
| **Windows XP 经典蓝 (Luna Blue)** *(Bliss 2K + 绿色开始与双栏蓝菜单)* | **Windows Server 2003 经典银色** *(拉丝钛银任务栏与金属银菜单)* |
| ![Windows XP Luna Blue](screenshots/theme_winxp_luna.jpg) | ![Windows Server 2003 Silver](screenshots/theme_win2003_silver.jpg) |

<p align="center">
  <b>Windows 98 怀旧经典</b> <i>(3D 立体快速启动任务栏与竖排单栏开始菜单)</i><br/>
  <img src="screenshots/theme_win98_classic.jpg" width="82%" alt="Windows 98 Classic"/>
</p>

---

## 📦 安装包下载说明（便携 `.exe` 与标准 `.msi` 四件套）

请前往 [**GitHub Releases**](https://github.com/nomooner/Windows-Classic-Theme-Center/releases) 按需下载：

| 包体类型 | 发布文件名 | 适用说明 |
| :--- | :--- | :--- |
| **完整便携版 (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | 单文件绿色免安装，内置全部 15 款主题、三大核心引擎、10 国语言包及 **38 张 2K/4K 高清重绘经典壁纸**。 |
| **无壁纸便携版 (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | 体积精简（约 20 MB），包含全部 15 款主题与毛玻璃功能，切换主题时**保留您当前的系统壁纸**。 |
| **完整安装版 (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | 标准 Windows Installer 安装包（自动配置开始菜单/桌面快捷方式、支持版本无缝覆盖升级与控制面板标准卸载）——完整带壁纸版。 |
| **无壁纸安装版 (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | 标准 Windows Installer (`.msi`) 安装包——无壁纸精简版。 |

---

## ✨ 核心特性

1. **15 款 1:1 深度还原经典 Windows 主题**：涵盖 `Vista Aero`、`Win7 Aero`、`Vista Basic`、`Longhorn 4074`、`Win8.1 Metro`、`WinXP (经典蓝 / 橄榄绿 / 金属银 / Royale / Zune)`、`Server 2003 银色`、`Win2000`、`WinMe`、`Win98`、`Win95`。
2. **独立任务栏样式与多屏高分屏缩放**：支持「纯图标 / 精简带文字 / 经典带文字」及 `120% (2K 默认)` 等多档缩放实时切换，一键安全恢复 Windows 原生桌面，默认不开启开机自启。
3. **10 国语言自动适配与无当地语言回退英语**：自动检测 Windows 显示语言并同步界面与三款插件；若某插件不提供当地语言包则自动默认显示英语。
4. **跟随上游插件自动适配更新与打包发布**：内置 GitHub Actions 自动化流水线，定时检测三大上游插件更新，在不覆盖自定义 1:1 主题与语言包的前提下自动合并适配、编译生成 `.exe` 与 `.msi` 并发布新 Release，客户端可在「关于与自动更新」页一键检测升级。

---

## 🎨 壁纸高清重绘与版权归属说明

完整版（Full Edition）中所收录的经典风格壁纸，均为针对现代 2K / 4K 高分屏**重绘渲染的高清重制图片**；其原始视觉设计构想、操作系统名称及相关商标/视觉版权均归各操作系统原版权方（包括 **Microsoft**、**Apple**、**Canonical** 等）所有。本项目仅用于非商业性质的经典桌面怀旧学习与美化交流；如您希望完全使用个人壁纸，请选用无壁纸精简版。

---

## 🙏 开源组件来源与致谢

| 核心组件 | 原作者 | 开源协议 | 官方仓库地址 |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` *(源自 Classic Shell)* | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |

---

## 🛠️ 源码一键构建（同时输出 `.exe` 与 `.msi`）

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -BuildMsi
```
