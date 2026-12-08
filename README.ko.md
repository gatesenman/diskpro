# DiskPro

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · **한국어** · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

삭제 전 미리보기가 있는 Windows C: 드라이브 정리 도구

**2.0.0** · Windows 10 / 11용 C 드라이브 정리 도구. 네이티브 WPF UI. 규칙은 먼저 미리 보고, 다음에 확인하고, 휴지통을 우선하며, 로그를 남기는 것입니다.

*개요 / Dashboard*

*정크 정리 / Junk cleanup*

*채팅 앱 전용 정리 / Chat-app cleanup*

*설정 / Settings*

- 먼저 파일과 크기를 나열하고 확인 후에만 실행합니다. 기본 대상은 휴지통입니다.
- 핵심 시스템 디렉터리는 단단히 보호됩니다.
- 모듈에는 정크 정리, 큰 파일, 중복, 제거, 시작 항목, 공간 분석, 설정, 로그가 있습니다(소스 README를 보세요).
- 밝은/어두운 테마와 완전한 중국어 UI. 매니페스트는 관리자 권한(UAC)을 요청합니다.

- .NET 8
- WPF(`net8.0-windows`)
- 솔루션: `DiskPro.sln`

소스는 저장소 루트에 있습니다. 이 저장소에는 설치 프로그램이 포함되지 않습니다. Windows에서는:

## 스크린샷

![대시보드](docs/screenshots/01-dashboard.png)

*대시보드*

![불필요 파일 정리](docs/screenshots/02-junk.png)

*불필요 파일 정리*

![채팅 앱 정리](docs/screenshots/04-chat.png)

*채팅 앱 정리*

![설정](docs/screenshots/18-settings.png)

*설정*

## 기능

- 먼저 파일과 크기를 나열하고 확인 후에만 실행합니다. 기본 대상은 휴지통입니다.
- 중요한 시스템 디렉터리는 강력히 보호됩니다.
- 모듈에는 불필요 파일 정리, 큰 파일, 중복, 제거, 시작 항목, 공간 분석, 설정, 로그가 있습니다(소스 README를 보세요).
- 밝은/어두운 테마와 완전한 중국어 UI. 매니페스트는 관리자 권한(UAC)을 요청합니다.

## 요구 사항

- .NET 8
- WPF(`net8.0-windows`)
- 솔루션: `DiskPro.sln`

## 설치

소스는 저장소 루트에 있습니다. 이 저장소에는 설치 프로그램이 포함되지 않습니다. Windows에서는:

```bash
dotnet build DiskPro.sln -c Release
dotnet run --project src/DiskPro.App/DiskPro.App.csproj
```
Windows와 .NET 8 SDK가 필요합니다. 앱이 UAC를 요청할 수 있습니다. 이 저장소에 없는 이전 메모의 릴리스 exe 경로는 무시하세요.

## 기술 스택

- .NET 8
- WPF(net8.0-windows)
- 솔루션: DiskPro.sln

## 기여

이슈와 풀 리퀘스트를 환영합니다. 자세한 내용은 [CONTRIBUTING.md](CONTRIBUTING.md)를 참고하세요. [SECURITY.md](SECURITY.md)가 있으면 그 안내에 따라 보안 문제를 비공개로 보고하고, 참여 시 [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md)를 지켜 주세요.

## 라이선스

이 저장소에는 LICENSE 파일이 없어 라이선스가 지정되지 않았습니다.

## 版本检查与更新

- **当前版本**：见本仓库 `package.json` / `VERSION` / 应用关于对话框中的版本号。
- **检查最新版**：打开 [GitHub Releases](https://github.com/gatesenman/diskpro/releases/latest)，或在桌面应用中使用 **帮助 → 检查更新…**（若提供）。
- **在线更新**：桌面安装版可从关于/帮助入口下载最新 Release 安装包并打开安装；库与 CLI 请使用对应包管理器或 `git pull` 后按文档重新安装。
- **命令行检查（可选）**：

```bash
curl -s https://api.github.com/repos/gatesenman/diskpro/releases/latest | python3 -c "import sys,json; d=json.load(sys.stdin); print(d.get('tag_name'), d.get('html_url'))"
```

## 版权说明

Copyright © 2026 gaosichun540（ken · https://x.com/gaosichun540）

