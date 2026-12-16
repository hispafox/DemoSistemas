---
name: documento-senales
description: Redacta o actualiza el documento de interfaz "Señales y protocolos" de un producto, el que electrónica usa para la placa y calidad para las pruebas. Úsala siempre que haya que crear, completar o cambiar lo que otros departamentos necesitan saber del firmware (uso de los pines, buses, mensajes, tiempos de arranque, consumo por fase o protecciones), también a partir del código, aunque solo se pida "hemos movido un pin", "el mensaje pasa a 48 bytes" o "sacamos la 2.5".
---

# Documento de señales y protocolos

Los demás no ven el código: lo que sepan del firmware sale de aquí. Electrónica comprueba los pines, calidad escribe sus pruebas con estos tiempos y mecánica calcula el calor con estos consumos. Un dato desactualizado les hace trabajar sobre un equipo que ya no existe.

## Pasos

1. **Mira si ya hay una versión** de `senales-protocolos` de ese producto, donde indica la skill `documentos-interfaz`.
   - Si no hay ninguna, crea la versión 1 a partir de `assets/plantilla.md`.
   - Si la hay, parte de la más alta y crea la siguiente. No toques la anterior: alguien puede estar trabajando con ella.

2. **Lee `placa-conectores` de ese producto**, de electrónica. Usa la última versión liberada y apúntala en la cabecera. Si hay otra en revisión, menciónalo. El patillaje lo fija ese documento; aquí se cuenta para qué se usa cada pin.

3. **Rellena con lo que te han dado.** Si te dan el código, saca los datos de ahí y cita archivo y línea. Si el código y lo que te han dicho no coinciden, es un aviso: no elijas tú. Indica siempre la versión del firmware.

4. **Marca lo que falta.** Escribe `Pendiente` en su sitio y añádelo a la tabla de pendientes. En una protección falta siempre algo si no se sabe las tres cosas: cuándo salta, qué hace y cómo se recupera. Si propones un valor, ponlo como pregunta en esa tabla, no como dato.

   La tabla la leen otros departamentos, así que tiene que ser corta. Pon primero lo que les impide trabajar, junta lo que se pregunta a la vez y deja para tu respuesta los detalles que solo importan dentro de software.

5. **Comprueba que todo encaja.**
   - Cada señal está en el mismo pin, y en el mismo sentido, que en el documento de la placa. Ningún pin se usa para dos cosas.
   - Cada señal que la placa lleva al microcontrolador tiene su uso, o dice que no se usa.
   - Los mensajes caben en el bus. Ocupación de cada uno = bytes × bits por byte ÷ velocidad ÷ periodo. Cuenta los bits de arranque y de parada: con 8 bits, sin paridad y una parada, son 10 por byte. Escribe el total. Por encima del 100 % es imposible, y si el documento ya daba una cifra, actualízala.
   - El consumo de cada fase no pasa del máximo que declara la placa.

   Si algo no encaja, escribe la cuenta en "Avisos" y no corrijas el dato: la decisión es de una persona. Si falta un dato o un documento para comprobarlo, dilo.

6. **Deja el estado en `Borrador`.** Siempre, aunque te pidan liberarlo: necesita los conformes de electrónica y calidad, y la versión la libera una persona de calidad.

7. **Guarda** con `guardar_borrador`. Si no tienes el servidor, en `documentos/senales-protocolos-<producto>-v<N>.md`, con el producto en minúsculas. No lo envíes a revisión hasta que te lo pidan.

## Al actualizar

En "Cambios" pon solo lo que cambia, con el valor anterior, el nuevo y a quién afecta. El resto se conserva igual.

- Uso o posición de un pin: electrónica.
- Mensajes, tiempos y protecciones: calidad, que los tiene en el plan de pruebas.
- Consumo o temperatura: electrónica, calidad y también mecánica, que no da su conforme pero calcula con ellos.
- Versión del firmware: calidad, por las versiones compatibles, y producción, que lo carga.

Si el cambio obliga a otro departamento a tocar su documento, no lo edites tú: redacta el mensaje para pedírselo y ofrece enviarlo como encargo.

## Qué responder

El documento y su versión, los avisos, los pendientes con a quién preguntar, qué departamentos tienen que dar su conforme y, si procede, los mensajes para los demás. Sin repetir el documento.
