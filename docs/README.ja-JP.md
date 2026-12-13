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

| **Windows Vista Aero** *(Aurora 2K + Aero グラス球体とメニュー)* | **Windows 7 Aero** *(Harmony 2K + 2段時計とデスクトップ表示)* |
| :---: | :---: |
| ![Windows Vista Aero](screenshots/theme_vista_aero.jpg) | ![Windows 7 Aero](screenshots/theme_win7_aero.jpg) |
| **Windows XP Luna Blue** *(Bliss 2K + 緑のスタートボタン)* | **Windows Server 2003 Silver** *(ヘアライン銀バー＆メニュー)* |
| ![Windows XP Luna Blue](screenshots/theme_winxp_luna.jpg) | ![Windows Server 2003 Silver](screenshots/theme_win2003_silver.jpg) |

<p align="center">
  <b>Windows 98 Classic</b> <i>(立体クイック起動タスクバーと単列クラシックメニュー)</i><br/>
  <img src="screenshots/theme_win98_classic.jpg" width="82%" alt="Windows 98 Classic"/>
</p>

---

## 📦 ダウンロード形式（ポータブル `.exe` ＆ 標準 `.msi`）

| 形式 | ファイル名 | 説明 |
| :--- | :--- | :--- |
| **フル版 ポータブル (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | 単一実行ファイル（全 15 テーマ・3 エンジン・10 言語パック・**38 枚の 2K/4K 高精細リメイク壁紙**を同梱）。 |
| **軽量版 ポータブル (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | 壁紙を含まない軽量版（約 20 MB）。テーマ切替時も現在の壁紙を維持します。 |
| **フル版 インストーラー (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | 標準 Windows インストーラー（スタートメニュー/デスクトップショートカット作成・上書きアップグレード・標準アンインストール対応）。 |
| **軽量版 インストーラー (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | 標準 Windows インストーラー（壁紙なし軽量版）。 |

---

## ✨ 主な機能

1. **歴代 15 種類の Windows テーマを 1:1 再現**：`Vista Aero`、`Win7 Aero`、`Vista Basic`、`Longhorn 4074`、`Win8.1 Metro`、`WinXP (Blue / Olive / Silver / Royale / Zune)`、`Server 2003 Silver`、`Win2000`、`WinMe`、`Win98`、`Win95`。
2. **タスクバースタイル＆拡大率の独立設定**：「アイコンのみ / コンパクト / クラシック幅広」、`120% (2K 既定)` 等の拡大率、マルチモニター同期に対応。自動起動は既定でオフ。
3. **10 言語自動判別と英語フォールバック**：OS の表示言語を自動検出し、未対応言語のプラグインは自動的に英語へフォールバックします。
4. **上流プラグイン更新の自動統合・自動リリース**：GitHub Actions が上流 3 プラグインの新リリースを定期監視し、カスタムテーマと言語設定を維持したまま `.exe` と `.msi` を自動再ビルドして公開します。

---

## 🎨 壁紙の高精細リメイクおよび著作権表記

フル版に収録されているクラシック風壁紙はすべて、現代の 2K / 4K 高解像度ディスプレイ向けに**再描画・高精細レンダリングされたリメイク画像**です。元のデザイン意匠および各 OS の商標・著作権はそれぞれの権利者（**Microsoft**、**Apple**、**Canonical** 等）に帰属し、本プロジェクトでは非商用の学習・懐古目的でのみ提供しています。

---

## 🙏 オープンソース謝辞

| コンポーネント | 作成者 | ライセンス | 公式リポジトリ |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
