# Administración

Cómo se hace cada tarea de mantenimiento. Las rutas son desde la raíz del repositorio.

- [Crear un departamento](#crear-un-departamento)
- [Añadir una persona o cambiar su clave](#añadir-una-persona-o-cambiar-su-clave)
- [Crear un tipo de documento o cambiar quién da el conforme](#crear-un-tipo-de-documento-o-cambiar-quién-da-el-conforme)
- [Crear o cambiar una skill](#crear-o-cambiar-una-skill)
- [Publicar una actualización de los plugins](#publicar-una-actualización-de-los-plugins)
- [Activar o desactivar una herramienta](#activar-o-desactivar-una-herramienta)
- [Consultar el registro](#consultar-el-registro)
- [Copiar, restaurar o reiniciar los datos](#copiar-restaurar-o-reiniciar-los-datos)
- [Cambiar los puertos](#cambiar-los-puertos)
- [Pasar a un entorno real](#pasar-a-un-entorno-real)

La configuración está en dos archivos de `servidor/src/Agentes.Servidor`:

| Archivo | Qué tiene |
|---|---|
| `appsettings.json` | Departamentos y tipos de documento |
| `appsettings.Development.json` | Personas y claves de la demostración |

Después de cambiar cualquiera de los dos, para el servidor y vuelve a lanzarlo.

## Crear un departamento

Ejemplo con **compras**, que leerá la placa y tendrá que dar su conforme. El identificador va en minúsculas y sin acentos.

1. **Dalo de alta en el servidor.** En `appsettings.json`, añádelo a `Departamentos`:

   ```json
   { "Id": "compras", "Nombre": "Compras" }
   ```

   Y en `Documentos`, ponlo en `Dependen` de los documentos que tenga que aprobar:

   ```json
   { "Tipo": "placa-conectores", "Nombre": "Placa y conectores", "Dueno": "electronica", "Dependen": [ "mecanica", "software", "produccion", "compras" ] }
   ```

2. **Añade al menos una persona**, en `appsettings.Development.json`:

   ```json
   { "Nombre": "Lucía Ferrer", "Departamento": "compras", "ClaveAgente": "demo-agente-compras", "ClavePanel": "demo-panel-compras" }
   ```

3. **Crea su carpeta** copiando la estructura de otro:

   ```powershell
   New-Item -ItemType Directory compras/.claude/.claude-plugin, compras/.claude/skills, compras/.claude/agents
   (Get-Content software/.mcp.json -Raw).Replace('demo-agente-software', 'demo-agente-compras') | Set-Content compras/.mcp.json
   Copy-Item software/CLAUDE.md compras/CLAUDE.md
   ```

   Abre `compras/CLAUDE.md` y reescríbelo: de qué documentos es dueño, de cuáles depende y sus reglas propias.

4. **Conviértelo en plugin.** Crea `compras/.claude/.claude-plugin/plugin.json`:

   ```json
   {
     "name": "compras",
     "description": "Procedimientos de compras",
     "dependencies": ["base-ingenieria"]
   }
   ```

   Y añádelo al catálogo, en `.claude-plugin/marketplace.json`:

   ```json
   { "name": "compras", "source": "./compras/.claude", "description": "Procedimientos de compras" }
   ```

5. **Actualiza el reparto** en `.claude/skills/documentos-interfaz/SKILL.md`, que es lo que leen los agentes. La tabla tiene que decir lo mismo que `appsettings.json`.

6. **Compruébalo:**

   ```powershell
   claude plugin validate compras/.claude
   .\scripts\probar.ps1
   .\scripts\iniciar.ps1
   ```

   La persona nueva tiene que aparecer en la entrada del panel. Abre Claude en `compras` y pregúntale qué tiene pendiente.

Las versiones que ya estuvieran en revisión necesitarán también el conforme del departamento nuevo.

## Añadir una persona o cambiar su clave

En `Personas`, dentro de `appsettings.Development.json`. Cada una tiene dos claves distintas:

| Clave | Dónde se usa | Qué permite |
|---|---|---|
| `ClaveAgente` | En `.mcp.json` o en la variable `AGENTES_CLAVE` | Consultar, redactar y enviar encargos |
| `ClavePanel` | La usa el panel al elegir persona | Además, dar conformes, pedir cambios y liberar |

Tienen que ser diferentes: es lo que impide que un agente decida por su persona. Con `"Admin": true`, la persona puede activar y desactivar herramientas.

Si cambias la `ClaveAgente` de un departamento, cámbiala también en el `.mcp.json` de su carpeta.

## Crear un tipo de documento o cambiar quién da el conforme

1. En `Documentos`, dentro de `appsettings.json`, añade o cambia la línea. `Tipo` es el identificador, `Dueno` quien lo redacta y `Dependen` quienes dan el conforme.
2. Haz el mismo cambio en la tabla de `.claude/skills/documentos-interfaz/SKILL.md`.
3. Revisa los `CLAUDE.md` de los departamentos afectados.

No borres un tipo que ya tenga documentos guardados: dejarían de poder leerse.

## Crear o cambiar una skill

Una skill es una carpeta con un archivo `SKILL.md`. Primero decide dónde va:

| Quién la usa | Dónde va |
|---|---|
| Un solo departamento | `<departamento>/.claude/skills/` |
| Dos o más | `.claude/skills/`, en la raíz. Pasa a formar parte de `base-ingenieria` |
| Un solo producto | `.claude/skills/` de la carpeta de ese producto |

Nunca la copies de un departamento a otro: acabarían siendo distintas.

1. Crea la carpeta y el archivo, por ejemplo `software/.claude/skills/documento-senales/SKILL.md`. Toma como modelo [documento-carcasa](../mecanica/.claude/skills/documento-carcasa/SKILL.md).
2. Cuida la `description`: es lo que lee Claude para decidir si la usa. Di qué hace y con qué frases se pide.
3. Añade casos de prueba en `evals/`, como los de las skills que ya hay. Cada uno tiene una petición y las condiciones que debe cumplir la respuesta.
4. Comprueba el formato con `claude plugin validate software/.claude`.
5. Abre una sesión nueva en la carpeta del departamento y pruébala con una petición normal, sin nombrar la skill.

Los casos de prueba se pueden ejecutar con `claude plugin eval software/.claude`. Lanza modelos de verdad, así que consume uso de tu cuenta.

## Publicar una actualización de los plugins

1. Haz el cambio, compruébalo y súbelo a la rama `main` en GitHub. Los plugins no llevan número de versión: cada commit es una versión nueva.
2. Quien los tenga instalados en la carpeta de un producto los actualiza así, y reinicia Claude:

   ```powershell
   claude plugin marketplace update ingenieria
   claude plugin update software@ingenieria --scope project
   ```

Quien trabaje dentro de este repositorio solo tiene que hacer `git pull` y abrir una sesión nueva.

## Activar o desactivar una herramienta

En el panel, en **Servidores MCP**, con una persona administradora. En la demostración es Nerea Solís.

El efecto es inmediato para todos los departamentos. Un agente que ya estuviera conectado puede seguir viéndola en su lista hasta que reconecte desde `/mcp`, pero al usarla recibirá un error.

## Consultar el registro

En el panel, en **Registro**, están las últimas 200 acciones: quién, desde su agente o desde el panel, qué y con qué resultado. La casilla «Solo lo que el servidor ha rechazado» es la forma más rápida de ver quién intenta algo que no le corresponde.

El registro completo está en la tabla `Registro` de la base de datos.

## Copiar, restaurar o reiniciar los datos

Todo está en `servidor/src/Agentes.Servidor/bd/agentes.db`. Hazlo siempre con el servidor parado.

| Para… | Haz esto |
|---|---|
| Copiar | Copia la carpeta `bd` a otro sitio |
| Restaurar | Sustituye la carpeta `bd` por la copia |
| Volver a los datos de ejemplo | `.\scripts\iniciar.ps1 -Reiniciar`. **Borra todo lo que haya** |
| Empezar sin datos de ejemplo | Deja vacío `CarpetaDemo` en `appsettings.Development.json` y reinicia con `-Reiniciar` |

Para cambiar los datos de ejemplo, edita `demo`. Los documentos se llaman `<tipo>-<producto>-v<N>.md`, y su estado y su fecha se leen de la tabla del principio.

## Cambiar los puertos

Hay que cambiarlos en todos estos sitios:

| Puerto | Dónde |
|---|---|
| 5000 | `servidor/src/Agentes.Servidor/Properties/launchSettings.json`, los `.mcp.json` de los cinco departamentos, `.claude/.mcp.json`, `panel/src/vistas/Servidores.tsx`, `scripts/iniciar-servidor.ps1`, `scripts/iniciar.ps1` y el test que comprueba los `.mcp.json` |
| 5001 | `launchSettings.json` y `panel/vite.config.ts` |
| 5173 | `panel/vite.config.ts`, `scripts/iniciar-panel.ps1` y `scripts/iniciar.ps1` |

## Pasar a un entorno real

**Tal como está, no se puede poner en una red.** Las claves son públicas, porque están en el repositorio, y el panel deja entrar como cualquiera sin contraseña. Antes hay que:

1. **Cambiar las claves por la identidad de la empresa**, por ejemplo Entra ID. Se sustituye la clase `AutenticacionPorClave`; el resto del servidor solo conoce a la persona, su departamento y si entra por su agente o por el panel. Esa última distinción hay que conservarla. Entra ID no admite el registro automático de clientes MCP, así que cuenta con registrar el cliente a mano, y pruébalo lo primero.
2. **Publicarlo en modo `Production`.** Así desaparece la lista de personas del panel. No subas `appsettings.Development.json`.
3. **Servirlo solo por HTTPS**, con un certificado de verdad, y poner su dirección en `AllowedHosts` y en los `.mcp.json`.
4. **Elegir la base de datos.** SQLite aguanta un equipo pequeño en un solo servidor. Para más, cambia el proveedor de Entity Framework y añade migraciones: ahora la base de datos se crea entera la primera vez, y un cambio en las tablas obliga a empezar de cero.
5. **Hacer copias de seguridad**, también del registro.
6. **Restringir los catálogos de plugins** a los de la empresa con `strictKnownMarketplaces`, en los ajustes gestionados de Claude Code.
