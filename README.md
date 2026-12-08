# Pingui Pro 2.0

![Versión](https://img.shields.io/badge/versión-2.0-blue)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![C#](https://img.shields.io/badge/lenguaje-C%23-239120)
![Plataforma](https://img.shields.io/badge/plataforma-Windows-0078D6)

## Descripción

Pingui Pro es una aplicación de escritorio desarrollada para facilitar las tareas de diagnóstico, administración y soporte técnico de equipos dentro de una red corporativa.

Su objetivo es centralizar herramientas de consulta y acceso remoto en una única interfaz moderna, intuitiva y eficiente, reduciendo los tiempos operativos del personal de soporte.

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

| Tecnología | Propósito |
|---|---|
| C# | Lenguaje de programación |
| .NET 10 | Plataforma de desarrollo |
| Avalonia UI | Interfaz gráfica |
| AXAML | Diseño de interfaces |
| System.DirectoryServices | Consultas a Active Directory |
| System.Net.NetworkInformation | Diagnóstico de conectividad |
| System.Text.Json | Persistencia de configuración |
| Git y GitHub | Control de versiones |

## Arquitectura del proyecto

```text
PinguiPro/
├── Assets/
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

## Requisitos

### Para ejecutar la aplicación

- Windows de 64 bits.
- Acceso a la red corporativa correspondiente.
- Permisos necesarios para las consultas y acciones remotas.
- PsExec disponible para utilizar dicha funcionalidad.

La versión publicada es autónoma y no requiere instalar .NET por separado.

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

- Exportación de resultados a CSV.
- Filtros por estado de conectividad.
- Indicadores estadísticos de consultas.
- Historial de consultas.
- Cancelación de consultas en curso.
- Personalización de la interfaz.

## Autor

**Facundo Mesa**

Desarrollador de Pingui Pro.

---

Pingui Pro 2.0 — Diagnóstico y administración de equipos.