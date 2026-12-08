# DiskPro

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · **日本語** · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

削除前プレビュー付きの Windows C: ドライブ整理ツール

**2.0.0** · Windows 10 / 11 向けの C ドライブ掃除ツール。ネイティブ WPF UI。方針は：まずプレビュー、次に確認、ごみ箱を優先し、ログを残すことです。

*総覧 / Dashboard*

*ごみ掃除 / Junk cleanup*

*チャットソフト専用掃除 / Chat-app cleanup*

*設定 / Settings*

- まずファイルとサイズを一覧し、確認後にだけ実行します。既定の行き先はごみ箱です。
- 重要なシステムディレクトリは硬く保護されています。
- モジュールにはごみ掃除、大きなファイル、重複、アンインストール、スタートアップ項目、容量分析、設定、ログがあります（ソース README を参照）。
- ライト / ダークテーマと完全な中国語 UI。マニフェストは管理者権限（UAC）を要求します。

- .NET 8
- WPF（`net8.0-windows`）
- ソリューション：`DiskPro.sln`

ソースはリポジトリのルートにあります。本リポジトリにインストーラーは含まれません。Windows では：

## スクリーンショット

![ダッシュボード](docs/screenshots/01-dashboard.png)

*ダッシュボード*

![不要ファイルの整理](docs/screenshots/02-junk.png)

*不要ファイルの整理*

![チャットアプリの整理](docs/screenshots/04-chat.png)

*チャットアプリの整理*

![設定](docs/screenshots/18-settings.png)

*設定*

## 機能

- まずファイルとサイズを一覧し、確認後にだけ実行します。既定の行き先はごみ箱です。
- 重要なシステムディレクトリは強く保護されます。
- モジュールには不要ファイルの整理、大きなファイル、重複、アンインストール、スタートアップ項目、容量分析、設定、ログがあります（ソース README を参照）。
- ライト / ダークテーマと完全な中国語 UI。マニフェストは管理者権限（UAC）を要求します。

## 動作環境

- .NET 8
- WPF（`net8.0-windows`）
- ソリューション：`DiskPro.sln`

## インストール

ソースはリポジトリのルートにあります。本リポジトリにインストーラーは含まれません。Windows では：

```bash
dotnet build DiskPro.sln -c Release
dotnet run --project src/DiskPro.App/DiskPro.App.csproj
```
Windows と .NET 8 SDK が必要です。アプリは UAC を求めることがあります。このリポジトリにない、古いメモのリリース exe パスは無視してください。

## 技術スタック

- .NET 8
- WPF（net8.0-windows）
- ソリューション：DiskPro.sln

## 貢献

Issue とプルリクエストを歓迎します。詳細は [CONTRIBUTING.md](CONTRIBUTING.md) を参照してください。 [SECURITY.md](SECURITY.md) がある場合は、その手順に従ってセキュリティ問題を非公開で報告し、参加時は [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) を守ってください。

## ライセンス

このリポジトリには LICENSE ファイルがなく、ライセンスは未指定です。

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

