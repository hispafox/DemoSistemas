# Requisitos

Lo que tiene que haber en el equipo para lanzar el proyecto después de clonarlo. El script `.\scripts\preparar.ps1` lo comprueba todo y dice qué falta.

## Imprescindible

| Programa | Versión | Para qué | De dónde |
|---|---|---|---|
| SDK de .NET | 10.0 | Compilar y lanzar los servidores MCP. Incluye ASP.NET Core 10 | <https://dotnet.microsoft.com/download/dotnet/10.0> |
| Node.js | 22.22.2 o posterior de la rama 22, o 24.15 o posterior | El panel web. Incluye npm | <https://nodejs.org> |
| PowerShell | 7 o posterior | Los scripts. El que trae Windows es el 5.1 y no sirve | <https://aka.ms/powershell> |
| Git | Cualquiera reciente | Clonar el repositorio | <https://git-scm.com> |
| Claude Code | Reciente | Los agentes. Vale la aplicación de escritorio o la de terminal, con una cuenta que tenga acceso | <https://code.claude.com/docs> |

Si ya tienes un SDK de .NET más nuevo, compila igual, pero hace falta también el entorno de ejecución de ASP.NET Core 10.

## Certificado de desarrollo

La API del panel va por HTTPS con el certificado de desarrollo de .NET. Se crea una vez por equipo, y Windows pide confirmación:

```powershell
dotnet dev-certs https --trust
```

## Puertos

| Puerto | Qué lo usa |
|---|---|
| 5000 (HTTP) | Los servidores MCP, para Claude |
| 5001 (HTTPS) | La API, para el panel |
| 5173 (HTTP) | El panel web |

Todo escucha solo en `localhost`. Claude se conecta por HTTP porque no siempre acepta el certificado de desarrollo.

## Lo que no hace falta

- **Base de datos:** se usa SQLite, que es un archivo y se crea solo.
- **Docker o la nube:** todo corre en el equipo.
- **Claves de API:** los servidores no llaman a ningún modelo. Quien usa Claude es cada persona, con su cuenta.

## Librerías principales

Se descargan solas con `preparar.ps1`. Están aquí por si hay que revisarlas.

| Parte | Librería | Versión |
|---|---|---|
| Servidor | `ModelContextProtocol.AspNetCore` | 2.4.1 |
| Servidor | `Microsoft.EntityFrameworkCore.Sqlite` | 10.0 |
| Panel | React | 19.3 |
| Panel | Vite | 8.4 |
| Panel | TypeScript | 7.0 |
| Panel | `react-markdown` y `remark-gfm` | 10.1 y 4.0 |

Está probado en Windows 11. En Linux y macOS debería funcionar con PowerShell 7, pero no se ha comprobado, y `iniciar.ps1` abre ventanas nuevas de un modo propio de Windows.
