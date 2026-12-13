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

| **Windows Vista Aero** *(Aurora 2K + Aero 글래스 오브 및 메뉴)* | **Windows 7 Aero** *(Harmony 2K + 2줄 시계 및 바탕 화면 보기)* |
| :---: | :---: |
| ![Windows Vista Aero](screenshots/theme_vista_aero.jpg) | ![Windows 7 Aero](screenshots/theme_win7_aero.jpg) |
| **Windows XP Luna Blue** *(Bliss 2K + 초록 시작 버튼 및 2단 메뉴)* | **Windows Server 2003 Silver** *(브러시드 티타늄 실버 바 및 메뉴)* |
| ![Windows XP Luna Blue](screenshots/theme_winxp_luna.jpg) | ![Windows Server 2003 Silver](screenshots/theme_win2003_silver.jpg) |

<p align="center">
  <b>Windows 98 Classic</b> <i>(3D 빠른 실행 작업 표시줄 및 단일 열 클래식 시작 메뉴)</i><br/>
  <img src="screenshots/theme_win98_classic.jpg" width="82%" alt="Windows 98 Classic"/>
</p>

---

## 📦 다운로드 에디션 안내 (포터블 `.exe` 및 설치형 `.msi`)

| 패키지 유형 | 파일 이름 | 설명 |
| :--- | :--- | :--- |
| **전체판 포터블 (`.exe`)** | `WindowsClassicThemeCenter_Full_x64.exe` | 무설치 단일 실행 파일 (15종 테마, 3대 엔진, 10개 국어 팩, **38장의 2K/4K 고화질 리메이크 배경화면** 포함). |
| **경량판 포터블 (`.exe`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe` | 배경화면 제외 경량판 (약 20 MB). 테마 전환 시 현재 바탕화면 배경을 그대로 유지합니다. |
| **전체판 설치형 (`.msi`)** | `WindowsClassicThemeCenter_Full_x64.msi` | 표준 Windows Installer 패키지 (시작 메뉴/바탕화면 바로가기, 덮어쓰기 업그레이드 및 표준 제거 지원). |
| **경량판 설치형 (`.msi`)** | `WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi` | 표준 Windows Installer (`.msi`) 패키지 — 배경화면 제외 경량판. |

---

## ✨ 주요 특징

1. **15종 1:1 정밀 복원 클래식 테마**: `Vista Aero`, `Win7 Aero`, `Vista Basic`, `Longhorn 4074`, `Win8.1 Metro`, `WinXP 전 시리즈`, `Server 2003 Silver`, `Win2000`, `WinMe`, `Win98`, `Win95`.
2. **작업 표시줄 스타일 및 배율 독립 설정**: 아이콘만 / 간결한 텍스트 / 클래식 버튼 스타일 및 `120% (2K 기본값)` 배율, 다중 모니터 동기화 지원 (자동 시작 기본 꺼짐).
3. **10개 국어 자동 감지 및 영어 폴백**: OS 언어를 자동 인식하여 UI와 플러그인에 동기화하며, 해당 언어 팩이 없는 플러그인은 자동으로 영어로 표시됩니다.
4. **상위 플러그인 업데이트 자동 반영 및 배포**: GitHub Actions가 상위 3개 플러그인의 신규 릴리스를 감지하여 커스텀 테마를 유지한 채 `.exe`와 `.msi`를 자동 빌드·배포합니다.

---

## 🎨 배경화면 리렌더링 및 저작권 안내

전체판(Full Edition)에 포함된 모든 클래식 스타일 배경화면은 현대적인 2K / 4K 고해상도 디스플레이에 맞춰 **재드로잉 및 고화질 리렌더링된 이미지**이며, 원본 시각 디자인과 각 운영체제의 상표 및 저작권은 해당 운영체제 저작권자(**Microsoft**, **Apple**, **Canonical** 등)에게 귀속됩니다. 비상업적 데스크톱 커스터마이징 및 학습 목적으로만 제공됩니다.

---

## 🙏 오픈소스 출처 및 감사의 글

| 구성 요소 | 개발자 | 라이선스 | 공식 저장소 |
| :--- | :--- | :--- | :--- |
| **RetroBar** | `dremin` | MIT License | https://github.com/dremin/RetroBar |
| **Open-Shell** | `Open-Shell Team` | MIT License | https://github.com/Open-Shell/Open-Shell-Menu |
| **DWMBlurGlass** | `Maplespe` | LGPL-3.0 License | https://github.com/Maplespe/DWMBlurGlass |
