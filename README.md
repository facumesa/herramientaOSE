\<p align="center">
&#x20; \<img src="Assets/PinguiPro.png" alt="Pingui Pro" width="130">
\</p>

\<h1 align="center">Pingui Pro 2.0\</h1>

\<p align="center">
&#x20; Herramienta de diagnóstico y administración de equipos en red.
\</p>

\<p align="center">
&#x20; \<img src="[https://img.shields.io/badge/Versión-2.0-blue](https://img.shields.io/badge/Versión-2.0-blue)">
&#x20; \<img src="[https://img.shields.io/badge/.NET-10-512BD4](https://img.shields.io/badge/.NET-10-512BD4)">
&#x20; \<img src="[https://img.shields.io/badge/Lenguaje-C%23-239120](https://img.shields.io/badge/Lenguaje-C%23-239120)">
&#x20; \<img src="[https://img.shields.io/badge/Plataforma-Windows-0078D6](https://img.shields.io/badge/Plataforma-Windows-0078D6)">
&#x20; \<img src="[https://img.shields.io/badge/UI-Avalonia-8B44AC](https://img.shields.io/badge/UI-Avalonia-8B44AC)">
\</p>

\<p align="center">
&#x20; \<a href="[https://github.com/facumesa/herramientaOSE/releases/latest](https://github.com/facumesa/herramientaOSE/releases/latest)">
&#x20;   \<img src="[https://img.shields.io/badge/Descargar-Pingui%20Pro-2563EB?style=for-the-badge&logo=windows](https://img.shields.io/badge/Descargar-Pingui%20Pro-2563EB?style=for-the-badge\&logo=windows)" alt="Descargar Pingui Pro">
&#x20; \</a>
\</p>

---

## Descripción

Pingui Pro es una aplicación de escritorio desarrollada para facilitar las tareas de diagnóstico, administración y soporte técnico de equipos dentro de una red corporativa.

Su objetivo es centralizar herramientas de consulta y acceso remoto en una única interfaz moderna, intuitiva y eficiente, reduciendo los tiempos operativos del personal de soporte.

## Capturas de pantalla

### Consulta individual

Permite consultar el estado de un equipo, su dirección IP, los usuarios conectados y su unidad organizativa en Active Directory, además de acceder a herramientas de administración remota.

\<p align="center">
&#x20; \<img src="docs/screenshots/Interfaz Pingui Pro en modo oscuro-1.png" alt="Consulta individual" width="900">
\</p>

### Consulta múltiple

Permite consultar varios equipos simultáneamente, visualizar sus resultados y ejecutar acciones mediante un menú contextual.

\<p align="center">
&#x20; \<img src="docs/screenshots/Pantalla de consulta múltiple de Pingui Pro-2.png" alt="Consulta múltiple" width="900">
\</p>

### Configuración

Permite personalizar el rendimiento de la aplicación, los tiempos de espera, la resolución DNS y la ubicación de herramientas externas.

\<p align="center">
&#x20; \<img src="docs/screenshots/configuracion.png" alt="Configuración" width="900">
\</p>

*Las imágenes de consulta individual y múltiple son recreaciones demostrativas con datos ficticios para proteger la confidencialidad de la infraestructura corporativa.*

## Funcionalidades

### Consulta individual

- Búsqueda por nombre de equipo, número identificador o dirección IP.
- Verificación de conectividad mediante ICMP.
- Resolución de nombres mediante DNS.
- Identificación de usuarios con sesiones iniciadas.
- Consulta de unidades organizativas (OU) en Active Directory.
- Identificación del estado del equipo.

### Consulta múltiple

- Consulta simultánea de múltiples equipos.
- Procesamiento concurrente configurable.
- Visualización de resultados en una tabla interactiva.
- Indicador de progreso en tiempo real.
- Ordenamiento de resultados por columnas.
- Menú contextual con acciones rápidas.

### Herramientas de acceso remoto

- Escritorio remoto (RDP).
- Acceso al recurso administrativo C$.
- PsExec.
- PowerShell remoto.
- Query User.
- Consulta mediante consola CMD.

### Configuración

- Cantidad de consultas simultáneas.
- Tiempo de espera de Ping.
- Tiempo de espera de Query User.
- Reintentos de resolución DNS.
- Ruta personalizada de PsExec.
- Persistencia local de preferencias.

## Tecnologías utilizadas

| Tecnología                    | Propósito                     |
| ----------------------------- | ----------------------------- |
| C#                            | Lenguaje de programación      |
| .NET 10                       | Plataforma de desarrollo      |
| Avalonia UI                   | Interfaz gráfica              |
| AXAML                         | Diseño de interfaces          |
| System.DirectoryServices      | Consultas a Active Directory  |
| System.Net.NetworkInformation | Diagnóstico de conectividad   |
| System.Text.Json              | Persistencia de configuración |
| Git y GitHub                  | Control de versiones          |

## Arquitectura del proyecto

```text
PinguiPro/
├── Assets/
├── docs/
│   └── screenshots/
├── Models/
├── Services/
├── ViewModels/
├── Views/
├── App.axaml
├── App.axaml.cs
├── Program.cs
├── ViewLocator.cs
├── PinguiPro.csproj
├── app.manifest
└── README.md
```

El proyecto separa la interfaz gráfica, los modelos de datos y los servicios encargados de la lógica de diagnóstico y administración.

## Descarga e instalación

1. Acceder a la sección [Releases](https://github.com/facumesa/herramientaOSE/releases/latest).
2. Descargar el archivo `PinguiPro.exe`.
3. Ejecutar la aplicación.

La aplicación es portable y autónoma. No requiere instalación ni disponer de .NET previamente.

## Requisitos

### Para ejecutar la aplicación

- Windows de 64 bits.
- Acceso a la red correspondiente.
- Permisos necesarios para las consultas y acciones remotas.
- PsExec disponible para utilizar dicha funcionalidad.
- Acceso a Active Directory para consultar unidades organizativas.

### Para desarrollo

- .NET SDK 10.
- Visual Studio o Visual Studio Code.

## Compilación

```bash
dotnet restore
dotnet build
dotnet run
```

## Publicación

Para generar un ejecutable autónomo para Windows de 64 bits:

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:PublishTrimmed=false -p:DebugType=None -p:DebugSymbols=false -o ./Publicacion
```

## Seguridad

La aplicación utiliza las herramientas y mecanismos de autenticación disponibles en Windows, respetando los permisos del usuario que la ejecuta.

No proporciona elevación automática de privilegios ni sustituye los controles de acceso de la infraestructura corporativa.

Su utilización está destinada exclusivamente a tareas de soporte y administración autorizadas.

## Mejoras futuras

- [ ] Exportación de resultados a CSV.
- [ ] Filtros por estado de conectividad.
- [ ] Indicadores estadísticos de consultas.
- [ ] Historial de consultas.
- [ ] Cancelación de consultas en curso.
- [ ] Personalización de la interfaz.

## Autor

**Facundo Mesa**

Desarrollador de Pingui Pro.

---

\<p align="center">   \<img src="Assets/PinguiPro.png" alt="Pingui Pro" width="45">   \<br>   \<b>Pingui Pro 2.0\</b>   \<br>   Diagnóstico y administración de equipos. \</p>
