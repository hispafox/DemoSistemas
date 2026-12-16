# Demo: el cambio de un conector

Una media hora. Recorre todo el sistema: electrónica propone un cambio, mecánica, software y producción lo revisan, y calidad lo libera. Para una versión corta, usa [mecánica consulta a software](demo-mecanica-software.md).

Las respuestas de Claude varían de una vez a otra. Lo que importa es lo que se indica en «Debe pasar».

## Antes de empezar

1. Lanza todo con los datos de ejemplo:

   ```powershell
   .\scripts\iniciar.ps1 -Reiniciar
   ```

2. Abre Claude en `electronica` y, en otra sesión, en `calidad`. Aprueba los servidores si lo pide.
3. Deja el panel abierto en el navegador.

## Paso 1. Electrónica propone un cambio que no cabe

En **electrónica**:

> En el S200 cambiamos la salida: el M12 pasa de 5 a 8 polos, y en la placa J1 pasa a ser una regleta de 8 pines y 12 mm de alto, en el mismo sitio. Los pines 6 y 7 son CAN_H y CAN_L, y del 1 al 5 se quedan igual. Prepara el documento.

**Debe pasar:** avisa de que no cabe (5 + 1,6 + 12 = 18,6 mm, con 18 disponibles) y pregunta qué lleva el pin 8 y qué pines usa el CAN. Guarda la versión 4 como borrador.

**Qué contar:** la cuenta usa el documento de mecánica. Nadie ha tenido que preguntar por la altura de la carcasa.

## Paso 2. Electrónica lo corrige y lo envía

> La regleta será de 9 mm y paso 2,54, referencia RG-8254, tolerancia ±0,2. El pin 8 queda sin conectar. El CAN va por PA11 y PA12 con un transceptor nuevo, U5: 3,5 V y 0,05 A como máximo por línea. El M12 de 8 polos es el CN-M12-8A, con el mismo taladro de 12,5 mm y el mismo cuerpo. Medido con CAN, entra 0,17 A y se disipan 4 W. Placa rev. D y lista de materiales rev. D. Motivo: un cliente pide CAN. Actualízalo y envíalo a revisión.

**Debe pasar:** ahora cabe (15,6 mm). Actualiza la versión 4 y la envía. En el panel aparece en revisión.

## Paso 3. Los demás deciden en el panel

1. Entra como **Irene Vidal**, de mecánica. En «Te toca decidir» está la placa, versión 4. Pulsa **Dar conforme**.
2. Entra como **Óscar Peña**, de software, y haz lo mismo.
3. Entra como **Nerea Solís**, de calidad. Todavía no puede liberar: falta producción.

**Qué contar:** cada conforme queda con nombre y fecha. Y ningún agente tiene una herramienta para darlo.

## Paso 4. Calidad comprueba

En **calidad**:

> ¿Se puede liberar ya la versión 4 de la placa del S200?

**Debe pasar:** dice que falta el conforme de producción. Suele avisar también de que el documento de versiones compatibles habrá que actualizarlo.

## Paso 5. Se libera

1. En el panel, entra como **Jon Etxebarria**, de producción, y da el conforme.
2. Entra como **Nerea Solís**. Ahora aparece **Liberar versión 4**. Púlsalo y confirma.

**Debe pasar:** la versión 4 queda liberada y la 3 obsoleta. Mecánica, software y producción reciben un encargo de aviso.

## Paso 6. El registro

En el panel, abre **Registro**.

**Qué contar:** está todo, quién hizo cada cosa y si fue la persona o su agente. Si un día una unidad falla, se puede reconstruir quién aprobó qué.

## Otras peticiones para improvisar

| En | Petición | Qué enseña |
|---|---|---|
| Calidad | «Mira si la versión 2 de la carcasa del S200 se puede liberar» | Una revisión con conformes pendientes |
| Producción | «¿Con qué par cierro la tapa del S200?» | 0,8 N·m: usa la versión liberada, aunque hay una en revisión con 1 N·m |
| Mecánica | «Producción nos ha escrito. Léelo y propón una respuesta» | Un encargo real, con datos que faltan |
| Electrónica | «Cambia el par de apriete de la tapa a 1,2» | El servidor lo rechaza: es de mecánica |

En el panel, como Nerea, apaga `crear_encargo` en **Servidores MCP** y pide a un agente que envíe un encargo. No podrá hasta que la vuelvas a encender. Puede que tengas que reconectar desde `/mcp`.
