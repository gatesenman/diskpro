# DiskPro

[English](README.md) · [简体中文](README.zh-CN.md) · **繁體中文** · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

DiskPro — Windows C 盤清理工具（先預覽後確認）

**2.0.0** · 面向 Windows 10 / 11 的 C 盤清理工具。原生 WPF 介面，原則是：先預覽、後確認、可回收、有日誌。

*總覽 / Dashboard*

*垃圾清理 / Junk cleanup*

*聊天軟體專清 / Chat-app cleanup*

*設定 / Settings*

- 先列出將要處理的文件與體積，確認後再執行；預設移入回收站。
- 系統關鍵目錄受硬性保護。
- 垃圾清理、大文件、重複文件、解除安裝、啓動項、空間分析、設定與日誌等模塊（見源碼 README）。
- 支持深色 / 淺色主題，介面全中文。程序清單聲明需要管理員權限（UAC）。

- .NET 8
- WPF（`net8.0-windows`）
- 解決方案：`DiskPro.sln`

源碼在倉庫根目錄。本倉庫不包含安裝包。在 Windows 上：

```bash
dotnet build DiskPro.sln -c Release
dotnet run --project src/DiskPro.App/DiskPro.App.csproj
```
需要 Windows 與 .NET 8 SDK。程序啓動時可能彈出 UAC。請忽略舊文檔中未包含在本倉庫的 release 可執行文件路徑。

歡迎通過 Issue 和 Pull Request 參與，詳見 [CONTRIBUTING.md](CONTRIBUTING.md)。安全問題請按 [SECURITY.md](SECURITY.md) 私下報告。參與時請遵守 [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md)。

本專案使用 MIT 授權條款。詳見 [LICENSE](LICENSE) 檔案。

## 介面截圖

![總覽](docs/screenshots/01-dashboard.png)

*總覽*

![垃圾清理](docs/screenshots/02-junk.png)

*垃圾清理*

![聊天軟體專清](docs/screenshots/04-chat.png)

*聊天軟體專清*

![設定](docs/screenshots/18-settings.png)

*設定*

## 功能特色

- 先列出將要處理的文件與體積，確認後再執行；預設移入回收站。
- 系統關鍵目錄受硬性保護。
- 垃圾清理、大文件、重複文件、解除安裝、啓動項、空間分析、設定與日誌等模塊（見源碼 README）。
- 支持深色 / 淺色主題，介面全中文。程序清單聲明需要管理員權限（UAC）。

## 執行環境

- .NET 8
- WPF（`net8.0-windows`）
- 解決方案：`DiskPro.sln`

## 安裝

源碼在倉庫根目錄。本倉庫不包含安裝包。在 Windows 上：

```bash
dotnet build DiskPro.sln -c Release
dotnet run --project src/DiskPro.App/DiskPro.App.csproj
```
需要 Windows 與 .NET 8 SDK。程序啓動時可能彈出 UAC。請忽略舊文檔中未包含在本倉庫的 release 可執行文件路徑。

## 技術棧

- .NET 8
- WPF（net8.0-windows）
- 解決方案：DiskPro.sln

## 貢獻

歡迎透過 Issue 和 Pull Request 參與，詳見 [CONTRIBUTING.md](CONTRIBUTING.md)。安全問題請按 [SECURITY.md](SECURITY.md) 私下回報。參與時請遵守 [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md)。

## 安全性

請透過 [GitHub Security Advisories](https://github.com/gatesenman/diskpro/security/advisories/new) 私下回報安全漏洞，不要在公開 Issue 中回報。詳見 [SECURITY.md](SECURITY.md)。

## 授權條款

本專案使用 MIT 授權條款。詳見 [LICENSE](LICENSE) 檔案。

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

