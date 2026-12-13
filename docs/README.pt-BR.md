# Central de Temas Clássicos do Windows (Windows Classic Theme Center)

<p align="center">
  <a href="../README.md">English</a> |
  <a href="README.zh-CN.md">简体中文</a> |
  <a href="README.zh-TW.md">繁體中文</a> |
  <a href="README.ja-JP.md">日本語</a> |
  <a href="README.ko-KR.md">한국어</a> |
  <a href="README.de-DE.md">Deutsch</a> |
  <a href="README.fr-FR.md">Français</a> |
  <a href="README.es-ES.md">Español</a> |
  <a href="README.ru-RU.md">Русский</a> |
  <b>Português</b>
</p>

Uma central completa e sem dependências prévias para **Windows 10 / Windows 11 (x64)** que restaura **15 temas clássicos do Windows (1:1)** (do Windows 95 ao Windows 8.1), com **detecção automática em 10 idiomas**, implantação em um clique de runtimes e símbolos DWM, **executável portátil `.exe` e instalador padrão `.msi`**, além de **atualização e empacotamento automáticos (CI/CD)** acompanhando novas versões dos plugins oficiais.

- **Autor**: KKpoler ([@nomooner](https://github.com/nomooner))
- **Downloads**: [GitHub Releases](https://github.com/nomooner/Windows-Classic-Theme-Center/releases)

---

## 🖼️ Capturas de Tela e Prévia dos Temas

### 1. Interface Principal e Adaptação Multilíngue
![UI Overview](screenshots/app_overview.jpg)

### 2. Exemplos de Menu Iniciar e Barra de Tarefas Clássicos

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

## 📦 Pacotes para Download (Portátil `.exe` e Instalador `.msi`)

| Tipo de Pacote | Arquivo em Releases | Descrição |
| :--- | :--- | :--- |
| **Portátil Completa (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | Executável único sem instalação com os 15 temas, 3 motores, 10 idiomas e **26 papéis de parede HD 2K/4K re-renderizados**. |
| **Portátil Leve (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | Edição leve (~16 MB) sem papéis de parede integrados; mantém seu papel de parede atual. |
| **Instalador Completo (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | Instalador padrão do Windows (atalhos no Menu Iniciar/Área de Trabalho, atualização direta e desinstalação limpa). |
| **Instalador Leve (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | Instalador padrão do Windows (`.msi`) — Edição leve sem papéis de parede. |

---

## ✨ Recursos Principais

1. **15 Temas Clássicos do Windows Recriados 1:1**: `Vista Aero`, `Win7 Aero`, `Vista Basic`, `Longhorn 4074`, `Win8.1 Metro`, `WinXP (Azul / Oliva / Prata / Royale / Zune)`, `Server 2003 Prata`, `Win2000`, `WinMe`, `Win98`, `Win95`.
2. **Estilo e Escala Independentes**: Apenas ícones / Compacto / Clássico largo, escala `120% (padrão 2K)`, multimonitor e restauração da área de trabalho nativa em um clique (inicialização automática desativada por padrão).
3. **10 Idiomas Automáticos com Fallback em Inglês**: Detecta o idioma do Windows e define inglês automaticamente em qualquer plugin que não possua tradução local.
4. **Sincronização e Publicação Automática (CI/CD)**: O GitHub Actions monitora diariamente novas versões do `RetroBar`, `Open-Shell` e `DWMBlurGlass`, adapta as configurações preservando os temas personalizados e publica novos pacotes `.exe` e `.msi` automaticamente.

---

## ⚙️ Como Funciona (Arquitetura Não Invasiva de 4 Camadas)

Ao contrário de pacotes de transformação invasivos, **este software não modifica nenhum arquivo de sistema do Windows (zero patches de DLL e sem alterar `uxtheme.dll`)**. Um host sem dependências orquestra os motores em modo de usuário de forma atômica:

```mermaid
flowchart TD
    Host["Windows Classic Theme Center (Host .NET 4.8 sem dependências)"]
    Lang["Detector Win32 de Idioma da UI (10 idiomas + fallback em inglês)"]
    Env["Motor de Implantação (Payload offline / winget / Símbolos DWM)"]
    RB["1. Barra de Tarefas: RetroBar + Compilador XAML Dinâmico"]
    OS["2. Menu Iniciar: Injeção Atômica de Registro e SkinOptions no Open-Shell"]
    DWM["3. Vidro Aero: Hook em Memória DWMBlurGlass para Barras de Título"]
    WP["4. Camada Visual: Papéis de Parede HD 2K/4K e Escala High-DPI"]

    Host --> Lang
    Host --> Env
    Host --> RB
    Host --> OS
    Host --> DWM
    Host --> WP
```

1. **Host sem Dependências e Extração Consciente de Privilégios**: Compilado sobre o `.NET Framework 4.8` (nativo em todo Windows 10/11), abre imediatamente em qualquer PC novo. Extrai módulos comuns em `%LOCALAPPDATA%` e implanta o `DWMBlurGlass` automaticamente em `%ProgramData%\DWMBlurGlass` (fora da pasta do usuário), eliminando erros de isolamento de permissões do DWM.
2. **Compilador XAML Dinâmico da Barra de Tarefas (`RetroBar`)**: Usa a API oficial `SHAppBarMessage` sem alterar o `explorer.exe` e gera em tempo real variantes XAML (Apenas ícones / Compacto / Clássico largo e escala `120%`) sobre temas nativos e expandidos (`Windows Server 2003 Silver`, `Windows 8 Metro`, `Windows 7 Aero`, `Windows 95`).
3. **Topologia Atômica do Menu Iniciar (`Open-Shell`)**: Oculta o botão flutuante separado (`EnableStartButton=0`) para integrá-lo ao botão autêntico do RetroBar e grava no Registro a arquitetura exata de cada época (`Classic1` / `Classic2` / `Win7`) com máscaras `SkinOptions` calibradas.
4. **Compositor Aero Glass sob Demanda (`DWMBlurGlass`)**: Ativa desfoque gaussiano, reflexos Aero e brilho nos botões via símbolos PDB oficiais da Microsoft para Vista / Win7 / Longhorn, desativando o hook automaticamente ao alternar para temas clássicos opacos (XP / 2000 / 98).

---

## 🚀 Vantagens Técnicas em Relação a Alternativas

| Critério | **Windows Classic Theme Center** | Pacotes Invasivos (ex.: `Revert8Plus`) | Montagem Manual (3 Ferramentas Separadas) |
| :--- | :--- | :--- | :--- |
| **Segurança e Atualizações do Windows** | **0% de modificação de arquivos do sistema**; imune a telas pretas/BSOD após atualizações Win11 24H2/25H2 | Altera DLLs do sistema; alto risco de falha no DWM após o Windows Update | Seguro, mas propenso a erros de caminho/isolamento DWM |
| **Restauração da Área de Trabalho Nativa** | **Restauração instantânea em 1 segundo** sem resíduos | Desinstalação complexa com sobras no registro e ícones | Exige encerrar processos e redefinir ajustes manualmente |
| **Cobertura Histórica e Coesão** | **15 épocas (Win95 → Win8.1)** sincronizando barra, menu, Aero Glass, DPI e papéis de parede 2K/4K em um clique | Preso a um único sistema-alvo (ex.: apenas Win7) | Desalinhamentos frequentes entre barra, botão Iniciar e skin do menu |
| **Pronto para Uso, RAM e Manutenção** | Execução direta `.exe`/`.msi`, `winget` automático, 10 idiomas, **0 MB em segundo plano** ao fechar e CI/CD diário via GitHub Actions | Forte dependência de builds específicos do Windows | Gerenciamento manual de runtimes, símbolos PDB e 3 pacotes de idioma |

---

## 🎨 Direitos Autorais dos Papéis de Parede HD Re-renderizados

Todos os papéis de parede clássicos incluídos na **Edição Completa** são **imagens em alta definição 2K / 4K redesenhadas e re-renderizadas** para monitores modernos. Os conceitos visuais originais, marcas registradas e direitos autorais pertencem à **Microsoft Corporation**, sendo disponibilizados exclusivamente para fins nostálgicos e educacionais sem fins lucrativos.

---

## 🙏 Créditos Open Source

| Componente | Autor | Licença | Repositório Oficial |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
