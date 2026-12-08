# DiskPro

**English** · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

Windows C: drive cleanup tool with preview-before-delete

**2.0.0** · A C: drive cleanup tool for Windows 10 / 11. Native WPF UI. The rule is: preview first, confirm next, prefer Recycle Bin, and keep logs.

*总览 / Dashboard*

*垃圾清理 / Junk cleanup*

*聊天软件专清 / Chat-app cleanup*

*设置 / Settings*

- Lists files and sizes first and runs only after confirmation; the Recycle Bin is the default destination.
- Critical system directories are hard-protected.
- Modules include junk cleanup, large files, duplicates, uninstall, startup items, space analysis, settings, and logs (see the source README).
- Light/dark themes and a fully Chinese UI. The manifest requests administrator rights (UAC).

- .NET 8
- WPF（`net8.0-windows`）
- Solution: DiskPro.sln

Source is at the repository root. This repository does not include installers. On Windows:

## Screenshots

![Dashboard](docs/screenshots/01-dashboard.png)

*Dashboard*

![Junk cleanup](docs/screenshots/02-junk.png)

*Junk cleanup*

![Chat-app cleanup](docs/screenshots/04-chat.png)

*Chat-app cleanup*

![Settings](docs/screenshots/18-settings.png)

*Settings*

## Features

- Lists files and sizes first and runs only after confirmation; the Recycle Bin is the default destination.
- Critical system directories are hard-protected.
- Modules include junk cleanup, large files, duplicates, uninstall, startup items, space analysis, settings, and logs (see the source README).
- Light/dark themes and a fully Chinese UI. The manifest requests administrator rights (UAC).

## Requirements

- .NET 8
- WPF (`net8.0-windows`)
- Solution: `DiskPro.sln`

## Installation

Source is at the repository root. This repository does not include installers. On Windows:

```bash
dotnet build DiskPro.sln -c Release
dotnet run --project src/DiskPro.App/DiskPro.App.csproj
```
Requires Windows and the .NET 8 SDK. The app may prompt for UAC. Ignore release exe paths from older notes that are not in this repository.

## Tech stack

- .NET 8
- WPF（net8.0-windows）
- Solution: DiskPro.sln

## Contributing

Issues and pull requests are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md). Please report security issues privately as described in [SECURITY.md](SECURITY.md), and follow [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) when participating.

## Security

Please report vulnerabilities privately via [GitHub Security Advisories](https://github.com/gatesenman/diskpro/security/advisories/new). Do not open public issues for security reports. See [SECURITY.md](SECURITY.md).

## License

This project is licensed under the MIT license. See the [LICENSE](LICENSE) file for details.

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

