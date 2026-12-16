---
name: documentos-interfaz
description: Reparto, nombres, estados y reglas de los documentos de interfaz entre mecánica, electrónica, software, calidad y producción. Úsala antes de crear, cambiar, revisar, aprobar o liberar cualquiera de ellos, cuando haya que pedir un cambio a otro departamento, o para saber de quién es un documento y a quién afecta.
---

# Documentos de interfaz

Son lo que un departamento necesita saber de otro. Cada uno tiene un único dueño. Reparto propuesto, pendiente de validar.

| Documento | Archivo | Dueño | Dependen de él |
|---|---|---|---|
| Placa y conectores | `placa-conectores` | Electrónica | Mecánica, software, producción |
| Carcasa y refrigeración | `carcasa-refrigeracion` | Mecánica | Electrónica, producción |
| Señales y protocolos | `senales-protocolos` | Software | Electrónica, calidad |
| Plan de pruebas | `plan-pruebas` | Calidad | Mecánica, electrónica, software, producción |
| Versiones compatibles | `versiones-compatibles` | Calidad | Software, producción |
| Montaje y carga de firmware | `montaje-firmware` | Producción | Mecánica, software, calidad |

## Versiones y estados

Cada versión es un archivo nuevo: `<carpeta del dueño>/documentos/<archivo>-<producto>-v<N>.md`.

Los estados son `Borrador`, `En revisión`, `Liberada` y `Obsoleta`. Mientras se prepara una versión nueva, la liberada anterior sigue siendo la válida.

## Quién hace qué

- **El dueño** redacta. Los demás no editan un documento ajeno: le piden el cambio a su dueño.
- **Los que dependen de él** dan su conforme, y lo da una persona de cada departamento. El agente prepara la revisión, pero no da el conforme.
- **Una persona de calidad** libera, y solo con todos los conformes.
