# DiskPro

[English](README.md) · **简体中文** · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

DiskPro — Windows C 盘清理工具（先预览后确认）

**2.0.0** · 面向 Windows 10 / 11 的 C 盘清理工具。原生 WPF 界面，原则是：先预览、后确认、可回收、有日志。

*总览 / Dashboard*

*垃圾清理 / Junk cleanup*

*聊天软件专清 / Chat-app cleanup*

*设置 / Settings*

- 先列出将要处理的文件与体积，确认后再执行；默认移入回收站。
- 系统关键目录受硬性保护。
- 垃圾清理、大文件、重复文件、卸载、启动项、空间分析、设置与日志等模块（见源码 README）。
- 支持深色 / 浅色主题，界面全中文。程序清单声明需要管理员权限（UAC）。

- .NET 8
- WPF（`net8.0-windows`）
- 解决方案：`DiskPro.sln`

源码在仓库根目录。本仓库不包含安装包。在 Windows 上：

```bash
dotnet build DiskPro.sln -c Release
dotnet run --project src/DiskPro.App/DiskPro.App.csproj
```
需要 Windows 与 .NET 8 SDK。程序启动时可能弹出 UAC。请忽略旧文档中未包含在本仓库的 release 可执行文件路径。

欢迎通过 Issue 和 Pull Request 参与，详见 [CONTRIBUTING.md](CONTRIBUTING.md)。安全问题请按 [SECURITY.md](SECURITY.md) 私下报告。参与时请遵守 [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md)。

本项目使用 MIT 许可证。详见 [LICENSE](LICENSE) 文件。

## 界面截图

![总览](docs/screenshots/01-dashboard.png)

*总览*

![垃圾清理](docs/screenshots/02-junk.png)

*垃圾清理*

![聊天软件专清](docs/screenshots/04-chat.png)

*聊天软件专清*

![设置](docs/screenshots/18-settings.png)

*设置*

## 功能特性

- 先列出将要处理的文件与体积，确认后再执行；默认移入回收站。
- 系统关键目录受硬性保护。
- 垃圾清理、大文件、重复文件、卸载、启动项、空间分析、设置与日志等模块（见源码 README）。
- 支持深色 / 浅色主题，界面全中文。程序清单声明需要管理员权限（UAC）。

## 运行环境

- .NET 8
- WPF（`net8.0-windows`）
- 解决方案：`DiskPro.sln`

## 安装

源码在仓库根目录。本仓库不包含安装包。在 Windows 上：

```bash
dotnet build DiskPro.sln -c Release
dotnet run --project src/DiskPro.App/DiskPro.App.csproj
```
需要 Windows 与 .NET 8 SDK。程序启动时可能弹出 UAC。请忽略旧文档中未包含在本仓库的 release 可执行文件路径。

## 技术栈

- .NET 8
- WPF（net8.0-windows）
- 解决方案：DiskPro.sln

## 贡献

欢迎通过 Issue 和 Pull Request 参与，详见 [CONTRIBUTING.md](CONTRIBUTING.md)。安全问题请按 [SECURITY.md](SECURITY.md) 私下报告。参与时请遵守 [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md)。

## 安全

请通过 [GitHub Security Advisories](https://github.com/gatesenman/diskpro/security/advisories/new) 私下报告安全漏洞，不要在公开 Issue 中报告。详见 [SECURITY.md](SECURITY.md)。

## 许可证

本项目使用 MIT 许可证。详见 [LICENSE](LICENSE) 文件。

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

