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

### 2. 全部 15 款经典主题（纯净英文开始菜单 + 任务栏）预览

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

## 📦 安装包下载说明（便携 `.exe` 与标准 `.msi` 四件套）

请前往 [**GitHub Releases**](https://github.com/nomooner/Windows-Classic-Theme-Center/releases) 按需下载：

| 包体类型 | 发布文件名 | 适用说明 |
| :--- | :--- | :--- |
| **完整便携版 (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | 单文件绿色免安装，内置全部 15 款主题、三大核心引擎、10 国语言包及 **26 张 2K/4K 高清重绘经典壁纸**。 |
| **无壁纸便携版 (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | 体积精简（约 16 MB），包含全部 15 款主题与毛玻璃功能，切换主题时**保留您当前的系统壁纸**。 |
| **完整安装版 (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | 标准 Windows Installer 安装包（自动配置开始菜单/桌面快捷方式、支持版本无缝覆盖升级与控制面板标准卸载）——完整带壁纸版。 |
| **无壁纸安装版 (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | 标准 Windows Installer (`.msi`) 安装包——无壁纸精简版。 |

---

## ✨ 核心特性

1. **15 款 1:1 深度还原经典 Windows 主题**：涵盖 `Vista Aero`、`Win7 Aero`、`Vista Basic`、`Longhorn 4074`、`Win8.1 Metro`、`WinXP (经典蓝 / 橄榄绿 / 金属银 / Royale / Zune)`、`Server 2003 银色`、`Win2000`、`WinMe`、`Win98`、`Win95`。
2. **独立任务栏样式与多屏高分屏缩放**：支持「纯图标 / 精简带文字 / 经典带文字」及 `120% (2K 默认)` 等多档缩放实时切换，一键安全恢复 Windows 原生桌面，默认不开启开机自启。
3. **10 国语言自动适配与无当地语言回退英语**：自动检测 Windows 显示语言并同步界面与三款插件；若某插件不提供当地语言包则自动默认显示英语。
4. **跟随上游插件自动适配更新与打包发布**：内置 GitHub Actions 自动化流水线，定时检测三大上游插件更新，在不覆盖自定义 1:1 主题与语言包的前提下自动合并适配、编译生成 `.exe` 与 `.msi` 并发布新 Release，客户端可在「关于与自动更新」页一键检测升级。

---

## ⚙️ 工作原理（无侵入式四层协同架构）

本软件**不修改任何 Windows 系统核心文件（零 DLL 替换、免破解 `uxtheme.dll`）**，而是通过零依赖宿主对用户态组件进行原子级编排与联动：

```mermaid
flowchart TD
    Host["Windows 经典主题中心 (.NET 4.8 零依赖宿主)"]
    Lang["Win32 系统语言探针 (10 国语言同步 + 英语回退)"]
    Env["跨电脑环境部署引擎 (离线解包 / winget 运行库 / DWM 符号)"]
    RB["1. 任务栏层: RetroBar + 动态 XAML 主题编译器"]
    OS["2. 开始菜单层: Open-Shell 注册表与 SkinOptions 原子注入"]
    DWM["3. 窗口毛玻璃层: DWMBlurGlass 内存级标题栏合成挂钩"]
    WP["4. 桌面视觉层: 2K/4K 高清重绘壁纸与 DPI 缩放对齐"]

    Host --> Lang
    Host --> Env
    Host --> RB
    Host --> OS
    Host --> DWM
    Host --> WP
```

1. **零依赖单文件宿主与权限分流引擎**：主程序基于 Windows 10/11 原生内置的 `.NET Framework 4.8` 编译，在全新电脑上无需安装任何前置运行库即可直接启动。首次运行自动将内置 `payload.zip` 按权限边界解包——常规组件释放至 `%LOCALAPPDATA%`，而受 DWM 权限隔离限制的 `DWMBlurGlass` 自动部署至非用户目录 `%ProgramData%\DWMBlurGlass`，从根源上杜绝“放在桌面/用户目录无法注入 DWM”的常见报错。
2. **动态 XAML 任务栏编译与接管层（`RetroBar`）**：通过 Windows 标准 `SHAppBarMessage` 工作区接口在用户态接管底部任务栏并隐藏原生任务栏。除内置及扩展的定制主题（如自研补充的 `Windows Server 2003 Silver`、`Windows 8 Metro`、`Windows 7 Aero`、`Windows 95`）外，主程序内置**动态 XAML 派生编译器**，可根据您选择的「纯图标 / 精简带文字 / 经典宽按钮」和高分屏缩放（默认 `120%`）实时生成匹配的 XAML 布局，并由任务栏直接渲染高采样防变形的各年代开始按钮/玻璃圆球。
3. **开始菜单构型与皮肤参数原子注入层（`Open-Shell`）**：自动关闭 `Open-Shell` 自带悬浮按钮（`EnableStartButton=0`），改由 `RetroBar` 开始按钮无缝联动唤起；切换主题时直接向 `HKCU\Software\Open-Shell\StartMenu\Settings` 原子写入对应年代的菜单架构（Win95–2000 单栏 `Classic1`、XP/2003/Vista Basic 双栏 `Classic2`、Vista/Win7/8.1 现代双栏 `Win7`）以及精确校准过的 `SkinOptions` 位掩码（侧边竖排横幅、双栏金属银/经典蓝配色、烟熏/Aero 玻璃透光度等）。
4. **DWM 内存级毛玻璃按需挂钩层（`DWMBlurGlass`）**：当切换至 Vista Aero、Win7 Aero 或 Longhorn 4074 时，自动校检与当前系统 `dwmcore.dll` / `udwm.dll` 匹配的微软官方 PDB 符号文件，在内存中为全局窗口标题栏注入高斯模糊、Aero 反射纹理、时代专属 RGBA 混合色及 Win7 发光按钮尺寸；切换至 XP / 2000 / 98 等非玻璃主题时自动卸载挂钩，还原纯粹的经典非透明边框。

---

## 🚀 核心技术优势（与同类方案对比）

| 对比维度 | 本项目 (`Windows Classic Theme Center`) | 传统深度改造包（如 `Revert8Plus` 等） | 手工散装拼接（分别下载三大软件） |
| :--- | :--- | :--- | :--- |
| **系统安全性与 Win11 更新兼容性** | **100% 零系统文件修改**，无惧 Win11 24H2/25H2 大版本更新，永不导致蓝屏或进不去桌面 | 篡改替换系统 DLL 与注册表权限，系统更新极易黑屏、DWM 崩溃甚至需重装系统 | 安全，但容易因目录放错触发 DWM 权限隔离失败 |
| **恢复原生桌面能力** | **1 秒无痕恢复**原生 Win11 任务栏、开始菜单与窗口边框 | 卸载流程复杂，常有注册表与系统图标残留 | 需逐一退出进程、卸载钩子并手动恢复状态 |
| **历代风格覆盖与一致性** | **Win95 → Win8.1 共 15 款主题**，任务栏+开始菜单+毛玻璃+壁纸+DPI 一键原子级同步 | 通常锁定单一 Win7 或 Vista 风格，无法在不同年代间随时切换 | 任务栏与菜单风格、开始圆球尺寸、缩放比例极易错位割裂 |
| **跨新电脑开箱即用体验** | 单文件 `.exe` / `.msi` 直启，支持离线解包 + `winget` 自动补齐 `.NET` 运行库与 DWM 符号 | 依赖特定系统内部版本号，跨版本兼容性脆弱 | 需自行排查运行库缺失、符号下载失败、配置路径分散等问题 |
| **多语言与后台资源占用** | **10 国语言全自动识别同步**（缺翻译自动回退英语）；切换完即可关闭主程序（**0 后台驻留**），默认不开机自启 | 多语言支持有限，常驻多项后台服务 | 需分别寻找并手动复制 DLL / XML 语言包 |
| **长期维护与上游同步** | **GitHub Actions 每日自动追踪三大上游插件新版本**，无损保留定制主题并自动打包发版 | 上游停更或 Windows 升级后极易彻底失效 | 需人工盯守三个仓库并逐个覆盖升级 |

---

## 🎨 壁纸高清重绘与版权归属说明

完整版（Full Edition）中所收录的经典风格壁纸，均为针对现代 2K / 4K 高分屏**重绘渲染的高清重制图片**；其原始视觉设计构想、操作系统名称及相关商标/视觉版权均归**Microsoft Corporation**所有。本项目仅用于非商业性质的经典桌面怀旧学习与美化交流；如您希望完全使用个人壁纸，请选用无壁纸精简版。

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
