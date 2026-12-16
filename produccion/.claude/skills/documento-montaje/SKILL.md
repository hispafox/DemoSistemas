---
name: documento-montaje
description: Redacta o actualiza el documento de interfaz "Montaje y carga de firmware" de un producto, con la secuencia, los útiles, los pares de apriete y la programación. Úsala siempre que haya que crear, completar o cambiar las instrucciones de montaje, o comprobar si un cambio de placa, carcasa o firmware afecta a la línea, aunque solo se pida "ha salido la carcasa nueva", "cambia el par de la tapa" o "cómo se monta el S300".
---

# Documento de montaje y carga de firmware

Es lo que sigue quien monta, sin tiempo para interpretar. Cada paso se tiene que poder hacer en ese momento, con un útil y un valor concretos. Un par inventado rompe una junta o la deja abierta, y el fallo aparece cuando el equipo ya está en casa del cliente.

## Pasos

1. **Mira si ya hay una versión** de `montaje-firmware` de ese producto, donde indica la skill `documentos-interfaz`.
   - Si no hay ninguna, crea la versión 1 a partir de `assets/plantilla.md`.
   - Si la hay, parte de la más alta y crea la siguiente. No toques la anterior: alguien puede estar montando con ella.

2. **Lee los documentos liberados de ese producto**: `placa-conectores`, `carcasa-refrigeracion`, `versiones-compatibles` y `plan-pruebas`. Apunta en la cabecera las versiones usadas. Las instrucciones salen solo de versiones liberadas. Si te piden preparar el montaje de una que está en revisión, hazlo, pero dilo en "Avisos".

3. **Rellena con esos documentos y con lo que te han dado.** Cada par, conector y versión de firmware lleva su origen. Una operación por paso.

4. **Marca lo que falta.** Escribe `Pendiente` en su sitio y añádelo a la tabla de pendientes. Cuenta como falta "el par de siempre" o "como en el otro modelo": pide el valor y de dónde sale. Los pares de apriete los fija mecánica; si no están en su documento, pregúntaselos. Si propones un valor, ponlo como pregunta en esa tabla, no como dato.

   La tabla la leen otros departamentos, así que tiene que ser corta. Pon primero lo que impide montar y junta lo que se pregunta a la vez.

5. **Comprueba que se puede montar así.**
   - Los pares, la junta y los tornillos coinciden con el documento de carcasa.
   - El conector de carga es el que dice el documento de la placa.
   - La combinación de firmware, placa y carcasa está aprobada para fabricar en `versiones-compatibles`.
   - Cada prueba del plan que se hace a todas las unidades tiene su paso, con el mismo límite.
   - El orden es posible. Recorre la secuencia y pregúntate en cada paso si lo que hay que tocar sigue accesible: con la tapa cerrada no se llega a un conector interior, y lo que va debajo de la placa se coloca antes que ella.

   Si algo no encaja, explícalo en "Avisos" y no corrijas el dato ni cambies el orden por tu cuenta: propón la solución y que decida una persona. Si falta un dato o un documento para comprobarlo, dilo.

6. **Deja el estado en `Borrador`.** Siempre, aunque te pidan liberarlo o la línea esté esperando: necesita los conformes de mecánica, software y calidad, y la versión la libera una persona de calidad. Mientras tanto se monta con la liberada.

7. **Guarda** con `guardar_borrador`. Si no tienes el servidor, en `documentos/montaje-firmware-<producto>-v<N>.md`, con el producto en minúsculas. No lo envíes a revisión hasta que te lo pidan.

## Al actualizar

En "Cambios" pon solo lo que cambia, con el valor anterior, el nuevo y a quién afecta. El resto se conserva igual.

- Pares, junta, tornillos u orden de montaje: mecánica.
- Conector o modo de carga, y versión del firmware: software.
- Comprobaciones en la línea: calidad.

Si el cambio obliga a otro departamento a tocar su documento, no lo edites tú: redacta el mensaje para pedírselo y ofrece enviarlo como encargo.

## Qué responder

El documento y su versión, si ya se puede montar con él y con cuál se monta mientras tanto, los avisos, los pendientes con a quién preguntar y qué departamentos tienen que dar su conforme. Si procede, los mensajes para los demás. Sin repetir el documento.
