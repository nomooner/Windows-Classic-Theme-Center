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

## 📦 Éditions disponibles (Portable `.exe` & Installateur `.msi`)

| Format | Fichier Release | Description |
| :--- | :--- | :--- |
| **Portable Complète (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | Fichier unique sans installation incluant les 15 thèmes, 3 moteurs, 10 langues et **26 fonds d'écran HD 2K/4K re-rendus**. |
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

## ⚙️ Fonctionnement (Architecture non invasive à 4 couches)

Contrairement aux packs de transformation intrusifs, **ce logiciel ne modifie aucun fichier système Windows (aucun patch de DLL ni de `uxtheme.dll`)**. Un hôte sans dépendance orchestre les composants en espace utilisateur de manière atomique :

```mermaid
flowchart TD
    Host["Windows Classic Theme Center (Hôte .NET 4.8 sans dépendance)"]
    Lang["Sonde linguistique Win32 (10 langues + repli anglais)"]
    Env["Moteur de déploiement (Payload hors ligne / winget / Symboles DWM)"]
    RB["1. Barre des tâches : RetroBar + Compilateur XAML dynamique"]
    OS["2. Menu Démarrer : Injection atomique Registre & SkinOptions Open-Shell"]
    DWM["3. Verre Aero : Hook mémoire DWMBlurGlass des barres de titre"]
    WP["4. Couche visuelle : Fonds HD 2K/4K re-rendus & échelle High-DPI"]

    Host --> Lang
    Host --> Env
    Host --> RB
    Host --> OS
    Host --> DWM
    Host --> WP
```

1. **Hôte sans dépendance et extraction sensible aux privilèges** : Compilé sur `.NET Framework 4.8` (inclus nativement dans Windows 10/11), le programme démarre immédiatement sur un PC neuf. Les composants utilisateur sont extraits dans `%LOCALAPPDATA%`, tandis que `DWMBlurGlass` est déployé dans `%ProgramData%\DWMBlurGlass` (hors dossier utilisateur) afin d'éviter toute erreur d'isolation DWM.
2. **Compilateur XAML dynamique de barre des tâches (`RetroBar`)** : Utilise l'API standard `SHAppBarMessage` sans altérer `explorer.exe` et génère à la volée des thèmes XAML dérivés (Icônes seules / Compact / Classique large, échelle `120 %`) au-dessus des thèmes intégrés et étendus (`Windows Server 2003 Silver`, `Windows 8 Metro`, `Windows 7 Aero`, `Windows 95`).
3. **Topologie du menu Démarrer et masques `SkinOptions` (`Open-Shell`)** : Masque le bouton flottant d'Open-Shell (`EnableStartButton=0`) au profit du bouton natif de RetroBar et écrit directement la topologie d'époque (`Classic1` / `Classic2` / `Win7`) ainsi que les options de skin calibrées dans le Registre utilisateur.
4. **Compositeur Aero Glass à la demande (`DWMBlurGlass`)** : Active en mémoire le flou gaussien, les reflets Aero et la lueur des boutons via les symboles PDB officiels Microsoft pour Vista / Win7 / Longhorn, et désactive proprement le hook pour les époques non transparentes (XP / 2000 / 98).

---

## 🚀 Avantages techniques face aux alternatives

| Critère | **Windows Classic Theme Center** | Packs intrusifs (ex. `Revert8Plus`) | Assemblage manuel (3 outils séparés) |
| :--- | :--- | :--- | :--- |
| **Sécurité & mises à jour Windows** | **0 % de modification des fichiers système** ; immunisé contre les écrans noirs/BSOD lors des mises à jour Win11 24H2/25H2 | Modifie les DLL système ; risque élevé de plantage DWM après Windows Update | Sûr, mais sujet aux erreurs d'isolation de dossier DWM |
| **Restauration du bureau natif** | **Restauration instantanée en 1 seconde** sans résidu | Désinstallation complexe laissant souvent des traces | Fermeture et réinitialisation manuelles de chaque outil |
| **Couverture & cohérence visuelle** | **15 thèmes (Win95 → Win8.1)** synchronisant barre, menu, verre Aero, DPI et fonds 2K/4K en un clic | Figé sur un seul OS cible (ex. Win7 uniquement) | Décalages fréquents entre barre des tâches, orbe et menu |
| **Prêt à l'emploi, RAM & CI/CD** | Exécution immédiate `.exe`/`.msi`, `winget` auto, 10 langues, **0 Mo en arrière-plan** une fois fermé, CI/CD GitHub Actions quotidien | Forte dépendance au numéro de build Windows | Gestion manuelle des runtimes, symboles PDB et packs de langue |

---

## 🎨 Droits d'auteur des fonds d'écran HD re-rendus

Tous les fonds d'écran inclus dans l'**Édition complète** sont des **images haute définition 2K / 4K redessinées et re-rendues** pour les écrans modernes. Les concepts visuels originaux ainsi que les marques et droits d'auteur appartiennent à **Microsoft Corporation**, fournis uniquement à titre d'hommage non commercial.

---

## 🙏 Crédits Open Source

| Composant | Auteur | Licence | Dépôt officiel |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
