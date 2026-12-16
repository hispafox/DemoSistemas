# Agentes de ingeniería

Cinco departamentos (mecánica, electrónica, software, calidad y producción) trabajan cada uno con su agente de Claude. Comparten documentos y se pasan encargos a través de dos servidores MCP, y las decisiones las toman las personas en un panel web.

Es una demostración: los datos son inventados y la identidad va con claves de ejemplo. Antes de usarlo de verdad, lee [cómo pasar a un entorno real](docs/administracion.md#pasar-a-un-entorno-real).

La propuesta de arquitectura, con diagramas, está publicada en <https://claude.ai/artifact/XoKFnE1gMRuTUkgWpY1f1E>.

## Ponerlo en marcha

En PowerShell 7, la primera vez:

```powershell
git clone https://github.com/hispafox/DemoSistemas.git
cd DemoSistemas
.\scripts\preparar.ps1
```

Y cada vez que quieras lanzarlo:

```powershell
.\scripts\iniciar.ps1
```

Se abren dos ventanas, la del servidor y la del panel, y el navegador en <http://localhost:5173>. Después abre Claude Code en la carpeta de un departamento, por ejemplo `mecanica`, y pregúntale algo.

## Documentación

| Si quieres… | Lee |
|---|---|
| Saber qué hay que instalar en el equipo | [Requisitos](docs/requisitos.md) |
| Saber qué hace cada script y cómo arrancarlo | [Scripts](docs/scripts.md) |
| Instalarlo, conectar un departamento o instalar plugins | [Instalación](docs/instalacion.md) |
| Usarlo desde tu departamento, con peticiones de ejemplo | [Guía de usuario](docs/guia-usuario.md) |
| Crear un departamento, añadir personas, cambiar documentos o skills | [Administración](docs/administracion.md) |
| Entender cómo está hecho | [Arquitectura](docs/arquitectura.md) |
| Enseñarlo en diez minutos | [Demo: mecánica consulta a software](docs/demo-mecanica-software.md) |
| Enseñarlo completo, en media hora | [Demo: el cambio de un conector](docs/demo-cambio-conector.md) |

## Qué hay en cada carpeta

| Carpeta | Contenido |
|---|---|
| `mecanica`, `electronica`, `software`, `calidad`, `produccion` | Una por departamento: instrucciones (`CLAUDE.md`), conexión a los servidores (`.mcp.json`) y skills (`.claude`) |
| `.claude` | Lo que comparten todos: el plugin `base-ingenieria` |
| `.claude-plugin` | El catálogo de plugins |
| `servidor` | Los dos servidores MCP y la API del panel, en .NET 10 |
| `panel` | El panel web, en React, Vite y TypeScript |
| `demo` | Documentos y encargos de ejemplo del producto S200 |
| `scripts` | Scripts de PowerShell para preparar, lanzar y probar |
