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

## 📦 Варианты загрузки (Портативный `.exe` и Установщик `.msi`)

| Тип пакета | Имя файла в Releases | Описание |
| :--- | :--- | :--- |
| **Полная портативная (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | Единый файл без установки: все 15 тем, 3 движка, 10 языков и **26 перерисованных HD-обоев 2K/4K**. |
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

## ⚙️ Принцип работы (Неинвазивная 4-уровневая архитектура)

В отличие от глубоких трансформационных паков, **программа не изменяет ни одного системного файла Windows (без патчинга DLL и взлома `uxtheme.dll`)**. Хост без внешних зависимостей атомарно координирует пользовательские компоненты:

```mermaid
flowchart TD
    Host["Windows Classic Theme Center (Хост на встроенном .NET 4.8)"]
    Lang["Win32-детектор языка ОС (10 языков + откат на английский)"]
    Env["Движок развёртывания (Офлайн-пакет / winget / Символы DWM)"]
    RB["1. Панель задач: RetroBar + Динамический компилятор XAML-тем"]
    OS["2. Меню Пуск: Атомарная настройка реестра и SkinOptions в Open-Shell"]
    DWM["3. Стекло Aero: Перехват композиции заголовков в памяти через DWMBlurGlass"]
    WP["4. Визуальный слой: Перерисованные 2K/4K-обои и масштабирование High-DPI"]

    Host --> Lang
    Host --> Env
    Host --> RB
    Host --> OS
    Host --> DWM
    Host --> WP
```

1. **Хост без зависимостей и разделение каталогов по правам**: Скомпилирован под `.NET Framework 4.8` (предустановлен во всех Windows 10/11) и мгновенно запускается на чистом ПК. Обычные модули распаковываются в `%LOCALAPPDATA%`, а `DWMBlurGlass` автоматически размещается в не-пользовательский каталог `%ProgramData%\DWMBlurGlass`, полностью исключая ошибки изоляции прав DWM.
2. **Динамический XAML-компилятор панели задач (`RetroBar`)**: Использует стандартный интерфейс `SHAppBarMessage` без модификации `explorer.exe` и на лету генерирует производные XAML-темы (Только значки / Компактный / Классический широкий и масштаб `120%`) поверх базовых и расширенных тем (`Windows Server 2003 Silver`, `Windows 8 Metro`, `Windows 7 Aero`, `Windows 95`).
3. **Атомарная топология меню «Пуск» (`Open-Shell`)**: Отключает отдельную кнопку Open-Shell (`EnableStartButton=0`), связывая меню с аутентичной кнопкой RetroBar, и записывает в реестр точную архитектуру эпохи (`Classic1` / `Classic2` / `Win7`) вместе с выверенными битовыми масками `SkinOptions`.
4. **Композиция Aero Glass по требованию (`DWMBlurGlass`)**: Для стеклянных эпох (Vista / Win7 / Longhorn) подгружает официальные PDB-символы Microsoft и включает в памяти гауссово размытие, текстуру отражений Aero и свечение кнопок окна, а при переходе на классические темы (XP / 2000 / 98) автоматически снимает хук.

---

## 🚀 Технические преимущества по сравнению с аналогами

| Критерий | **Windows Classic Theme Center** | Глубокие паки трансформации (`Revert8Plus` и др.) | Ручная сборка из 3 отдельных утилит |
| :--- | :--- | :--- | :--- |
| **Безопасность ОС и обновления Windows** | **0 % изменений системных файлов**; полная защита от BSOD и чёрного экрана после обновлений Win11 24H2/25H2 | Патчинг системных DLL и прав; высокий риск поломки DWM и загрузки после обновлений | Безопасно, но часты ошибки изоляции каталогов DWM |
| **Возврат родного рабочего стола** | **Мгновенный возврат за 1 секунду** без следов | Сложное удаление с остатками в реестре и системных иконках | Требуется вручную завершать процессы и сбрасывать настройки |
| **Охват эпох и целостность стиля** | **15 тем (Win95 → Win8.1)**: синхронное переключение панели, меню, Aero Glass, DPI и 2K/4K-обоев | Привязка к одной целевой ОС (например, только Win7) | Частый рассинхрон между панелью задач, кнопкой Пуск и скином меню |
| **Запуск на новом ПК, ОЗУ и поддержка** | Мгновенный старт `.exe`/`.msi`, автоустановка через `winget`, 10 языков, **0 МБ в фоне** после закрытия, ежедневный CI/CD в GitHub Actions | Жёсткая зависимость от номера сборки ОС и фоновые службы | Ручной поиск рантаймов, PDB-символов и языковых пакетов |

---

## 🎨 Информация о перерисованных HD-обоях и авторских правах

Все классические обои, включённые в **Полную версию**, представляют собой **перерисованные и заново отрендеренные в высоком разрешении 2K / 4K изображения** для современных экранов. Права на оригинальные визуальные концепции, названия и товарные знаки операционных систем принадлежат **Microsoft Corporation**; материалы представлены исключительно в некоммерческих ознакомительных целях.

---

## 🙏 Благодарности Open Source проектам

| Компонент | Автор | Лицензия | Официальный репозиторий |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
