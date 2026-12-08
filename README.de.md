# DiskPro

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · **Deutsch** · [Português](README.pt.md) · [Русский](README.ru.md)

Windows-C:-Laufwerk-Bereinigungswerkzeug mit Vorschau vor dem Löschen

**2.0.0** · Ein Bereinigungswerkzeug für Laufwerk C unter Windows 10 / 11. Native WPF-Oberfläche. Die Regel lautet: zuerst Vorschau, dann Bestätigung, den Papierkorb bevorzugen und Protokolle behalten.

*Übersicht / Dashboard*

*Müllbereinigung / Junk cleanup*

*Chat-App-Bereinigung / Chat-app cleanup*

*Einstellungen / Settings*

- Listet zuerst Dateien und Größen auf und läuft erst nach Bestätigung; das Standardziel ist der Papierkorb.
- Kritische Systemverzeichnisse sind fest geschützt.
- Module umfassen Müllbereinigung, große Dateien, Duplikate, Deinstallation, Startelemente, Speicheranalyse, Einstellungen und Protokolle (siehe das Quell-README).
- Helle/dunkle Themen und eine vollständig chinesische Oberfläche. Das Manifest fordert Administratorrechte (UAC).

- .NET 8
- WPF (`net8.0-windows`)
- Lösung: `DiskPro.sln`

Der Quellcode liegt im Wurzelverzeichnis des Repositories. Dieses Repository enthält keine Installer. Unter Windows:

## Screenshots

![Dashboard](docs/screenshots/01-dashboard.png)

*Dashboard*

![Bereinigung von Überflüssigem](docs/screenshots/02-junk.png)

*Bereinigung von Überflüssigem*

![Bereinigung der Chat-App](docs/screenshots/04-chat.png)

*Bereinigung der Chat-App*

![Einstellungen](docs/screenshots/18-settings.png)

*Einstellungen*

## Funktionen

- Listet zuerst Dateien und Größen auf und läuft erst nach Bestätigung; der Papierkorb ist das Standardziel.
- Kritische Systemverzeichnisse sind fest geschützt.
- Zu den Modulen gehören Bereinigung von Überflüssigem, große Dateien, Duplikate, Deinstallation, Startelemente, Speicheranalyse, Einstellungen und Protokolle (siehe das Quellen-README).
- Helle/dunkle Themen und eine vollständig chinesische Oberfläche. Das Manifest fordert Administratorrechte (UAC).

## Voraussetzungen

- .NET 8
- WPF (`net8.0-windows`)
- Lösung: `DiskPro.sln`

## Installation

Der Quellcode liegt im Wurzelverzeichnis des Repositories. Dieses Repository enthält keine Installer. Unter Windows:

```bash
dotnet build DiskPro.sln -c Release
dotnet run --project src/DiskPro.App/DiskPro.App.csproj
```
Windows und das .NET-8-SDK sind erforderlich. Die App kann UAC anfordern. Ignorieren Sie Release-exe-Pfade aus älteren Notizen, die in diesem Repository nicht vorhanden sind.

## Technik

- .NET 8
- WPF (net8.0-windows)
- Lösung: DiskPro.sln

## Mitwirken

Issues und Pull Requests sind willkommen. Siehe [CONTRIBUTING.md](CONTRIBUTING.md). Falls [SECURITY.md](SECURITY.md) vorhanden ist, melden Sie Sicherheitsprobleme vertraulich gemäß dieser Datei, und halten Sie sich beim Mitwirken an [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md).

## Lizenz

Dieses Repository enthält keine LICENSE-Datei; die Lizenz ist daher nicht angegeben.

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

