# DiskPro

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · **Español** · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Русский](README.ru.md)

Herramienta de limpieza de la unidad C: de Windows con vista previa antes de borrar

**2.0.0** · Una herramienta de limpieza de la unidad C para Windows 10 / 11. Interfaz WPF nativa. La regla es: primero previsualizar, luego confirmar, preferir la Papelera de reciclaje y conservar registros.

*Resumen / Dashboard*

*Limpieza de basura / Junk cleanup*

*Limpieza de aplicaciones de chat / Chat-app cleanup*

*Ajustes / Settings*

- Primero enumera archivos y tamaños y solo se ejecuta tras la confirmación; el destino predeterminado es la Papelera de reciclaje.
- Los directorios críticos del sistema están protegidos de forma estricta.
- Los módulos incluyen limpieza de basura, archivos grandes, duplicados, desinstalación, elementos de inicio, análisis de espacio, ajustes y registros (véase el README de origen).
- Temas claro/oscuro e interfaz completamente en chino. El manifiesto solicita derechos de administrador (UAC).

- .NET 8
- WPF (`net8.0-windows`)
- Solución: `DiskPro.sln`

El código está en la raíz del repositorio. Este repositorio no incluye instaladores. En Windows:

## Capturas de pantalla

![Panel](docs/screenshots/01-dashboard.png)

*Panel*

![Limpieza de elementos no deseados](docs/screenshots/02-junk.png)

*Limpieza de elementos no deseados*

![Limpieza de la aplicación de chat](docs/screenshots/04-chat.png)

*Limpieza de la aplicación de chat*

![Ajustes](docs/screenshots/18-settings.png)

*Ajustes*

## Funciones

- Enumera primero los archivos y tamaños y se ejecuta solo tras la confirmación; la Papelera es el destino por defecto.
- Los directorios críticos del sistema están protegidos de forma estricta.
- Los módulos incluyen limpieza de no deseados, archivos grandes, duplicados, desinstalación, elementos de inicio, análisis de espacio, ajustes y registros (véase el README del código).
- Temas claro/oscuro y una IU completamente en chino. El manifiesto solicita derechos de administrador (UAC).

## Requisitos

- .NET 8
- WPF (`net8.0-windows`)
- Solución: `DiskPro.sln`

## Instalación

El código está en la raíz del repositorio. Este repositorio no incluye instaladores. En Windows:

```bash
dotnet build DiskPro.sln -c Release
dotnet run --project src/DiskPro.App/DiskPro.App.csproj
```
Se requiere Windows y el SDK de .NET 8. La aplicación puede solicitar UAC. Ignore las rutas de exe de versiones de notas antiguas que no estén en este repositorio.

## Stack tecnológico

- .NET 8
- WPF (net8.0-windows)
- Solución: DiskPro.sln

## Contribuir

Se aceptan incidencias y solicitudes de incorporación. Consulte [CONTRIBUTING.md](CONTRIBUTING.md). Si existe [SECURITY.md](SECURITY.md), informe los problemas de seguridad en privado según ese documento, y siga [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) al participar.

## Licencia

Este repositorio no incluye un archivo LICENSE, por lo que la licencia no está especificada.
