# DiskPro

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · **Português** · [Русский](README.ru.md)

Ferramenta de limpeza da unidade C: do Windows com pré-visualização antes de apagar

**2.0.0** · Uma ferramenta de limpeza da unidade C para Windows 10 / 11. Interface WPF nativa. A regra é: primeiro pré-visualizar, depois confirmar, preferir a Reciclagem e guardar registos.

*Resumo / Dashboard*

*Limpeza de lixo / Junk cleanup*

*Limpeza de aplicações de conversa / Chat-app cleanup*

*Definições / Settings*

- Lista primeiro ficheiros e tamanhos e só corre após confirmação; o destino predefinido é a Reciclagem.
- Os diretórios críticos do sistema estão rigidamente protegidos.
- Os módulos incluem limpeza de lixo, ficheiros grandes, duplicados, desinstalação, itens de arranque, análise de espaço, definições e registos (ver o README de origem).
- Temas claro/escuro e uma interface completamente em chinês. O manifesto pede direitos de administrador (UAC).

- .NET 8
- WPF (`net8.0-windows`)
- Solução: `DiskPro.sln`

O código está na raiz do repositório. Este repositório não inclui instaladores. No Windows:

## Capturas de ecrã

![Painel](docs/screenshots/01-dashboard.png)

*Painel*

![Limpeza de indesejados](docs/screenshots/02-junk.png)

*Limpeza de indesejados*

![Limpeza da aplicação de conversação](docs/screenshots/04-chat.png)

*Limpeza da aplicação de conversação*

![Definições](docs/screenshots/18-settings.png)

*Definições*

## Funcionalidades

- Lista primeiro os ficheiros e tamanhos e só é executado após confirmação; a Reciclagem é o destino predefinido.
- Os diretórios críticos do sistema estão protegidos de forma estrita.
- Os módulos incluem limpeza de indesejados, ficheiros grandes, duplicados, desinstalação, itens de arranque, análise de espaço, definições e registos (ver o README do código).
- Temas claro/escuro e uma IU completamente em chinês. O manifesto pede direitos de administrador (UAC).

## Requisitos

- .NET 8
- WPF (`net8.0-windows`)
- Solução: `DiskPro.sln`

## Instalação

O código está na raiz do repositório. Este repositório não inclui instaladores. No Windows:

```bash
dotnet build DiskPro.sln -c Release
dotnet run --project src/DiskPro.App/DiskPro.App.csproj
```
É necessário o Windows e o SDK do .NET 8. A aplicação pode pedir UAC. Ignore caminhos de exe de versões de notas antigas que não estejam neste repositório.

## Stack tecnológica

- .NET 8
- WPF (net8.0-windows)
- Solução: DiskPro.sln

## Contribuir

Issues e pull requests são bem-vindos. Consulte [CONTRIBUTING.md](CONTRIBUTING.md). Se existir [SECURITY.md](SECURITY.md), reporte problemas de segurança em privado conforme esse ficheiro, e siga [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) ao participar.

## Licença

Este repositório não inclui um ficheiro LICENSE, pelo que a licença não está especificada.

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

