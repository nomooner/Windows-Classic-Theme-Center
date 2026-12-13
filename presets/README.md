# Standalone Open-Shell & RetroBar Classic Presets Pack
# Open-Shell 与 RetroBar 独立经典主题预设包

This directory contains standalone configuration presets extracted from [**Windows Classic Theme Center**](https://github.com/nomooner/Windows-Classic-Theme-Center) for users who prefer importing individual presets manually into existing installations of **Open-Shell** and **RetroBar**.

本目录提供从 [**Windows 经典主题中心**](https://github.com/nomooner/Windows-Classic-Theme-Center) 导出的独立预设文件，方便已单独安装 **Open-Shell** 与 **RetroBar** 的用户手动导入使用。

---

## 1. Open-Shell 15-Era Start Menu XML Presets (`open-shell/`)

Includes 15 calibrated Start Menu presets (`01_Windows_Vista_Aero.xml` – `15_Windows_95_Classic.xml`) covering `Win7` modern two-column, `Classic2` two-column XP/2003/Vista Basic, and `Classic1` single-column Win95/98/Me/2000 layouts.

- **How to import in Open-Shell**:
  1. Open **Open-Shell Menu Settings** -> click **Backup** at the bottom -> select **Load from XML File...**
  2. Pick any `.xml` file from `presets/open-shell/` and click **OK**.
  *(Note: `EnableStartButton` is set to `0` by default for seamless pairing with RetroBar's native Start button; if using without RetroBar, re-check "Replace Start button" in Open-Shell Settings.)*

- **Open-Shell 手动导入方法**：
  打开 **Open-Shell 菜单设置** -> 点击底部 **备份 (Backup)** -> **从 XML 文件加载 (Load from XML File...)** -> 选择 `presets/open-shell/` 下的任意年代 `.xml` 即可。

---

## 2. Standalone RetroBar Custom XAML Themes (`retrobar/`)

Drop any `.xaml` file from `presets/retrobar/` into `%LOCALAPPDATA%\RetroBar\Themes\` and select it in **RetroBar Properties -> Theme**.
