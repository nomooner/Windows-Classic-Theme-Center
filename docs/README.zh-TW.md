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

## 📦 安裝包下載說明（可攜式 `.exe` 與標準 `.msi`）

| 套件類型 | 發佈檔案名稱 | 說明 |
| :--- | :--- | :--- |
| **完整可攜版 (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | 單一檔案免安裝，內建 15 款主題、三大核心引擎、10 國語言套件及 **26 張 2K/4K 高清重繪經典桌布**。 |
| **無桌布可攜版 (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | 輕量精簡版（約 16 MB），包含全部 15 款主題與毛玻璃效果，切換時**保留目前系統桌布**。 |
| **完整安裝版 (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | 標準 Windows Installer 安裝包（含開始功能表/桌面捷徑、支援無縫升級與標準解除安裝）——完整含桌布版。 |
| **無桌布安裝版 (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | 標準 Windows Installer (`.msi`) 安裝包——無桌布精簡版。 |

---

## ✨ 核心特色

1. **15 款 1:1 還原經典 Windows 主題**：涵蓋 `Vista Aero`、`Win7 Aero`、`Vista Basic`、`Longhorn 4074`、`Win8.1 Metro`、`WinXP 全系`、`Server 2003 銀色`、`Win2000`、`WinMe`、`Win98`、`Win95`。
2. **獨立工作列樣式與高解析度縮放**：支援「純圖示 / 精簡帶文字 / 經典帶文字」與 `120% (2K 預設)` 等多檔縮放及多螢幕同步，預設關閉開機自啟，一鍵安全恢復原生桌面。
3. **10 國語言自動適配與英語回退**：自動偵測系統顯示語言並同步套用至主介面與三款外掛；若外掛未提供當地語言包則自動預設顯示英語。
4. **上游外掛更新自動適配與 CI/CD 打包發佈**：GitHub Actions 自動追蹤三大外掛官方更新，保留自訂主題與語言配置自動整合並重新打包發佈 `.exe` 與 `.msi`。

---

## ⚙️ 運作原理（無侵入式四層協同架構）

本軟體**絕不修改任何 Windows 系統核心檔案（零 DLL 替換、免破解 `uxtheme.dll`）**，而是透過零依賴宿主對使用者態元件進行原子級編排與連動：

```mermaid
flowchart TD
    Host["Windows 經典主題中心 (.NET 4.8 零依賴宿主)"]
    Lang["Win32 系統語言探針 (10 國語言同步 + 英語回退)"]
    Env["跨電腦環境部署引擎 (離線解包 / winget 執行階段 / DWM 符號)"]
    RB["1. 工作列層: RetroBar + 動態 XAML 主題編譯器"]
    OS["2. 開始功能表層: Open-Shell 登錄檔與 SkinOptions 原子注入"]
    DWM["3. 視窗毛玻璃層: DWMBlurGlass 記憶體級標題列合成掛鉤"]
    WP["4. 桌面視覺層: 2K/4K 高清重繪桌布與 DPI 縮放對齊"]

    Host --> Lang
    Host --> Env
    Host --> RB
    Host --> OS
    Host --> DWM
    Host --> WP
```

1. **零依賴單檔宿主與權限分流解包**：基於 Windows 10/11 原生內建的 `.NET Framework 4.8` 編譯，在新電腦上無需預先安裝任何執行環境即可啟動；自動將一般元件解包至 `%LOCALAPPDATA%`，並將受 DWM 權限隔離限制的 `DWMBlurGlass` 自動部署至非使用者目錄 `%ProgramData%\DWMBlurGlass`，徹底避免「放在桌面/使用者資料夾無法載入毛玻璃」的錯誤。
2. **動態 XAML 工作列編譯與接管層（`RetroBar`）**：透過標準 `SHAppBarMessage` 介面於使用者態接管底部工作列並隱藏原生工作列，內建**動態 XAML 編譯器**，可在自研擴充主題（`Windows Server 2003 Silver`、`Windows 8 Metro`、`Windows 7 Aero`、`Windows 95` 等）基礎上即時產出「純圖示 / 精簡帶文字 / 經典寬標籤」及高解析度縮放（預設 `120%`）樣式，並直接渲染高取樣防變形的歷代開始按鈕與玻璃圓球。
3. **開始功能表構型與皮膚參數原子注入層（`Open-Shell`）**：自動隱藏 `Open-Shell` 獨立懸浮按鈕（`EnableStartButton=0`），改由 `RetroBar` 工作列開始按鈕無縫喚起，並直接向 `HKCU\Software\Open-Shell\StartMenu\Settings` 寫入對應年代架構（`Classic1` 單欄、`Classic2` 雙欄、`Win7` 現代雙欄）及精確校準的 `SkinOptions` 位元遮罩。
4. **DWM 記憶體級毛玻璃按需掛鉤層（`DWMBlurGlass`）**：切換至 Vista / Win7 / Longhorn 等玻璃主題時，自動比對 `dwmcore.dll` / `udwm.dll` 官方 PDB 符號並注入高斯模糊、Aero 反射紋理與視窗按鈕發光效果；切換至 XP / 2000 / 98 等非玻璃時代時自動卸載掛鉤。

---

## 🚀 核心技術優勢（與同類方案對比）

| 對比維度 | 本專案 (`Windows Classic Theme Center`) | 傳統深度改造包（如 `Revert8Plus`） | 手動散裝拼湊（分別下載三款工具） |
| :--- | :--- | :--- | :--- |
| **系統安全性與更新相容性** | **100% 零系統檔修改**，無懼 Win11 24H2/25H2 系統更新，絕不藍白畫面或黑屏 | 替換系統 DLL 與權限，系統更新極易導致 DWM 崩潰或無法進入桌面 | 安全，但容易因路徑放錯觸發 DWM 權限隔離錯誤 |
| **一鍵恢復原生桌面** | **1 秒無痕恢復**原生 Win11 工作列、開始功能表與視窗邊框 | 解除安裝複雜，常殘留登錄檔與損壞圖示 | 需逐一關閉處理程序並手動還原設定 |
| **歷代涵蓋廣度與一致性** | **Win95 → Win8.1 共 15 款主題**，工作列+功能表+毛玻璃+桌布+DPI 原子同步 | 多半鎖定單一 Win7/Vista 風格，無法隨時跨年代切換 | 工作列與功能表皮膚、圓球比例經常錯位割裂 |
| **新電腦開箱即用與零駐留** | `.NET 4.8` 直啟、支援離線與 `winget` 一鍵補齊環境；切換後關閉主程式 **0 背景記憶體佔用**、預設不開機自啟 | 嚴格依賴特定系統組建版本，常駐背景服務 | 需自行處理執行環境、PDB 符號與三套語言包 |
| **長期維護與上游跟進** | **GitHub Actions 每日自動追蹤三大外掛更新**並自動打包發佈 `.exe` 與 `.msi` | 隨 Windows 更新容易失效停擺 | 需手動追蹤三個儲存庫逐一覆蓋更新 |

---

## 🎨 桌布高清重繪與版權歸屬說明

完整版所收錄的經典風格桌布，均為針對現代 2K / 4K 高解析度螢幕**重繪渲染的高清重製圖片**；其原始視覺設計構想及對應作業系統商標與版權均歸**Microsoft Corporation**所有，僅供非商業性質之桌面懷舊學習與交流使用。

---

## 🙏 開源元件來源與致謝

| 核心元件 | 原作者 | 授權條款 | 官方儲存庫 |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` *(源自 Classic Shell)* | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
