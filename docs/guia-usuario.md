# Guía de usuario

Para quien trabaja en un departamento y quiere usar su agente. No hace falta saber de programación.

- [Lo básico](#lo-básico)
- [Qué puedes pedir desde cualquier departamento](#qué-puedes-pedir-desde-cualquier-departamento)
- [Mecánica](#mecánica) · [Electrónica](#electrónica) · [Software](#software) · [Calidad](#calidad) · [Producción](#producción)
- [El panel](#el-panel)
- [Preguntas frecuentes](#preguntas-frecuentes)

## Lo básico

Abre Claude en la carpeta de tu departamento y háblale con normalidad. Tiene a mano dos servidores:

- **Documentación:** los documentos que los departamentos se comparten. Cada uno tiene un dueño, que es el único que lo redacta.
- **Encargos:** las peticiones entre departamentos, con su respuesta y su estado.

Y hay tres cosas que tu agente no puede hacer, porque son decisiones de personas: **dar un conforme, pedir cambios en una versión y liberarla**. Se hacen en el [panel](#el-panel).

Una versión pasa por estos estados:

| Estado | Qué significa | Quién la ve |
|---|---|---|
| Borrador | Su dueño la está preparando | Solo su dueño |
| En revisión | Espera los conformes | Su dueño, quienes dan el conforme y calidad |
| Liberada | Es la válida para trabajar | Todos |
| Obsoleta | La ha sustituido otra | Su dueño y calidad |

## Qué puedes pedir desde cualquier departamento

| Para… | Pídelo así |
|---|---|
| Ver qué tienes pendiente | «¿Qué encargos tenemos pendientes?» |
| Consultar un dato de otro departamento | «¿Cuánto consume el S200 en el arranque?» |
| Saber qué hay publicado | «¿Qué documentos del S200 puedo leer y en qué estado están?» |
| Preguntar algo que no está documentado | «Pregúntale a electrónica si el regulador puede ir en la cara de arriba» |
| Contestar un encargo | «Contesta al encargo 4 que la junta estaba mal cortada y ciérralo» |
| Pedir más datos | «Al encargo 4 le falta la foto del alojamiento. Pídesela y déjalo a la espera» |
| Ver cómo va lo que pediste | «¿Ha contestado alguien a lo que hemos enviado?» |

Un consejo: di siempre de qué producto hablas. Y si una respuesta no cita el documento y la versión, pídelos.

## Mecánica

**Es dueña de** Carcasa y refrigeración. **Lee** Placa y conectores, Plan de pruebas y Montaje y carga de firmware.

| Petición | Qué hace |
|---|---|
| «Prepara el documento de carcasa del S300: interior de 100 x 60 x 20 mm, separadores de 5 mm, aluminio, IP65» | Redacta la versión 1, marca lo que falta y comprueba si la placa cabe. La guarda como borrador |
| «En el S200 la junta pasa a EPDM de 2 mm. Actualiza el documento» | Crea la versión siguiente, solo con ese cambio |
| «¿Cabe la placa nueva de electrónica en nuestra carcasa?» | Hace la cuenta con los dos documentos y dice cuánto margen queda |
| «Envía a revisión la carcasa del S300» | Pide el conforme a electrónica y producción, y la revisión a calidad |
| «Producción dice que la tapa no asienta. ¿Qué nos cuentan exactamente?» | Lee el encargo y lo resume |

## Electrónica

**Es dueña de** Placa y conectores. **Lee** Carcasa y refrigeración, Señales y protocolos y Plan de pruebas.

| Petición | Qué hace |
|---|---|
| «En el S200 cambiamos J1 por una regleta de 8 pines y 9 mm de alto. El 6 es CAN_H y el 7 CAN_L» | Crea la versión siguiente, dice a quién afecta y avisa de lo que no encaja |
| «Crea el documento de la placa del S300» | Pregunta lo que falte y marca los huecos. No supone ningún patillaje |
| «¿Hasta qué altura puede llegar un componente en el S200?» | Lo busca en el documento de carcasa y cita la versión |
| «Mecánica ha sacado una versión nueva de la carcasa. ¿Nos afecta?» | Compara los cambios con vuestra placa |
| «Avisa a software de que el pin PA11 queda libre» | Le envía un encargo |

## Software

**Es dueño de** Señales y protocolos. **Lee** Placa y conectores, Plan de pruebas, Versiones compatibles y Montaje y carga de firmware.

| Petición | Qué hace |
|---|---|
| «¿Qué ha cambiado en el patillaje del S200?» | Lee la tabla de cambios de la última versión |
| «Sacamos el firmware 2.5.0 del S200: el mensaje de medida pasa a 48 bytes cada 100 ms» | Guarda un borrador con ese cambio, recalcula cuánto se ocupa el bus y dice a quién afecta |
| «Haz el documento de señales del S300 a partir del código de `firmware/s300`» | Lo redacta citando archivo y línea, y avisa de lo que no cuadra con la placa |
| «Calidad mide 52 segundos de calentamiento. Contéstale que es normal hasta 55 y que corregiremos el documento» | Responde al encargo |
| «¿Para qué versión de placa está aprobado el firmware 2.4.0?» | Lo busca en Versiones compatibles |

## Calidad

**Es dueña de** Plan de pruebas y Versiones compatibles. **Lee** todo lo que está en revisión o liberado, y es quien libera.

| Petición | Qué hace |
|---|---|
| «¿Hay algo esperando para liberar?» | Lista las versiones en revisión y los conformes que faltan |
| «Mira si la versión 2 de la carcasa del S200 se puede liberar» | Busca avisos, pendientes, cambios sin declarar y conformes, y deja un registro |
| «¿Qué pruebas hay que cambiar si la carcasa pasa a IP67?» | Cruza el cambio con el plan de pruebas |
| «Prepara el aviso para producción de lo que cambia» | Redacta el mensaje |

El agente prepara la revisión. **Quien libera eres tú, en el panel.**

## Producción

**Es dueña de** Montaje y carga de firmware. **Lee** Placa y conectores, Carcasa y refrigeración, Plan de pruebas y Versiones compatibles.

| Petición | Qué hace |
|---|---|
| «¿Con qué par cierro la tapa del S200?» | Da el valor de la versión liberada y la cita |
| «¿Qué firmware se carga en el S200 y por qué conector?» | Lo busca en Montaje y en Versiones compatibles |
| «Ya está liberada la carcasa nueva del S200. Actualiza el montaje» | Crea la versión siguiente con el par y la junta nuevos, y comprueba que la combinación está aprobada para fabricar |
| «Escribe el montaje del S300» | Redacta la secuencia, marca los pares que faltan y avisa si un paso no se puede hacer en ese orden |
| «En el lote 121 hay dos unidades con el M12 torcido. Avisa a mecánica» | Crea el encargo con la versión con la que se estaba montando |
| «Mecánica quiere cambiar la junta. ¿Nos cambia algo en el montaje?» | Compara la versión en revisión con vuestro documento, para que decidas si das el conforme |

Para montar vale solo la versión liberada. Las que están en revisión las ves para poder dar el conforme.

## El panel

Está en <http://localhost:5173>. En la demostración eliges con qué persona entras.

**Documentos.** Arriba, en «Te toca decidir», está lo que espera algo de ti. Según tu departamento y el estado de la versión, verás estos botones:

| Botón | Quién lo ve | Qué pasa al pulsarlo |
|---|---|---|
| Subir documento | El dueño de algún documento | Se guarda como borrador |
| Enviar a revisión | El dueño, con un borrador | Se avisa a quienes tienen que dar el conforme y a calidad |
| Dar conforme | Los departamentos que dependen del documento | Queda anotado con tu nombre |
| Pedir cambios | Los mismos, y calidad | Vuelve a borrador, se anulan los conformes y el dueño recibe tu motivo |
| Liberar | Calidad, cuando están todos los conformes | Pasa a ser la válida y la anterior queda obsoleta |

**Encargos.** Lo que has recibido y lo que has enviado, con toda la conversación. Puedes responder y cambiar el estado.

**Servidores MCP.** Qué herramientas tienen los agentes y cuánto se usan. Un administrador puede apagarlas.

**Registro.** Todo lo que han hecho agentes y personas, incluido lo que el servidor ha rechazado.

### Subir un documento

1. En Documentos, pulsa **Subir documento**.
2. Elige cuál es y escribe el producto, por ejemplo `s300`.
3. Elige un archivo Markdown (`.md`) o pega el texto. De un Word o un PDF, pega el contenido o pídele a tu agente que lo convierta.
4. Pulsa **Guardar borrador**. El número de versión y el estado los pone el servidor.
5. Revísalo y, cuando esté bien, pulsa **Enviar a revisión**.

Solo puedes subir los documentos de los que tu departamento es dueño.

## Preguntas frecuentes

**¿Se entera el otro departamento en el momento en que le envío un encargo?** No. Lo verá cuando abra el panel o le pregunte a su agente qué tiene pendiente.

**He enviado una versión a revisión y tiene un error.** Vuelve a guardarla. Se retira de la revisión, se anulan los conformes que tuviera y puedes enviarla otra vez.

**¿Puede mi agente cambiar el documento de otro departamento?** No. El servidor lo rechaza, aunque se lo pidas. Puede enviarle un encargo a su dueño.

**¿Por qué no veo una versión que sé que existe?** Porque es un borrador de otro departamento, o porque está en revisión y tu departamento no tiene que dar su conforme.

**El agente me ha dado un dato sin decir de dónde sale.** Pídele el documento y la versión. Si no los tiene, no lo uses.
