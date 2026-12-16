# Arquitectura

La propuesta completa, con las alternativas que se valoraron y el porqué de cada decisión, está publicada aquí:

**<https://claude.ai/artifact/XoKFnE1gMRuTUkgWpY1f1E>**

El original está en el repositorio, en [`arquitectura-agentes-ingenieria.html`](../arquitectura-agentes-ingenieria.html). Este documento explica lo que hay construido.

## Las piezas

```mermaid
flowchart TB
  subgraph equipo["En el equipo de cada persona"]
    C["Claude, en la carpeta del departamento<br/>CLAUDE.md, skills y .mcp.json"]
    N["Navegador<br/>panel web"]
  end
  subgraph app["Una aplicación ASP.NET Core"]
    ID["Identidad por clave"]
    D["MCP Documentación<br/>/documentacion"]
    E["MCP Encargos<br/>/encargos"]
    A["API del panel<br/>/api"]
    R["Reglas: permisos, estados y conformes"]
    L["Registro de acciones"]
  end
  B[("SQLite")]
  C -->|"HTTP 5000, clave del agente"| ID
  N -->|"HTTPS 5001, clave de la persona"| ID
  ID --> D
  ID --> E
  ID --> A
  D --> R
  E --> R
  A --> R
  R --> B
  R --> L
  L --> B
```

Los dos servidores MCP son dos rutas de la misma aplicación. Cada una enseña solo sus herramientas, pero comparten base de datos: así, al enviar un documento a revisión se crean los encargos en la misma operación.

## Las decisiones que importan

**Las reglas están en el servidor.** El `CLAUDE.md` y las skills ayudan al agente a hacerlo bien; no son lo que impide que lo haga mal. Cada llamada comprueba quién es y qué puede hacer.

**Un agente no puede decidir por una persona.** Dar un conforme, pedir cambios y liberar no existen como herramientas MCP. Solo están en la API del panel, que no admite la clave de un agente.

**Los documentos se enlazan, no se copian.** Un encargo apunta a una versión concreta, y su contenido se lee siempre del mismo sitio.

**El servidor pone la versión y el estado.** Aunque el texto del documento diga otra cosa, esas dos filas se reescriben.

**Cambiar una versión en revisión anula sus conformes.** Nadie puede haber aprobado algo que no ha visto.

## El ciclo de una versión

```mermaid
stateDiagram-v2
  direction LR
  [*] --> Borrador
  state "En revisión" as Revision
  Borrador --> Revision: el dueño la envía
  Revision --> Borrador: se piden cambios
  Revision --> Borrador: el dueño la modifica
  Revision --> Liberada: calidad la libera
  Liberada --> Obsoleta: se libera la siguiente
  Obsoleta --> [*]
```

| Estado | Quién puede leerla |
|---|---|
| Borrador | Su dueño |
| En revisión | Su dueño, los que dan el conforme y calidad |
| Liberada | Todos |
| Obsoleta | Su dueño y calidad |

Los encargos tienen cinco estados: pendiente, en curso, falta información, terminado y rechazado. El estado lo cambia quien lo recibe. Si faltaba información y el remitente contesta, vuelve a pendiente. Los encargos de revisión se cierran solos.

## Herramientas de los servidores

| Servidor | Herramienta | Qué hace |
|---|---|---|
| Documentación | `buscar_documentos` | Lista las versiones que el departamento puede leer |
| Documentación | `leer_version` | Devuelve un documento. Sin número, el liberado |
| Documentación | `guardar_borrador` | Crea la versión siguiente o actualiza el borrador |
| Documentación | `enviar_a_revision` | Lo pasa a revisión y crea los encargos |
| Encargos | `listar_encargos` | Recibidos o enviados |
| Encargos | `leer_encargo` | Uno, con su conversación |
| Encargos | `crear_encargo` | Pide algo a otro departamento, con un documento enlazado |
| Encargos | `responder_encargo` | Contesta y, si lo ha recibido, cambia el estado |

El servidor no guarda sesiones: cada petición lleva todo lo que necesita. Está probado con clientes de las revisiones 2025-06-18, 2025-11-25 y 2026-07-28 de MCP.

## API del panel

Todas las rutas piden la clave de una persona, salvo `/api/personas` (solo en desarrollo) y `/salud`.

| Método y ruta | Qué hace |
|---|---|
| `GET /api/personas` | Personas de la demostración, para elegir con quién entrar |
| `GET /api/configuracion` | Departamentos y tipos de documento |
| `GET /api/versiones` · `GET /api/versiones/{id}` | Versiones que puede leer, y una con su contenido |
| `POST /api/versiones` | Sube un documento como borrador |
| `POST /api/versiones/{id}/revision` | Lo envía a revisión |
| `POST /api/versiones/{id}/conforme` | Da el conforme |
| `POST /api/versiones/{id}/cambios` | Pide cambios, con su motivo |
| `POST /api/versiones/{id}/liberar` | Libera la versión |
| `GET /api/encargos?recibidos=true` | Encargos recibidos o enviados |
| `POST /api/encargos/{id}/respuesta` | Responde |
| `GET /api/servidores` · `PUT /api/herramientas/{nombre}` | Herramientas, su uso, y activarlas o desactivarlas |
| `GET /api/registro` | Últimas 200 acciones |

Cuando una regla impide algo, responde 400 con la explicación en `detail`.

## Plugins

Cada carpeta `.claude` sirve para dos cosas. Dentro del repositorio, Claude la lee directamente. Desde fuera, se instala como plugin.

```mermaid
flowchart LR
  P["Carpeta de un producto<br/>.claude/settings.json"]
  subgraph dep["Plugins de departamento"]
    direction LR
    M["mecanica"]
    EL["electronica"]
    SW["software"]
    CA["calidad"]
    PR["produccion"]
  end
  B["base-ingenieria<br/>piezas comunes y conexión"]
  S["Servidores MCP"]
  P -->|"activa los que necesita"| dep
  dep -->|"dependen de"| B
  B -->|"se conecta a"| S
```

| Plugin | Skills |
|---|---|
| `base-ingenieria` | `documentos-interfaz`, `comprobar-encaje` |
| `mecanica` | `documento-carcasa` |
| `electronica` | `documento-placa` |
| `calidad` | `preparar-liberacion` |
| `software`, `produccion` | Ninguna todavía |

Un plugin lleva procedimientos y la conexión, no datos. Lo que comparten los departamentos está en el servidor.

## El código

| Carpeta | Contenido |
|---|---|
| `servidor/src/Agentes.Servidor/Servicios` | Las reglas. Es lo primero que hay que leer |
| `…/Mcp` | Las herramientas de los dos servidores, y cómo se reparten por rutas |
| `…/Panel` | La API del panel |
| `…/Seguridad` | La identidad |
| `…/Datos` | Las tablas y la carga de los datos de ejemplo |
| `servidor/tests` | Tests de las reglas, de los servidores con un cliente MCP real y de la API |
| `panel/src/vistas` | Una vista por sección del panel |

## Diferencias con la propuesta publicada

| La propuesta decía | Lo construido |
|---|---|
| `dar_conforme` y `liberar_version` como herramientas con confirmación | No son herramientas: se hacen en el panel |
| Producción solo ve versiones liberadas | Ve también las que están en revisión y necesitan su conforme |
| Identidad de empresa | Claves de ejemplo, a la espera de decidir con qué identidad se entra |
| Conexión con PDM, ECAD, Git y ERP | Sin hacer |
