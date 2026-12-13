# Windows クラシックテーマセンター (Windows Classic Theme Center)

<p align="center">
  <a href="../README.md">English</a> |
  <a href="README.zh-CN.md">简体中文</a> |
  <a href="README.zh-TW.md">繁體中文</a> |
  <b>日本語</b> |
  <a href="README.ko-KR.md">한국어</a> |
  <a href="README.de-DE.md">Deutsch</a> |
  <a href="README.fr-FR.md">Français</a> |
  <a href="README.es-ES.md">Español</a> |
  <a href="README.ru-RU.md">Русский</a> |
  <a href="README.pt-BR.md">Português</a>
</p>

**Windows 10 / Windows 11 (x64)** 向けのオールインワン・クラシックデスクトップ＆Aero グラス テーマセンターです。**Windows 95 から Windows 8.1 までの全 15 種類のクラシックテーマ**を 1:1 で忠実に再現し、**10 言語の自動判別**、新 PC でのワンクリック環境構築、**単一ファイル `.exe` と標準 `.msi` インストーラー**、および上流プラグイン更新への**自動追従ビルド＆リリース**に対応しています。

- **作成者**: KKpoler ([@nomooner](https://github.com/nomooner))
- **ダウンロード**: [GitHub Releases](https://github.com/nomooner/Windows-Classic-Theme-Center/releases)

---

## 🖼️ スクリーンショットとテーマプレビュー

### 1. メイン UI と多言語自動適応
![UI Overview](screenshots/app_overview.jpg)

### 2. クラシック スタートメニュー＆タスクバー表示例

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

## 📦 ダウンロード形式（ポータブル `.exe` ＆ 標準 `.msi`）

| 形式 | ファイル名 | 説明 |
| :--- | :--- | :--- |
| **フル版 ポータブル (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | 単一実行ファイル（全 15 テーマ・3 エンジン・10 言語パック・**26 枚の 2K/4K 高精細リメイク壁紙**を同梱）。 |
| **軽量版 ポータブル (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | 壁紙を含まない軽量版（約 16 MB）。テーマ切替時も現在の壁紙を維持します。 |
| **フル版 インストーラー (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | 標準 Windows インストーラー（スタートメニュー/デスクトップショートカット作成・上書きアップグレード・標準アンインストール対応）。 |
| **軽量版 インストーラー (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | 標準 Windows インストーラー（壁紙なし軽量版）。 |

---

## ✨ 主な機能

1. **歴代 15 種類の Windows テーマを 1:1 再現**：`Vista Aero`、`Win7 Aero`、`Vista Basic`、`Longhorn 4074`、`Win8.1 Metro`、`WinXP (Blue / Olive / Silver / Royale / Zune)`、`Server 2003 Silver`、`Win2000`、`WinMe`、`Win98`、`Win95`。
2. **タスクバースタイル＆拡大率の独立設定**：「アイコンのみ / コンパクト / クラシック幅広」、`120% (2K 既定)` 等の拡大率、マルチモニター同期に対応。自動起動は既定でオフ。
3. **10 言語自動判別と英語フォールバック**：OS の表示言語を自動検出し、未対応言語のプラグインは自動的に英語へフォールバックします。
4. **上流プラグイン更新の自動統合・自動リリース**：GitHub Actions が上流 3 プラグインの新リリースを定期監視し、カスタムテーマと言語設定を維持したまま `.exe` と `.msi` を自動再ビルドして公開します。

---

## ⚙️ 動作原理（システムファイル非改変・4層連携アーキテクチャ）

本ソフトは **Windows のシステムファイルを一切改変しません（DLL 置換なし・`uxtheme.dll` パッチ不要）**。OS 標準搭載の `.NET Framework 4.8` ホストがユーザーモードで各エンジンをアトミックに統合制御します：

```mermaid
flowchart TD
    Host["Windows Classic Theme Center (.NET 4.8 ゼロ依存ホスト)"]
    Lang["Win32 UI言語プローブ (10言語自動同期 + 英語フォールバック)"]
    Env["環境構築エンジン (オフライン展開 / winget ランタイム / DWM シンボル)"]
    RB["1. タスクバー層: RetroBar + 動的 XAML テーマコンパイラ"]
    OS["2. スタートメニュー層: Open-Shell レジストリ & SkinOptions 注入"]
    DWM["3. ガラス合成層: DWMBlurGlass メモリ内タイトルバーフック"]
    WP["4. デスクトップ視覚層: 2K/4K 再描画壁紙 & 高DPIスケーリング"]

    Host --> Lang
    Host --> Env
    Host --> RB
    Host --> OS
    Host --> DWM
    Host --> WP
```

1. **ゼロ依存ホストと権限分離展開**：Windows 10/11 標準搭載の `.NET Framework 4.8` で動作するため、新しい PC でも事前ランタイム不要で即起動します。通常コンポーネントは `%LOCALAPPDATA%` へ、DWM 権限分離制限を受ける `DWMBlurGlass` は自動的に非ユーザー領域 `%ProgramData%\DWMBlurGlass` へ配置し、ユーザーフォルダ配置によるエラーを根本から防ぎます。
2. **動的 XAML タスクバー生成と AppBar 制御層（`RetroBar`）**：`explorer.exe` を改変せず標準 `SHAppBarMessage` API でタスクバーを制御します。独自追加テーマ（`Windows Server 2003 Silver`、`Windows 8 Metro`、`Windows 7 Aero`、`Windows 95` 等）に加え、内蔵の**動的 XAML コンパイラ**が「アイコンのみ / コンパクト / クラシック幅広」と高 DPI 倍率（既定 `120%`）に応じた派生 XAML と高精細スタートボタンを即時生成します。
3. **スタートメニュー構造・スキンビットマスク注入層（`Open-Shell`）**：Open-Shell 側の独立ボタンを非表示（`EnableStartButton=0`）にして RetroBar のスタートボタンと統合し、`HKCU\Software\Open-Shell\StartMenu\Settings` へ時代別のメニュー構造（`Classic1` / `Classic2` / `Win7`）と精密調整済み `SkinOptions` を一括適用します。
4. **オンデマンド DWM Aero ガラス合成層（`DWMBlurGlass`）**：Vista / Win7 / Longhorn 系テーマ選択時は Microsoft 公式 PDB シンボルを用いてメモリ上でガウスぼかし・Aero 反射テクスチャ・発光キャプションボタンを有効化し、XP / 2000 / 98 等の非ガラス世代では自動的にフックを解除します。

---

## 🚀 技術的優位性（他方式との比較）

| 比較項目 | **本プロジェクト (`Windows Classic Theme Center`)** | システム改変型パック（`Revert8Plus` 等） | 個別ツールの手動組み合わせ |
| :--- | :--- | :--- | :--- |
| **安全性・Windows Update 耐性** | **システムファイル改変ゼロ**。Win11 24H2/25H2 等の大型更新でもブルースクリーンや起動不能のリスクなし | システム DLL や権限を書き換えるため、OS 更新時に黒画面や DWM クラッシュが起きやすい | 安全だが配置場所による DWM 権限エラーに陥りやすい |
| **標準デスクトップへの復元** | **ワンクリック 1 秒で完全復元** | アンインストール後もレジストリやアイコン破損が残りやすい | 各プロセスの終了と設定リセットを個別に手動実行する必要がある |
| **対応世代と統一感** | **Win95〜Win8.1 の全 15 テーマ**をタスクバー・メニュー・ガラス・壁紙・DPI まで一括同期 | 単一 OS（Win7 のみ等）固定が多く世代間の即時切替は不可 | タスクバーとメニューのスキンやボタン比率が不揃いになりやすい |
| **新 PC 導入・メモリ消費・保守** | `.exe` / `.msi` 即起動、`winget` 自動構築、10 言語自動同期、設定後は閉じて **常駐メモリ 0**、GitHub Actions で上流更新に自動追従 | 特定 OS ビルド依存が強く常駐サービスが多い | ランタイム・PDB シンボル・3 種の言語パックをすべて手動管理 |

---

## 🎨 壁紙の高精細リメイクおよび著作権表記

フル版に収録されているクラシック風壁紙はすべて、現代の 2K / 4K 高解像度ディスプレイ向けに**再描画・高精細レンダリングされたリメイク画像**です。元のデザイン意匠および各 OS の商標・著作権は**Microsoft Corporation**に帰属し、本プロジェクトでは非商用の学習・懐古目的でのみ提供しています。

---

## 🙏 オープンソース謝辞

| コンポーネント | 作成者 | ライセンス | 公式リポジトリ |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
