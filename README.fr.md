# DiskPro

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · **Français** · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

Outil de nettoyage du lecteur C: Windows avec aperçu avant suppression

**2.0.0** · Un outil de nettoyage du lecteur C pour Windows 10 / 11. Interface WPF native. La règle est : d'abord prévisualiser, puis confirmer, préférer la Corbeille et conserver les journaux.

*Vue d'ensemble / Dashboard*

*Nettoyage des déchets / Junk cleanup*

*Nettoyage des applications de discussion / Chat-app cleanup*

*Réglages / Settings*

- Énumère d'abord les fichiers et les tailles et ne s'exécute qu'après confirmation ; la destination par défaut est la Corbeille.
- Les répertoires système critiques sont durement protégés.
- Les modules comprennent le nettoyage des déchets, les gros fichiers, les doublons, la désinstallation, les éléments de démarrage, l'analyse de l'espace, les réglages et les journaux (voir le README source).
- Thèmes clair/sombre et interface entièrement en chinois. Le manifeste demande des droits d'administrateur (UAC).

- .NET 8
- WPF (`net8.0-windows`)
- Solution : `DiskPro.sln`

Les sources sont à la racine du dépôt. Ce dépôt ne contient pas d'installeurs. Sous Windows :

## Captures d'écran

![Tableau de bord](docs/screenshots/01-dashboard.png)

*Tableau de bord*

![Nettoyage des indésirables](docs/screenshots/02-junk.png)

*Nettoyage des indésirables*

![Nettoyage de l'application de discussion](docs/screenshots/04-chat.png)

*Nettoyage de l'application de discussion*

![Paramètres](docs/screenshots/18-settings.png)

*Paramètres*

## Fonctionnalités

- Dresse d'abord la liste des fichiers et des tailles et ne s'exécute qu'après confirmation ; la Corbeille est la destination par défaut.
- Les répertoires système critiques sont protégés de façon stricte.
- Les modules comprennent le nettoyage des indésirables, les gros fichiers, les doublons, la désinstallation, les éléments de démarrage, l'analyse de l'espace, les paramètres et les journaux (voir le README source).
- Thèmes clair/sombre et une IU entièrement en chinois. Le manifeste demande des droits d'administrateur (UAC).

## Prérequis

- .NET 8
- WPF (`net8.0-windows`)
- Solution : `DiskPro.sln`

## Installation

Les sources sont à la racine du dépôt. Ce dépôt ne contient pas d'installeurs. Sous Windows :

```bash
dotnet build DiskPro.sln -c Release
dotnet run --project src/DiskPro.App/DiskPro.App.csproj
```
Windows et le SDK .NET 8 sont requis. L'application peut demander l'UAC. Ignorez les chemins d'exe de versions issus de notes plus anciennes qui ne sont pas dans ce dépôt.

## Pile technique

- .NET 8
- WPF (net8.0-windows)
- Solution : DiskPro.sln

## Contribution

Les issues et les pull requests sont les bienvenues. Voir [CONTRIBUTING.md](CONTRIBUTING.md). Si [SECURITY.md](SECURITY.md) existe, signalez les problèmes de sécurité en privé selon ce document, et respectez [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) lorsque vous participez.

## Licence

Ce dépôt n'inclut pas de fichier LICENSE ; la licence n'est donc pas spécifiée.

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

