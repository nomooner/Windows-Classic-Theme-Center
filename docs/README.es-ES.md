# Centro de temas clásicos de Windows (Windows Classic Theme Center)

<p align="center">
  <a href="../README.md">English</a> |
  <a href="README.zh-CN.md">简体中文</a> |
  <a href="README.zh-TW.md">繁體中文</a> |
  <a href="README.ja-JP.md">日本語</a> |
  <a href="README.ko-KR.md">한국어</a> |
  <a href="README.de-DE.md">Deutsch</a> |
  <a href="README.fr-FR.md">Français</a> |
  <b>Español</b> |
  <a href="README.ru-RU.md">Русский</a> |
  <a href="README.pt-BR.md">Português</a>
</p>

Un centro todo en uno sin dependencias previas para **Windows 10 / Windows 11 (x64)** que restaura **15 temas clásicos de Windows (1:1)** (desde Windows 95 hasta Windows 8.1), con **detección automática en 10 idiomas**, configuración en un clic de runtimes y símbolos DWM, **ejecutable portátil `.exe` e instalador estándar `.msi`**, y **actualización automática CI/CD** sincronizada con los lanzamientos oficiales de sus complementos base.

- **Autor**: KKpoler ([@nomooner](https://github.com/nomooner))
- **Descargas**: [GitHub Releases](https://github.com/nomooner/Windows-Classic-Theme-Center/releases)

---

## 🖼️ Capturas de pantalla y vista previa de temas

### 1. Interfaz de la aplicación y adaptación multilingüe
![UI Overview](screenshots/app_overview.jpg)

### 2. Ejemplos de Menú Inicio y Barra de tareas clásicos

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

## 📦 Paquetes de descarga (Portátil `.exe` e Instalador `.msi`)

| Tipo de paquete | Archivo en Releases | Descripción |
| :--- | :--- | :--- |
| **Portátil Completa (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | Ejecutable único sin instalación con los 15 temas, 3 motores, 10 idiomas y **26 fondos HD 2K/4K re-renderizados**. |
| **Portátil Ligera (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | Edición ligera (~16 MB) sin fondos incluidos; conserva su fondo de escritorio actual. |
| **Instalador Completo (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | Instalador estándar de Windows (accesos directos en Inicio/Escritorio, actualización directa y desinstalación limpia). |
| **Instalador Ligero (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | Instalador estándar de Windows (`.msi`) — Edición ligera sin fondos. |

---

## ✨ Características principales

1. **15 temas clásicos de Windows recreados 1:1**: `Vista Aero`, `Win7 Aero`, `Vista Basic`, `Longhorn 4074`, `Win8.1 Metro`, `WinXP (Azul / Oliva / Plata / Royale / Zune)`, `Server 2003 Plata`, `Win2000`, `WinMe`, `Win98`, `Win95`.
2. **Estilo y escala independientes de la barra de tareas**: Solo iconos / Compacto / Clásico ancho, escala `120% (2K pred.)`, multimonitor y restauración del escritorio nativo en un clic (inicio automático desactivado por defecto).
3. **10 idiomas automáticos con respaldo en inglés**: Detecta el idioma del sistema y cambia automáticamente al inglés en cualquier complemento que no disponga del idioma local.
4. **Sincronización y publicación automática (CI/CD)**: GitHub Actions supervisa nuevas versiones de `RetroBar`, `Open-Shell` y `DWMBlurGlass`, adapta los archivos conservando los temas personalizados y publica nuevos `.exe` y `.msi` automáticamente.

---

## ⚙️ Cómo funciona (Arquitectura no invasiva de 4 capas)

A diferencia de los paquetes de transformación invasivos, **este software no modifica ningún archivo del sistema de Windows (cero parches de DLL y sin alterar `uxtheme.dll`)**. Un host sin dependencias coordina los motores en modo usuario de forma atómica:

```mermaid
flowchart TD
    Host["Windows Classic Theme Center (Host .NET 4.8 sin dependencias)"]
    Lang["Detector Win32 de idioma UI (10 idiomas + respaldo en inglés)"]
    Env["Motor de despliegue (Payload offline / winget / Símbolos DWM)"]
    RB["1. Barra de tareas: RetroBar + Compilador XAML dinámico"]
    OS["2. Menú Inicio: Inyección atómica de Registro y SkinOptions en Open-Shell"]
    DWM["3. Cristal Aero: Hook en memoria DWMBlurGlass para barras de título"]
    WP["4. Capa visual: Fondos HD 2K/4K re-renderizados y escala High-DPI"]

    Host --> Lang
    Host --> Env
    Host --> RB
    Host --> OS
    Host --> DWM
    Host --> WP
```

1. **Host sin dependencias y extracción según privilegios**: Compilado sobre `.NET Framework 4.8` (preinstalado en todo Windows 10/11), arranca al instante en cualquier PC nuevo. Extrae componentes estándar en `%LOCALAPPDATA%` y despliega `DWMBlurGlass` automáticamente en `%ProgramData%\DWMBlurGlass` (fuera de la carpeta del usuario), evitando errores de aislamiento de permisos de DWM.
2. **Compilador XAML dinámico de barra de tareas (`RetroBar`)**: Utiliza la API oficial `SHAppBarMessage` sin tocar `explorer.exe` y compila en tiempo real variantes XAML (Solo iconos / Compacto / Clásico ancho y escala `120%`) sobre temas propios y ampliados (`Windows Server 2003 Silver`, `Windows 8 Metro`, `Windows 7 Aero`, `Windows 95`).
3. **Topología atómica del Menú Inicio (`Open-Shell`)**: Oculta el botón flotante independiente (`EnableStartButton=0`) para enlazarlo con el botón auténtico de RetroBar y escribe en el Registro la arquitectura exacta de cada época (`Classic1` / `Classic2` / `Win7`) junto con máscaras `SkinOptions` calibradas.
4. **Compositor Aero Glass bajo demanda (`DWMBlurGlass`)**: Aplica desenfoque gaussiano, reflejos Aero y brillo en botones mediante símbolos PDB oficiales de Microsoft para Vista / Win7 / Longhorn, y desactiva el hook limpiamente al cambiar a épocas clásicas opacas (XP / 2000 / 98).

---

## 🚀 Ventajas técnicas frente a otras soluciones

| Dimensión | **Windows Classic Theme Center** | Paquetes invasivos (ej. `Revert8Plus`) | Configuración manual (3 programas sueltos) |
| :--- | :--- | :--- | :--- |
| **Seguridad y actualizaciones de Windows** | **0 % modificación de archivos del sistema**; inmune a pantallas negras/BSOD tras actualizar Win11 24H2/25H2 | Parchea DLLs del sistema; alto riesgo de fallos de DWM tras Windows Update | Seguro, pero propenso a errores de ruta/aislamiento DWM |
| **Restauración del escritorio nativo** | **Restauración instantánea en 1 segundo** sin residuos | Desinstalación compleja con restos en registro e iconos | Requiere cerrar procesos y restablecer ajustes uno por uno |
| **Cobertura histórica y cohesión** | **15 épocas (Win95 → Win8.1)** sincronizando barra, menú, Aero Glass, DPI y fondos 2K/4K en un clic | Limitado a un solo sistema (ej. solo Win7), sin cambio rápido | Desajustes frecuentes entre barra, botón Inicio y piel del menú |
| **Listo para usar, RAM y mantenimiento** | Ejecución directa `.exe`/`.msi`, `winget` automático, 10 idiomas, **0 MB en segundo plano** al cerrar y CI/CD diario en GitHub Actions | Fuerte dependencia de compilaciones concretas de Windows | Gestión manual de runtimes, símbolos PDB y 3 paquetes de idioma |

---

## 🎨 Aviso sobre fondos HD re-renderizados y derechos de autor

Todos los fondos de estilo clásico incluidos en la **Edición Completa** son **imágenes HD 2K / 4K redibujadas y re-renderizadas** para monitores modernos de alta densidad. Los diseños visuales originales, marcas comerciales y derechos de autor pertenecen a **Microsoft Corporation**, incluyéndose exclusivamente con fines educativos y nostálgicos sin ánimo de lucro.

---

## 🙏 Créditos Open Source

| Componente | Autor | Licencia | Repositorio oficial |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
