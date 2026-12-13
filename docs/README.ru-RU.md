# Центр классических тем Windows (Windows Classic Theme Center)

<p align="center">
  <a href="../README.md">English</a> |
  <a href="README.zh-CN.md">简体中文</a> |
  <a href="README.zh-TW.md">繁體中文</a> |
  <a href="README.ja-JP.md">日本語</a> |
  <a href="README.ko-KR.md">한국어</a> |
  <a href="README.de-DE.md">Deutsch</a> |
  <a href="README.fr-FR.md">Français</a> |
  <a href="README.es-ES.md">Español</a> |
  <b>Русский</b> |
  <a href="README.pt-BR.md">Português</a>
</p>

Универсальный центр классического рабочего стола и эффекта Aero Glass для **Windows 10 / Windows 11 (x64)** без внешних зависимостей — с точностью 1:1 воссоздаёт **15 классических тем Windows** (от Windows 95 до Windows 8.1), поддерживает **автоопределение 10 языков**, развёртывание сред `.NET` и символов DWM в один клик, поставляется в форматах **портативного `.exe` и стандартного установщика `.msi`**, а также **автоматически обновляется и пересобирается (CI/CD)** при выходе новых версий базовых плагинов.

- **Автор**: KKpoler ([@nomooner](https://github.com/nomooner))
- **Скачать**: [GitHub Releases](https://github.com/nomooner/Windows-Classic-Theme-Center/releases)

---

## 🖼️ Скриншоты и демонстрация тем

### 1. Главное окно и многоязычный интерфейс
![UI Overview](screenshots/app_overview.jpg)

### 2. Классическое меню «Пуск» и панель задач

| **Windows Vista Aero** *(Aurora 2K + Сфера и стеклянное меню)* | **Windows 7 Aero** *(Harmony 2K + Часы в 2 строки и Aero Peek)* |
| :---: | :---: |
| ![Windows Vista Aero](screenshots/theme_vista_aero.jpg) | ![Windows 7 Aero](screenshots/theme_win7_aero.jpg) |
| **Windows XP Синяя Luna** *(Bliss 2K + Зелёная кнопка «Пуск»)* | **Windows Server 2003 Серебро** *(Шлифованный титан и серебро)* |
| ![Windows XP Luna Blue](screenshots/theme_winxp_luna.jpg) | ![Windows Server 2003 Silver](screenshots/theme_win2003_silver.jpg) |

<p align="center">
  <b>Windows 98 Классическая</b> <i>(3D-панель быстрого запуска и одноколоночное меню «Пуск»)</i><br/>
  <img src="screenshots/theme_win98_classic.jpg" width="82%" alt="Windows 98 Classic"/>
</p>

---

## 📦 Варианты загрузки (Портативный `.exe` и Установщик `.msi`)

| Тип пакета | Имя файла в Releases | Описание |
| :--- | :--- | :--- |
| **Полная портативная (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | Единый файл без установки: все 15 тем, 3 движка, 10 языков и **38 перерисованных HD-обоев 2K/4K**. |
| **Лёгкая портативная (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | Компактная версия (~20 МБ) без встроенных обоев — сохраняет ваши текущие обои рабочего стола. |
| **Полный установщик (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | Стандартный пакет Windows Installer (ярлыки в «Пуск»/на рабочем столе, бесшовное обновление и удаление). |
| **Лёгкий установщик (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | Стандартный пакет Windows Installer (`.msi`) — лёгкая редакция без обоев. |

---

## ✨ Ключевые возможности

1. **15 классических тем Windows (1:1)**: `Vista Aero`, `Win7 Aero`, `Vista Basic`, `Longhorn 4074`, `Win8.1 Metro`, `WinXP (Blue / Olive / Silver / Royale / Zune)`, `Server 2003 Silver`, `Win2000`, `WinMe`, `Win98`, `Win95`.
2. **Гибкая настройка панели задач и масштаба**: Только значки / Компактный / Классический широкий, масштаб `120% (2K по умолчанию)`, мультимонитор и возврат родного рабочего стола в один клик (автозапуск по умолчанию выключен).
3. **Автоопределение 10 языков с возвратом к английскому**: Автоматически определяет язык системы; если у плагина нет перевода на местный язык, он автоматически переключается на английский.
4. **Автоматическое отслеживание обновлений плагинов и выпуск релизов**: GitHub Actions ежедневно проверяет обновления `RetroBar`, `Open-Shell` и `DWMBlurGlass`, интегрирует их с сохранением всех тем и автоматически публикует новые `.exe` и `.msi`.

---

## 🎨 Информация о перерисованных HD-обоях и авторских правах

Все классические обои, включённые в **Полную версию**, представляют собой **перерисованные и заново отрендеренные в высоком разрешении 2K / 4K изображения** для современных экранов. Права на оригинальные визуальные концепции, названия и товарные знаки операционных систем принадлежат соответствующим правообладателям (**Microsoft**, **Apple**, **Canonical** и др.); материалы представлены исключительно в некоммерческих ознакомительных целях.

---

## 🙏 Благодарности Open Source проектам

| Компонент | Автор | Лицензия | Официальный репозиторий |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
