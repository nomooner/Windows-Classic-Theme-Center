# Windows 經典主題中心 (Windows Classic Theme Center)

<p align="center">
  <a href="../README.md">English</a> |
  <a href="README.zh-CN.md">简体中文</a> |
  <b>繁體中文</b> |
  <a href="README.ja-JP.md">日本語</a> |
  <a href="README.ko-KR.md">한국어</a> |
  <a href="README.de-DE.md">Deutsch</a> |
  <a href="README.fr-FR.md">Français</a> |
  <a href="README.es-ES.md">Español</a> |
  <a href="README.ru-RU.md">Русский</a> |
  <a href="README.pt-BR.md">Português</a>
</p>

專為 **Windows 10 / Windows 11 (x64)** 打造的全合一零依賴經典桌面與 Aero 毛玻璃主題中心：一鍵 1:1 還原從 **Windows 95 到 Windows 8.1 共 15 款經典系統主題**，支援 **10 國語言依系統環境自動辨識切換**、跨電腦一鍵初始化執行階段與匹配本機 DWM 核心符號，同時提供**單一檔案可攜式 `.exe`** 與**標準 `.msi` 安裝包**，並支援**跟隨上游外掛更新自動適配打包發佈**。

- **專案作者**：KKpoler ([@nomooner](https://github.com/nomooner))
- **下載發佈頁**：[GitHub Releases](https://github.com/nomooner/Windows-Classic-Theme-Center/releases)

---

## 🖼️ 軟體介面與經典主題效果預覽

### 1. 主程式介面與多語言自適應
![主程式介面總覽](screenshots/app_overview.jpg)

### 2. 代表性經典主題（開始功能表 + 工作列）式樣

| **Windows Vista Aero** *(極光 2K + 黑曜毛玻璃圓球與選單)* | **Windows 7 Aero** *(Harmony 2K + 雙行時鐘與顯示桌面)* |
| :---: | :---: |
| ![Windows Vista Aero](screenshots/theme_vista_aero.jpg) | ![Windows 7 Aero](screenshots/theme_win7_aero.jpg) |
| **Windows XP 經典藍 (Luna Blue)** *(Bliss 2K + 綠色開始與雙欄藍選單)* | **Windows Server 2003 經典銀色** *(髮絲紋鈦銀工作列與金屬銀選單)* |
| ![Windows XP Luna Blue](screenshots/theme_winxp_luna.jpg) | ![Windows Server 2003 Silver](screenshots/theme_win2003_silver.jpg) |

<p align="center">
  <b>Windows 98 懷舊經典</b> <i>(3D 立體快速啟動工作列與直排單欄開始功能表)</i><br/>
  <img src="screenshots/theme_win98_classic.jpg" width="82%" alt="Windows 98 Classic"/>
</p>

---

## 📦 安裝包下載說明（可攜式 `.exe` 與標準 `.msi`）

| 套件類型 | 發佈檔案名稱 | 說明 |
| :--- | :--- | :--- |
| **完整可攜版 (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | 單一檔案免安裝，內建 15 款主題、三大核心引擎、10 國語言套件及 **38 張 2K/4K 高清重繪經典桌布**。 |
| **無桌布可攜版 (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | 輕量精簡版（約 20 MB），包含全部 15 款主題與毛玻璃效果，切換時**保留目前系統桌布**。 |
| **完整安裝版 (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | 標準 Windows Installer 安裝包（含開始功能表/桌面捷徑、支援無縫升級與標準解除安裝）——完整含桌布版。 |
| **無桌布安裝版 (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | 標準 Windows Installer (`.msi`) 安裝包——無桌布精簡版。 |

---

## ✨ 核心特色

1. **15 款 1:1 還原經典 Windows 主題**：涵蓋 `Vista Aero`、`Win7 Aero`、`Vista Basic`、`Longhorn 4074`、`Win8.1 Metro`、`WinXP 全系`、`Server 2003 銀色`、`Win2000`、`WinMe`、`Win98`、`Win95`。
2. **獨立工作列樣式與高解析度縮放**：支援「純圖示 / 精簡帶文字 / 經典帶文字」與 `120% (2K 預設)` 等多檔縮放及多螢幕同步，預設關閉開機自啟，一鍵安全恢復原生桌面。
3. **10 國語言自動適配與英語回退**：自動偵測系統顯示語言並同步套用至主介面與三款外掛；若外掛未提供當地語言包則自動預設顯示英語。
4. **上游外掛更新自動適配與 CI/CD 打包發佈**：GitHub Actions 自動追蹤三大外掛官方更新，保留自訂主題與語言配置自動整合並重新打包發佈 `.exe` 與 `.msi`。

---

## 🎨 桌布高清重繪與版權歸屬說明

完整版所收錄的經典風格桌布，均為針對現代 2K / 4K 高解析度螢幕**重繪渲染的高清重製圖片**；其原始視覺設計構想及對應作業系統商標與版權均歸各作業系統原版權方（包含 **Microsoft**、**Apple**、**Canonical** 等）所有，僅供非商業性質之桌面懷舊學習與交流使用。

---

## 🙏 開源元件來源與致謝

| 核心元件 | 原作者 | 授權條款 | 官方儲存庫 |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` *(源自 Classic Shell)* | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
