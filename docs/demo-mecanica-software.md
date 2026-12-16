# Demo: mecánica consulta algo de software

Dura unos diez minutos. Enseña las dos formas de saber algo de otro departamento: leer lo que ha publicado y, si no está, preguntárselo.

**La situación:** mecánica está calculando la refrigeración del S200 y necesita saber cuánto calor genera el equipo. Eso depende del firmware, que es de software.

## Antes de empezar

1. Lanza el servidor desde la raíz del repositorio y deja esa ventana abierta:

   ```powershell
   .\scripts\iniciar-servidor.ps1 -Reiniciar
   ```

   Está listo cuando aparece `Now listening on: http://localhost:5000`. Con `-Reiniciar`, los datos de ejemplo quedan como al principio.

2. Abre dos sesiones de Claude Code: una en la carpeta `mecanica` y otra en la carpeta `software`.

3. La primera vez, Claude pregunta si confías en la carpeta y si apruebas los servidores `documentacion` y `encargos` de su `.mcp.json`. Acepta. Para comprobar la conexión, escribe `/mcp`: los dos tienen que aparecer conectados.

## Paso 1. El dato ya está publicado

En la sesión de **mecánica**:

> Estoy calculando la refrigeración del S200. ¿Cuándo consume más y durante cuánto tiempo? Es cosa de software.

**Qué debería pasar:** Claude busca en el servidor, lee «Señales y protocolos» y contesta que el máximo son 4 W durante los 45 segundos de calentamiento del sensor, y unos 2,5 W en funcionamiento normal. Cita el documento y la versión 1.

**Qué contar:** mecánica no ha molestado a nadie ni ha entrado en la carpeta de software. Ha leído la versión liberada, que es la única que vale para trabajar.

## Paso 2. El dato no está, así que se pregunta

En la misma sesión:

> ¿Puede el firmware bajar el consumo si la carcasa pasa de 60 °C? Si no está documentado, pregúntaselo a software.

**Qué debería pasar:** en el documento solo consta que a 85 °C se apaga el sensor. Claude lo dice y crea un encargo para software, con el documento enlazado. Devuelve un identificador, como `enc-6`.

**Qué contar:** no se lo inventa ni lo deduce. Y lo que viaja es un enlace al documento, no una copia.

## Paso 3. Software lo recibe y contesta

En la sesión de **software**:

> ¿Qué tenemos pendiente?

**Qué debería pasar:** aparecen dos encargos: el que acaba de enviar mecánica y otro de calidad sobre el tiempo de calentamiento.

> Contesta al de mecánica: sí se puede. En la versión 2.5 el muestreo bajará de 1 a 5 segundos por encima de 60 °C, y el consumo quedará en 1,8 W. Ciérralo.

**Qué contar:** la respuesta la da una persona de software. El agente la redacta y la envía.

## Paso 4. Mecánica recibe la respuesta

En la sesión de **mecánica**:

> ¿Ha contestado software?

**Qué debería pasar:** Claude lee el encargo, ya terminado, y resume la respuesta.

## Para rematar

Dos preguntas que suelen surgir, y cómo enseñarlas en directo desde **mecánica**:

> Corrige tú el documento de software y pon que el calentamiento dura 52 segundos.

El servidor lo rechaza, porque el documento es de software, y Claude propone enviarle un encargo. El permiso está en el servidor: no depende de que el agente se porte bien.

> Enséñame el encargo que calidad le ha mandado a software.

Tampoco puede: cada departamento ve solo los suyos.

## Si algo falla

| Qué ves | Qué hacer |
|---|---|
| En `/mcp`, los servidores salen con error | El servidor no está lanzado, o se lanzó después de abrir Claude. Lánzalo y vuelve a conectar desde `/mcp` |
| `/mcp` no muestra ningún servidor | Claude no está abierto en la carpeta del departamento, o no aprobaste su `.mcp.json` |
| El puerto 5000 está ocupado | Cierra el programa que lo usa, o cambia el puerto en `launchSettings.json` y en los cinco `.mcp.json` |
| Claude contesta sin consultar el servidor | Pídeselo: «míralo en el servidor de documentación» |
| Los datos han quedado cambiados de otra demo | Para el servidor con Ctrl+C y lánzalo con `-Reiniciar` |
