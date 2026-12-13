# Windows 클래식 테마 센터 (Windows Classic Theme Center)

<p align="center">
  <a href="../README.md">English</a> |
  <a href="README.zh-CN.md">简体中文</a> |
  <a href="README.zh-TW.md">繁體中文</a> |
  <a href="README.ja-JP.md">日本語</a> |
  <b>한국어</b> |
  <a href="README.de-DE.md">Deutsch</a> |
  <a href="README.fr-FR.md">Français</a> |
  <a href="README.es-ES.md">Español</a> |
  <a href="README.ru-RU.md">Русский</a> |
  <a href="README.pt-BR.md">Português</a>
</p>

**Windows 10 / Windows 11 (x64)** 환경에서 **Windows 95부터 Windows 8.1까지 총 15종의 클래식 Windows 테마**를 1:1로 정밀하게 복원하는 올인원 테마 & Aero 글래스 센터입니다. **10개 국어 시스템 언어 자동 감지**, 원클릭 런타임 및 DWM 심볼 매칭, **포터블 `.exe` 및 표준 `.msi` 설치 패키지**, 그리고 상위 오픈소스 플러그인 업데이트 **자동 통합 및 배포(CI/CD)**를 지원합니다.

- **제작자**: KKpoler ([@nomooner](https://github.com/nomooner))
- **다운로드**: [GitHub Releases](https://github.com/nomooner/Windows-Classic-Theme-Center/releases)

---

## 🖼️ 프로그램 화면 및 클래식 테마 미리보기

### 1. 메인 UI 및 다국어 자동 적용
![UI Overview](screenshots/app_overview.jpg)

### 2. 대표 클래식 테마 (시작 메뉴 + 작업 표시줄)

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

## 📦 다운로드 에디션 안내 (포터블 `.exe` 및 설치형 `.msi`)

| 패키지 유형 | 파일 이름 | 설명 |
| :--- | :--- | :--- |
| **전체판 포터블 (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | 무설치 단일 실행 파일 (15종 테마, 3대 엔진, 10개 국어 팩, **26장의 2K/4K 고화질 리메이크 배경화면** 포함). |
| **경량판 포터블 (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | 배경화면 제외 경량판 (약 16 MB). 테마 전환 시 현재 바탕화면 배경을 그대로 유지합니다. |
| **전체판 설치형 (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | 표준 Windows Installer 패키지 (시작 메뉴/바탕화면 바로가기, 덮어쓰기 업그레이드 및 표준 제거 지원). |
| **경량판 설치형 (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | 표준 Windows Installer (`.msi`) 패키지 — 배경화면 제외 경량판. |

---

## ✨ 주요 특징

1. **15종 1:1 정밀 복원 클래식 테마**: `Vista Aero`, `Win7 Aero`, `Vista Basic`, `Longhorn 4074`, `Win8.1 Metro`, `WinXP 전 시리즈`, `Server 2003 Silver`, `Win2000`, `WinMe`, `Win98`, `Win95`.
2. **작업 표시줄 스타일 및 배율 독립 설정**: 아이콘만 / 간결한 텍스트 / 클래식 버튼 스타일 및 `120% (2K 기본값)` 배율, 다중 모니터 동기화 지원 (자동 시작 기본 꺼짐).
3. **10개 국어 자동 감지 및 영어 폴백**: OS 언어를 자동 인식하여 UI와 플러그인에 동기화하며, 해당 언어 팩이 없는 플러그인은 자동으로 영어로 표시됩니다.
4. **상위 플러그인 업데이트 자동 반영 및 배포**: GitHub Actions가 상위 3개 플러그인의 신규 릴리스를 감지하여 커스텀 테마를 유지한 채 `.exe`와 `.msi`를 자동 빌드·배포합니다.

---

## ⚙️ 작동 원리 (비침습형 4계층 연동 아키텍처)

본 프로그램은 **Windows 핵심 시스템 파일을 일절 수정하지 않으며(DLL 패치 없음, `uxtheme.dll` 크랙 불필요)**, 무의존성 호스트가 사용자 모드 컴포넌트를 원자 단위로 제어합니다:

```mermaid
flowchart TD
    Host["Windows Classic Theme Center (.NET 4.8 무의존성 호스트)"]
    Lang["Win32 OS UI 언어 감지기 (10개 국어 동기화 + 영어 폴백)"]
    Env["환경 배포 엔진 (오프라인 압축 해제 / winget 런타임 / DWM 심볼)"]
    RB["1. 작업 표시줄 계층: RetroBar + 동적 XAML 테마 컴파일러"]
    OS["2. 시작 메뉴 계층: Open-Shell 레지스트리 및 SkinOptions 원자 주입"]
    DWM["3. 창 에어로 글래스 계층: DWMBlurGlass 메모리 기반 제목 표시줄 후킹"]
    WP["4. 데스크톱 시각 계층: 2K/4K 리렌더링 배경화면 및 고해상도 DPI 정렬"]

    Host --> Lang
    Host --> Env
    Host --> RB
    Host --> OS
    Host --> DWM
    Host --> WP
```

1. **무의존성 호스트 및 권한 분리 배포**: Windows 10/11에 기본 내장된 `.NET Framework 4.8` 기반으로 컴파일되어 새 PC에서도 별도 런타임 없이 즉시 실행됩니다. 일반 파일은 `%LOCALAPPDATA%`에, DWM 권한 격리 제한을 받는 `DWMBlurGlass`는 비사용자 경로인 `%ProgramData%\DWMBlurGlass`에 자동 배치하여 바탕화면/사용자 폴더 실행 시 발생하는 DWM 오류를 원천 차단합니다.
2. **동적 XAML 작업 표시줄 컴파일 계층 (`RetroBar`)**: `explorer.exe`를 변조하지 않고 표준 `SHAppBarMessage` API로 작업 표시줄을 제어하며, 자체 확장 테마(`Windows Server 2003 Silver`, `Windows 8 Metro`, `Windows 7 Aero`, `Windows 95`) 위에 내장 **동적 XAML 컴파일러**가 아이콘만/간결한 텍스트/클래식 모드와 고해상도 배율(기본 `120%`)에 맞춘 XAML 및 고화질 시작 버튼을 실시간 생성합니다.
3. **시작 메뉴 구조 및 스킨 비트마스크 주입 계층 (`Open-Shell`)**: Open-Shell의 자체 버튼을 숨기고(`EnableStartButton=0`) RetroBar의 시작 버튼과 연동하며, `HKCU\Software\Open-Shell\StartMenu\Settings`에 시대별 메뉴 구조(`Classic1` / `Classic2` / `Win7`)와 정밀 보정된 `SkinOptions` 값을 기록합니다.
4. **온디맨드 DWM 에어로 글래스 계층 (`DWMBlurGlass`)**: Vista / Win7 / Longhorn 테마 선택 시 Microsoft 공식 PDB 심볼을 매칭하여 가우시안 블러, Aero 반사 텍스처 및 발광 캡션 버튼을 메모리에 적용하고, XP / 2000 / 98 등 비글래스 테마 전환 시 후킹을 자동 해제합니다.

---

## 🚀 핵심 기술적 강점 (유사 방식과 비교)

| 비교 항목 | **본 프로젝트 (`Windows Classic Theme Center`)** | 시스템 변조형 변환 팩 (`Revert8Plus` 등) | 개별 도구 수동 조합 |
| :--- | :--- | :--- | :--- |
| **시스템 안전성 및 업데이트 호환성** | **시스템 파일 수정 0%**, Win11 24H2/25H2 업데이트 시 블루스크린/먹통 위험 없음 | 시스템 DLL 및 권한 변조로 OS 업데이트 시 검은 화면·부팅 오류 위험 높음 | 안전하지만 경로 설정 실수로 DWM 격리 오류가 자주 발생 |
| **순정 데스크톱 복구** | **원클릭 1초 무손실 순정 복구** | 제거 과정이 복잡하고 레지스트리·아이콘 손상이 남기 쉬움 | 프로세스 종료 및 설정 초기화를 각각 수동으로 수행해야 함 |
| **시대별 테마 범위 및 일체감** | **Win95 → Win8.1 총 15종 테마**의 작업 표시줄·메뉴·글래스·배경·DPI 동시 전환 | 단일 OS(Win7 전용 등) 고정 방식이 많아 시대 간 즉시 전환 불가 | 작업 표시줄과 시작 메뉴 스킨·버튼 비율이 어긋나기 쉬움 |
| **새 PC 즉시 사용·리소스·유지보수** | `.exe`/`.msi` 즉시 실행, `winget` 자동 환경 구축, 10개 국어 자동 동기화, 전환 후 종료 시 **백그라운드 메모리 0**, GitHub Actions 자동 업데이트 배포 | 특정 OS 빌드 의존성이 높고 상주 서비스가 많음 | 런타임, PDB 심볼, 3개 프로그램 언어 팩을 모두 수동 관리 |

---

## 🎨 배경화면 리렌더링 및 저작권 안내

전체판(Full Edition)에 포함된 모든 클래식 스타일 배경화면은 현대적인 2K / 4K 고해상도 디스플레이에 맞춰 **재드로잉 및 고화질 리렌더링된 이미지**이며, 원본 시각 디자인과 각 운영체제의 상표 및 저작권은 **Microsoft Corporation**에게 귀속됩니다. 비상업적 데스크톱 커스터마이징 및 학습 목적으로만 제공됩니다.

---

## 🙏 오픈소스 출처 및 감사의 글

| 구성 요소 | 개발자 | 라이선스 | 공식 저장소 |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
