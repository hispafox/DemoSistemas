---
name: documento-carcasa
description: Redacta o actualiza el documento de interfaz "Carcasa y refrigeración" de un producto, el que electrónica usa para colocar la placa y producción para montar. Úsala siempre que haya que crear, completar o cambiar datos de la carcasa que otros departamentos necesitan (volumen interior, taladros, aberturas de conectores, límites térmicos, junta, IP o material), aunque solo se pida "pásale las medidas a electrónica" o "actualiza la junta".
---

# Documento de carcasa y refrigeración

Electrónica coloca la placa con este documento y producción monta con él. Los dos se fían de cada número, así que un valor inventado acaba en una placa que no entra. Un hueco señalado cuesta una pregunta.

## Pasos

1. **Mira si ya hay una versión** de `carcasa-refrigeracion` de ese producto, donde indica la skill `documentos-interfaz`.
   - Si no hay ninguna, crea la versión 1 a partir de `assets/plantilla.md`.
   - Si la hay, parte de la más alta y crea la siguiente. No toques la anterior: alguien puede estar trabajando con ella.

2. **Rellena con lo que te han dado.** Copia los valores tal cual, con su unidad, e indica de dónde sale cada uno (persona, plano, correo, versión anterior). Longitudes en mm, temperaturas en °C y potencias en W.

   La "altura admitida" es el límite que fija mecánica para los componentes, no lo que mide hoy el más alto: ese dato es de electrónica y va en la cuenta de "Avisos". Si nadie ha fijado el límite, es un pendiente.

3. **Marca lo que falta.** Escribe `Pendiente` en su sitio y añádelo a la tabla de pendientes, con a quién preguntar. Esto incluye tolerancias, referencias ambiguas ("a 5 mm del borde": ¿de la placa o de la carcasa?) y valores habituales que nadie ha confirmado. Si propones uno, ponlo como pregunta en esa tabla, no como dato.

   La tabla la lee otro departamento, así que tiene que ser corta. Pon primero lo que impide trabajar a electrónica o a producción, junta en una fila lo que se pregunta a la vez (todas las tolerancias, por ejemplo) y deja fuera los detalles que solo importan dentro de mecánica: esos van en tu respuesta.

4. **Comprueba que los números encajan.** Usa la skill `comprobar-encaje` (plugin `base-ingenieria`) para la placa. Mira además que los taladros y las aberturas caen dentro de las medidas de la carcasa.

   Si algo no encaja, escribe la cuenta en "Avisos" y no corrijas el dato: la decisión es de una persona. Si falta un dato para comprobarlo, dilo.

5. **Deja el estado en `Borrador`.** Siempre, aunque te pidan liberarlo: necesita los conformes de electrónica y producción, y la versión la libera una persona de calidad. Explícalo en una frase y entrega el borrador.

6. **Guarda** con `guardar_borrador`. Si no tienes el servidor, en `documentos/carcasa-refrigeracion-<producto>-v<N>.md`, con el producto en minúsculas. No lo envíes a revisión hasta que te lo pidan.

## Al actualizar

En "Cambios" pon solo lo que cambia, con el valor anterior y el nuevo. El resto se conserva igual. Si el cambio deja en duda otro dato (subir el IP puede exigir otra junta u otro par de apriete), añádelo a pendientes.

## Qué responder

El documento y su versión, los avisos, los pendientes con a quién preguntar, y qué departamentos tienen que dar su conforme. Sin repetir el documento.
