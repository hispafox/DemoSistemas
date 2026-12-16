# Instalación

- [Ponerlo en marcha después de clonar](#ponerlo-en-marcha-después-de-clonar)
- [Lanzar, parar y reiniciar](#lanzar-parar-y-reiniciar)
- [Conectar un departamento](#conectar-un-departamento)
- [Instalar los plugins en la carpeta de un producto](#instalar-los-plugins-en-la-carpeta-de-un-producto)
- [Actualizar o quitar un plugin](#actualizar-o-quitar-un-plugin)
- [Si algo falla](#si-algo-falla)

## Ponerlo en marcha después de clonar

1. Instala lo que indica [Requisitos](requisitos.md).
2. Abre PowerShell 7 (`pwsh`) y ejecuta:

   ```powershell
   git clone https://github.com/hispafox/DemoSistemas.git
   cd DemoSistemas
   .\scripts\preparar.ps1
   ```

   Comprueba el equipo, compila el servidor y descarga las dependencias del panel. Si falta algo, dice qué es y cómo resolverlo; arréglalo y vuelve a ejecutarlo.

3. Lánzalo:

   ```powershell
   .\scripts\iniciar.ps1
   ```

La primera vez, el servidor crea su base de datos y carga los documentos y encargos de ejemplo de la carpeta `demo`.

## Lanzar, parar y reiniciar

| Quiero… | Comando |
|---|---|
| Lanzarlo todo | `.\scripts\iniciar.ps1` |
| Lanzarlo con los datos de ejemplo como al principio | `.\scripts\iniciar.ps1 -Reiniciar` |
| Lanzar solo los servidores MCP | `.\scripts\iniciar-servidor.ps1` |
| Lanzar solo el panel | `.\scripts\iniciar-panel.ps1` |
| Pararlo | Ctrl+C en cada ventana |
| Ejecutar los tests, con el servidor parado | `.\scripts\probar.ps1` |

Cada script está explicado en [Scripts](scripts.md). `-Reiniciar` borra la base de datos, con todo lo que se haya hecho desde la última vez. Los documentos de ejemplo no se pierden: están en `demo`.

## Conectar un departamento

Cada departamento ya tiene su conexión en el archivo `.mcp.json` de su carpeta. Solo hay que abrir Claude ahí.

1. Con el servidor en marcha, abre Claude Code en la carpeta del departamento:

   ```powershell
   cd mecanica
   claude
   ```

   En la aplicación de escritorio, elige esa misma carpeta al crear la sesión.

2. Acepta que confías en la carpeta y aprueba los servidores `documentacion` y `encargos`. Solo lo pregunta la primera vez.
3. Escribe `/mcp`. Los dos servidores tienen que aparecer conectados.
4. Haz una prueba:

   > ¿Qué documentos del S200 puedo leer?

Abre siempre la carpeta del departamento, no la raíz del repositorio. De ahí salen la identidad con la que entras, tus instrucciones y tus skills.

## Instalar los plugins en la carpeta de un producto

Dentro de este repositorio no hace falta instalar nada. Los plugins son para trabajar desde otro sitio, por ejemplo la carpeta del S300, con los procedimientos de uno o varios departamentos.

Hace falta que el comando `claude` funcione en la terminal. Desde la raíz del repositorio:

```powershell
.\scripts\instalar-departamento.ps1 -Carpeta C:\productos\s300 -Departamento software, calidad
```

El script hace tres cosas, que también puedes hacer a mano desde la carpeta del producto:

```powershell
claude plugin marketplace add hispafox/DemoSistemas
claude plugin install software@ingenieria --scope project
claude plugin install calidad@ingenieria --scope project
```

- El primer comando añade el catálogo `ingenieria`. Basta una vez por equipo.
- Cada `install` trae también `base-ingenieria`, con las piezas comunes y la conexión a los servidores.
- `--scope project` lo anota en `.claude/settings.json`, dentro de la carpeta del producto. Así queda escrito qué departamentos participan.

Falta decir quién eres. Los plugins leen tu clave de la variable `AGENTES_CLAVE`, que se guarda una sola vez:

```powershell
[Environment]::SetEnvironmentVariable('AGENTES_CLAVE', 'demo-agente-software', 'User')
```

Cierra y vuelve a abrir Claude para que la lea. Para comprobarlo, `/mcp` tiene que mostrar los dos servidores conectados y `/plugin` los plugins instalados.

Dos cosas a tener en cuenta:

- **Un plugin se instala entero.** Si dos departamentos necesitan la misma pieza, esa pieza va en `base-ingenieria`. Está explicado en [Administración](administracion.md#crear-o-cambiar-una-skill).
- **No instales los plugins en las carpetas de este repositorio.** Allí las skills ya se cargan, y las verías dos veces.

## Actualizar o quitar un plugin

Desde la carpeta del producto:

```powershell
claude plugin marketplace update ingenieria
claude plugin update software@ingenieria --scope project
```

Hay que reiniciar Claude para que se apliquen. Para quitar uno, y después las dependencias que se queden sin uso:

```powershell
claude plugin uninstall software@ingenieria --scope project
claude plugin prune
```

## Si algo falla

| Qué ves | Qué hacer |
|---|---|
| `preparar.ps1` no se ejecuta y habla de la versión | Estás en Windows PowerShell 5.1. Abre PowerShell 7 con `pwsh` |
| «La ejecución de scripts está deshabilitada» | Ejecuta `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned` |
| `address already in use` al lanzar el servidor | Ya hay uno en marcha, u otro programa usa el puerto. Mira cómo [cambiar los puertos](administracion.md#cambiar-los-puertos) |
| El panel dice que el servidor no responde | Lánzalo con `.\scripts\iniciar-servidor.ps1` |
| `/mcp` muestra los servidores con error | El servidor estaba parado cuando abriste Claude. Lánzalo y vuelve a conectar desde `/mcp` |
| `/mcp` no muestra ningún servidor | Claude no está en la carpeta de un departamento, o no aprobaste su `.mcp.json` |
| Error 401 al conectar desde la carpeta de un producto | Falta la variable `AGENTES_CLAVE`, o Claude se abrió antes de crearla |
| No compila y dice que un archivo está en uso | El servidor está en marcha. Páralo antes de compilar o de ejecutar los tests |
