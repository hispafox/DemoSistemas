---
name: documento-placa
description: Redacta o actualiza el documento de interfaz "Placa y conectores" de un producto, el que mecánica usa para la carcasa, software para el firmware y producción para montar. Úsala siempre que haya que crear, completar o cambiar datos de la placa que otros departamentos necesitan (contorno, grosor, taladros, alturas de componentes, conectores, patillaje, alimentación o potencia), aunque solo se pida "cambiamos el conector", "pásale el patillaje a software" o "¿qué mide la placa?".
---

# Documento de placa y conectores

Tres departamentos trabajan con este documento: mecánica abre los huecos de la carcasa, software asigna los pines y producción monta y programa. Un pin equivocado puede quemar una placa, así que un hueco señalado siempre es mejor que un valor supuesto.

## Pasos

1. **Mira si ya hay una versión** de `placa-conectores` de ese producto, donde indica la skill `documentos-interfaz`.
   - Si no hay ninguna, crea la versión 1 a partir de `assets/plantilla.md`.
   - Si la hay, parte de la más alta y crea la siguiente. No toques la anterior: alguien puede estar trabajando con ella.

2. **Lee lo que han publicado los demás sobre ese producto**, si existe: `carcasa-refrigeracion`, de mecánica, y `senales-protocolos`, de software.

   Usa la última versión liberada. Si hay un borrador posterior, menciónalo. Apunta en la cabecera con qué versión has trabajado y mide las posiciones desde el mismo origen que la carcasa.

3. **Rellena con lo que te han dado.** Copia los valores tal cual, con su unidad, e indica de dónde sale cada uno. Longitudes en mm, tensiones en V, corrientes en A y potencias en W.

4. **Marca lo que falta.** Escribe `Pendiente` en su sitio y añádelo a la tabla de pendientes. Cuenta como falta "el patillaje de siempre", "como en la otra placa" o un pin sin señal asignada: pide la referencia concreta. Si propones un valor, ponlo como pregunta en esa tabla, no como dato.

   La tabla la leen otros departamentos, así que tiene que ser corta. Pon primero lo que les impide trabajar, junta en una fila lo que se pregunta a la vez (todas las tolerancias, por ejemplo) y deja para tu respuesta los detalles que solo importan dentro de electrónica.

5. **Comprueba que todo encaja.**
   - Cada conector tiene tantas filas de patillaje como pines, sin números repetidos ni de más.
   - Ningún pin del microcontrolador se usa para dos señales.
   - Conectores y taladros caen dentro del contorno.
   - La placa cabe en la carcasa: usa la skill `comprobar-encaje` (plugin `base-ingenieria`).

   Si algo no encaja, escribe la cuenta en "Avisos" y no corrijas el dato: la decisión es de una persona. Si falta un dato o un documento para comprobarlo, dilo.

6. **Deja el estado en `Borrador`.** Siempre, aunque te pidan liberarlo: necesita los conformes de mecánica, software y producción, y la versión la libera una persona de calidad.

7. **Guarda** con `guardar_borrador`. Si no tienes el servidor, en `documentos/placa-conectores-<producto>-v<N>.md`, con el producto en minúsculas. No lo envíes a revisión hasta que te lo pidan.

## Al actualizar

En "Cambios" pon solo lo que cambia, con el valor anterior, el nuevo y a quién afecta:

- Contorno, taladros, alturas o posición de un conector: mecánica y producción.
- Patillaje o pines del microcontrolador: software y producción.
- Potencia o dónde se concentra el calor: mecánica.

El resto se conserva igual. Si el cambio obliga a otro departamento a tocar su documento, no lo edites tú: redacta el mensaje para pedírselo y ofrece enviarlo como encargo.

## Qué responder

El documento y su versión, los avisos, los pendientes con a quién preguntar, qué departamentos tienen que dar su conforme y, si procede, los mensajes para ellos. Sin repetir el documento.
