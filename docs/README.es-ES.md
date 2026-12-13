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

| **Windows Vista Aero** *(Aurora 2K + Orbe y menú Aero Glass)* | **Windows 7 Aero** *(Harmony 2K + Reloj de 2 líneas y Aero Peek)* |
| :---: | :---: |
| ![Windows Vista Aero](screenshots/theme_vista_aero.jpg) | ![Windows 7 Aero](screenshots/theme_win7_aero.jpg) |
| **Windows XP Azul Luna** *(Bliss 2K + Botón Inicio verde)* | **Windows Server 2003 Plata** *(Barra y menú titanio cepillado)* |
| ![Windows XP Luna Blue](screenshots/theme_winxp_luna.jpg) | ![Windows Server 2003 Silver](screenshots/theme_win2003_silver.jpg) |

<p align="center">
  <b>Windows 98 Clásico</b> <i>(Barra Inicio rápido 3D y menú clásico de una columna)</i><br/>
  <img src="screenshots/theme_win98_classic.jpg" width="82%" alt="Windows 98 Classic"/>
</p>

---

## 📦 Paquetes de descarga (Portátil `.exe` e Instalador `.msi`)

| Tipo de paquete | Archivo en Releases | Descripción |
| :--- | :--- | :--- |
| **Portátil Completa (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | Ejecutable único sin instalación con los 15 temas, 3 motores, 10 idiomas y **38 fondos HD 2K/4K re-renderizados**. |
| **Portátil Ligera (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | Edición ligera (~20 MB) sin fondos incluidos; conserva su fondo de escritorio actual. |
| **Instalador Completo (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | Instalador estándar de Windows (accesos directos en Inicio/Escritorio, actualización directa y desinstalación limpia). |
| **Instalador Ligero (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | Instalador estándar de Windows (`.msi`) — Edición ligera sin fondos. |

---

## ✨ Características principales

1. **15 temas clásicos de Windows recreados 1:1**: `Vista Aero`, `Win7 Aero`, `Vista Basic`, `Longhorn 4074`, `Win8.1 Metro`, `WinXP (Azul / Oliva / Plata / Royale / Zune)`, `Server 2003 Plata`, `Win2000`, `WinMe`, `Win98`, `Win95`.
2. **Estilo y escala independientes de la barra de tareas**: Solo iconos / Compacto / Clásico ancho, escala `120% (2K pred.)`, multimonitor y restauración del escritorio nativo en un clic (inicio automático desactivado por defecto).
3. **10 idiomas automáticos con respaldo en inglés**: Detecta el idioma del sistema y cambia automáticamente al inglés en cualquier complemento que no disponga del idioma local.
4. **Sincronización y publicación automática (CI/CD)**: GitHub Actions supervisa nuevas versiones de `RetroBar`, `Open-Shell` y `DWMBlurGlass`, adapta los archivos conservando los temas personalizados y publica nuevos `.exe` y `.msi` automáticamente.

---

## 🎨 Aviso sobre fondos HD re-renderizados y derechos de autor

Todos los fondos de estilo clásico incluidos en la **Edición Completa** son **imágenes HD 2K / 4K redibujadas y re-renderizadas** para monitores modernos de alta densidad. Los diseños visuales originales, marcas comerciales y derechos de autor pertenecen a los titulares de cada sistema operativo (**Microsoft**, **Apple**, **Canonical**, etc.), incluyéndose exclusivamente con fines educativos y nostálgicos sin ánimo de lucro.

---

## 🙏 Créditos Open Source

| Componente | Autor | Licencia | Repositorio oficial |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
