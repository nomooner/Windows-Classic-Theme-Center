# Centre de thèmes Windows classiques (Windows Classic Theme Center)

<p align="center">
  <a href="../README.md">English</a> |
  <a href="README.zh-CN.md">简体中文</a> |
  <a href="README.zh-TW.md">繁體中文</a> |
  <a href="README.ja-JP.md">日本語</a> |
  <a href="README.ko-KR.md">한국어</a> |
  <a href="README.de-DE.md">Deutsch</a> |
  <b>Français</b> |
  <a href="README.es-ES.md">Español</a> |
  <a href="README.ru-RU.md">Русский</a> |
  <a href="README.pt-BR.md">Português</a>
</p>

Un centre tout-en-un pour **Windows 10 / Windows 11 (x64)** restaurant fidèlement **15 thèmes Windows classiques (1:1)** (de Windows 95 à Windows 8.1), avec **détection automatique en 10 langues**, déploiement en un clic des runtimes et symboles DWM, **exécutable portable `.exe` et installateur standard `.msi`**, ainsi qu'une **mise à jour automatique CI/CD** suivant les nouvelles versions des extensions amont.

- **Auteur** : KKpoler ([@nomooner](https://github.com/nomooner))
- **Téléchargements** : [GitHub Releases](https://github.com/nomooner/Windows-Classic-Theme-Center/releases)

---

## 🖼️ Captures d'écran & Aperçu des thèmes

### 1. Interface principale & Adaptation multilingue
![UI Overview](screenshots/app_overview.jpg)

### 2. Aperçu du menu Démarrer et de la barre des tâches

| **Windows Vista Aero** *(Aurora 2K + Orbe & menu Aero Glass)* | **Windows 7 Aero** *(Harmony 2K + Horloge 2 lignes & Aperçu)* |
| :---: | :---: |
| ![Windows Vista Aero](screenshots/theme_vista_aero.jpg) | ![Windows 7 Aero](screenshots/theme_win7_aero.jpg) |
| **Windows XP Bleu Luna** *(Bliss 2K + Bouton Démarrer vert)* | **Windows Server 2003 Argent** *(Barre & menu titane brossé)* |
| ![Windows XP Luna Blue](screenshots/theme_winxp_luna.jpg) | ![Windows Server 2003 Silver](screenshots/theme_win2003_silver.jpg) |

<p align="center">
  <b>Windows 98 Classique</b> <i>(Barre Lancement rapide 3D & menu classique à une colonne)</i><br/>
  <img src="screenshots/theme_win98_classic.jpg" width="82%" alt="Windows 98 Classic"/>
</p>

---

## 📦 Éditions disponibles (Portable `.exe` & Installateur `.msi`)

| Format | Fichier Release | Description |
| :--- | :--- | :--- |
| **Portable Complète (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | Fichier unique sans installation incluant les 15 thèmes, 3 moteurs, 10 langues et **38 fonds d'écran HD 2K/4K re-rendus**. |
| **Portable Légère (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | Édition légère (~20 Mo) sans fonds d'écran intégrés, conservant votre fond d'écran actuel. |
| **Installateur Complet (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | Installateur Windows standard (raccourcis Démarrer/Bureau, mise à niveau transparente et désinstallation propre). |
| **Installateur Léger (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | Installateur Windows standard (`.msi`) — Édition légère sans fonds d'écran. |

---

## ✨ Fonctionnalités clés

1. **15 thèmes Windows classiques reproduits à l'identique** : `Vista Aero`, `Win7 Aero`, `Vista Basic`, `Longhorn 4074`, `Win8.1 Metro`, `WinXP (Bleu / Olive / Argent / Royale / Zune)`, `Server 2003 Argent`, `Win2000`, `WinMe`, `Win98`, `Win95`.
2. **Style et mise à l'échelle indépendants** : Icônes seules / Compact / Classique large, échelle `120 % (défaut 2K)`, multi-écrans et restauration en un clic du bureau natif (démarrage auto désactivé par défaut).
3. **10 langues auto-détectées avec repli anglais** : Détecte la langue d'affichage Windows ; toute extension dépourvue de traduction locale bascule proprement en anglais.
4. **Synchronisation et publication automatisées (CI/CD)** : GitHub Actions surveille automatiquement les mises à jour de `RetroBar`, `Open-Shell` et `DWMBlurGlass`, adapte les configurations et publie automatiquement les nouveaux `.exe` et `.msi`.

---

## 🎨 Droits d'auteur des fonds d'écran HD re-rendus

Tous les fonds d'écran inclus dans l'**Édition complète** sont des **images haute définition 2K / 4K redessinées et re-rendues** pour les écrans modernes. Les concepts visuels originaux ainsi que les marques et droits d'auteur appartiennent aux éditeurs des systèmes d'exploitation respectifs (**Microsoft**, **Apple**, **Canonical**, etc.), fournis uniquement à titre d'hommage non commercial.

---

## 🙏 Crédits Open Source

| Composant | Auteur | Licence | Dépôt officiel |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
