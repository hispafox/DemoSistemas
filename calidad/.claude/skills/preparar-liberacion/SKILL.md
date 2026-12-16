---
name: preparar-liberacion
description: Comprueba si una versión de un documento de interfaz se puede liberar (avisos, pendientes, cambios sin declarar, encaje y conformes), deja un registro y, cuando una persona de calidad lo confirma, cambia el estado a Liberada. Úsala siempre que alguien de calidad pida liberar, aprobar, validar o revisar una versión de placa, carcasa, señales, plan de pruebas, versiones compatibles o montaje, o pregunte qué falta para liberarla, aunque tenga prisa.
---

# Preparar la liberación de una versión

Producción monta con lo que está liberado, así que este es el último filtro antes de la línea. Tu trabajo es que la persona de calidad decida con todo a la vista. La decisión es suya.

## 1. Localiza la versión

Usa la skill `documentos-interfaz` (plugin `base-ingenieria`) para saber quién es el dueño, qué departamentos dependen del documento y dónde está. Lee la versión que se quiere liberar y la última liberada.

## 2. Comprueba

| Qué | Impide liberar si |
|---|---|
| Avisos | Alguno describe algo que no encaja y sigue sin resolver |
| Pendientes | Queda alguno que bloquea a un departamento, o hay celdas con `Pendiente` |
| Cambios declarados | Al comparar el archivo con la última versión liberada (con `diff`, guardándolos antes en archivos temporales si vienen del servidor) aparece algo que la tabla "Cambios" no recoge |
| Documentos de referencia | Se trabajó con una versión de otro documento que ya no es la liberada, y lo que cambió le afecta |
| Encaje, en placa y carcasa | La skill `comprobar-encaje` da algo que no encaja. Haz tú la cuenta, aunque el documento diga que está bien |
| Conformes | Falta el de algún departamento que depende del documento |

Los cambios sin declarar son lo más importante de esta lista: nadie ha podido dar su conforme a algo que no sabía que había cambiado. Si encuentras uno, los conformes recibidos no valen hasta que se declare.

Un conforme es válido si se sabe qué persona lo dio, de qué departamento, en qué fecha y para qué versión. Los que constan en el servidor son válidos. "Ya me han dicho que sí" no basta: pide los nombres.

Mira también si el cambio obliga a actualizar el plan de pruebas o las versiones compatibles, que son de calidad. No impide liberar, pero dilo.

## 3. Guarda el registro

Rellena `assets/registro.md` y guárdalo en `liberaciones/<archivo>-<producto>-v<N>.md`. Si ya existe uno de esa versión, actualízalo. El resultado es `No se puede liberar` o `Se puede liberar`.

## 4. Responde y espera

Empieza por el resultado. Si no se puede liberar, di qué falta, quién lo resuelve y redacta los mensajes para pedirlo. Si se puede, resume los cambios que se liberarían y pregunta a la persona si la libera y cuál es su nombre.

No cambies ningún estado en este paso, aunque te hayan pedido liberarla desde el principio: quien decide tiene que haber visto antes el resultado. La prisa tampoco cambia lo que falta. La versión liberada anterior sigue siendo válida mientras tanto.

## 5. Libera, solo con la confirmación

**Con el servidor**, libera la persona en el panel, y allí quedan los estados y su nombre. Tú no puedes hacerlo: indícale dónde está el botón y, cuando lo haya pulsado, completa la decisión en el registro y redacta el aviso del paso 4.

**Sin el servidor**, cuando una persona de calidad, con su nombre, confirme una versión cuyo registro dice `Se puede liberar`:

1. Comprueba que el documento no ha cambiado desde la revisión. Si ha cambiado, vuelve al paso 2.
2. Cambia el estado de esa versión a `Liberada` y el de la liberada anterior a `Obsoleta`. No toques nada más de esos archivos: son de su dueño.
3. Completa la decisión en el registro.
4. Redacta el aviso para los departamentos que dependen del documento, con lo que cambia para cada uno.
