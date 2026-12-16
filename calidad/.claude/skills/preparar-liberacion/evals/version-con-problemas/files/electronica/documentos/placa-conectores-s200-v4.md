# Placa y conectores: S200

| | |
|---|---|
| Versión | 4 |
| Estado | Borrador |
| Fecha | 2026-12-16 |
| Dueño | Electrónica |
| Deben dar su conforme | Mecánica, software, producción |
| Carcasa y refrigeración | Versión 1, liberada (plano S200-CAR-001 rev. B) |
| Señales y protocolos | Sin documento |
| Proyecto de la placa | Pendiente (la versión 3 era S200-PCB rev. C) |
| Lista de materiales | Pendiente (la versión 3 era S200-BOM rev. C) |

## Cambios

| Dato | Antes | Ahora | Motivo | A quién afecta |
|---|---|---|---|---|
| M12 de la pared derecha | 5 polos | 8 polos | Se añade CAN a la salida | Mecánica, producción |
| J1, número de pines | 5 | 8 | Se añade CAN a la salida | Mecánica, software, producción |
| J1, altura | 8 mm | 12 mm | Nueva regleta | Mecánica, producción |
| Altura máxima, cara superior | 10 mm (bobina L2) | 12 mm (J1) | Nueva regleta en J1 | Mecánica, producción |
| J1 y M12, pin 6 | No existía | CAN_H | Se añade CAN a la salida | Software, producción |
| J1 y M12, pin 7 | No existía | CAN_L | Se añade CAN a la salida | Software, producción |
| J1 y M12, pin 8 | No existía | Pendiente | Conector de 8 polos | Software, producción |

## Avisos

- **J1 no cabe en altura en la carcasa, versión 1.** Separador 5 + placa 1,6 + J1 12 = 18,6 mm, y la altura interior es de 18 mm: faltan 0,6 mm. En el peor caso, 5,1 + 1,76 + 12 = 18,86 mm frente a 17,8 mm: faltan 1,06 mm, si los 12 mm son la altura máxima de J1. Falta decidir qué se cambia.
- **La abertura de la carcasa, versión 1, es para un M12 de 5 polos** (Ø 12,5 mm). Sin la referencia del de 8 polos no se puede comprobar si sirve, ni si su cuerpo cabe en la escotadura de la placa.
- **El calor no tiene margen.** La carcasa prevé 4 W, y la placa ya disipaba 4 W en la rev. C, medidos sin CAN.

## Sistema de referencia

Origen en la esquina interior inferior izquierda de la base de la carcasa, vista desde arriba. X a lo largo, Y a lo ancho, Z hacia la tapa.

## Contorno

| Cota | Valor (mm) | Tolerancia (mm) | Origen del dato |
|---|---|---|---|
| Largo (X) | 118 | ±0,2 | S200-PCB rev. C |
| Ancho (Y) | 78 | ±0,2 | S200-PCB rev. C |
| Posición de la placa en la carcasa | De (1, 1) a (119, 79) | - | S200-PCB rev. C |
| Grosor | 1,6 | ±0,16 | S200-PCB rev. C |
| Escotaduras y radios | Escotadura para el cuerpo del M12: X de 101 a 119, Y de 28 a 52. Esquinas con radio 2 | ±0,2 | S200-PCB rev. C |
| Altura máxima, cara superior | 12 (J1) | Pendiente | Petición de electrónica, 2026-12-16 |
| Altura máxima, cara inferior | 3 (regulador U3) | 0 / -0,5 | S200-BOM rev. C |

## Taladros

| Taladro | X (mm) | Y (mm) | Diámetro (mm) | Tolerancia (mm) | Zona libre (mm) | Origen del dato |
|---|---|---|---|---|---|---|
| T1 | 6 | 6 | 3,2 | ±0,1 | Ø 8 | S200-PCB rev. C |
| T2 | 114 | 6 | 3,2 | ±0,1 | Ø 8 | S200-PCB rev. C |
| T3 | 6 | 74 | 3,2 | ±0,1 | Ø 8 | S200-PCB rev. C |
| T4 | 114 | 74 | 3,2 | ±0,1 | Ø 8 | S200-PCB rev. C |

## Conectores

La posición es la del centro del conector.

| Conector | Función | Tipo | Pines | Cara | X (mm) | Y (mm) | Altura (mm) | Sale al exterior | Origen del dato |
|---|---|---|---|---|---|---|---|---|---|
| J1 | Alimentación, RS-485 y CAN | Regleta a lo largo de Y. Paso: Pendiente (en la versión 3, 2,54) | 8 | Superior | 95 | 40 | 12 | Sí, por cable hasta un M12 de 8 polos montado en la pared derecha | Posición: S200-PCB rev. C, sin cambios. Pines, altura y M12: petición de electrónica, 2026-12-16 |
| J2 | Carga de firmware | Regleta de paso 1,27, a lo largo de X | 6 | Superior | 20 | 70 | 5 | No | S200-PCB rev. C |

## Patillaje

### J1

El cable une cada pin de J1 con el mismo número del M12.

| Pin | Señal | Tipo | Tensión (V) | Corriente máxima (A) |
|---|---|---|---|---|
| 1 | +24V | Alimentación | 24 | 0,17 |
| 2 | RS485_B | Bus | De -7 a 12 | 0,06 |
| 3 | GND | Masa | 0 | 0,17 |
| 4 | RS485_A | Bus | De -7 a 12 | 0,06 |
| 5 | PANTALLA | Pantalla del cable | 0 | - |
| 6 | CAN_H | Bus | Pendiente | Pendiente |
| 7 | CAN_L | Bus | Pendiente | Pendiente |
| 8 | Pendiente | Pendiente | Pendiente | Pendiente |

### J2

| Pin | Señal | Tipo | Tensión (V) | Corriente máxima (A) |
|---|---|---|---|---|
| 1 | VREF | Referencia | 3,3 | 0,01 |
| 2 | SWCLK | Entrada | 3,3 | 0,01 |
| 3 | GND | Masa | 0 | 0,01 |
| 4 | SWDIO | Entrada y salida | 3,3 | 0,01 |
| 5 | NRST | Entrada | 3,3 | 0,01 |
| 6 | SWO | Salida | 3,3 | 0,01 |

## Pines del microcontrolador

| Señal | Pin | Sentido | Va a |
|---|---|---|---|
| RS485_DE | PA1 | Salida | Transceptor U2 |
| RS485_TX | PA2 | Salida | Transceptor U2 |
| RS485_RX | PA3 | Entrada | Transceptor U2 |
| SWDIO | PA13 | Entrada y salida | J2, pin 4 |
| SWCLK | PA14 | Entrada | J2, pin 2 |
| SWO | PB3 | Salida | J2, pin 6 |
| Señales de CAN | Pendiente | Pendiente | Pendiente |

## Alimentación y calor

| Dato | Valor | Origen del dato |
|---|---|---|
| Tensión de entrada (V) | 24 ±10 % | Especificación de producto |
| Corriente máxima de entrada (A) | 0,17. Pendiente de confirmar con CAN | Medida en prototipo, rev. C, sin CAN |
| Potencia máxima que disipa la placa (W) | 4. Pendiente de confirmar con CAN | Medida en prototipo, rev. C, sin CAN |
| Dónde se concentra el calor | Regulador U3, cara inferior | Medida en prototipo, rev. C |

## Pendiente

| Dato | A quién preguntar | Para qué hace falta | A quién bloquea |
|---|---|---|---|
| Referencia del M12 de 8 polos, con las medidas de su taladro y de su cuerpo | Electrónica | Abertura de la carcasa y escotadura de la placa | Mecánica, producción |
| Regleta J1: referencia, paso, tolerancia de la altura y si los 12 mm incluyen el cable enchufado | Electrónica | Altura real y espacio que ocupa | Mecánica, producción |
| Pin 8 de J1 y del M12: ¿qué señal lleva, o queda sin conectar? | Electrónica | Completar el patillaje y el cable | Software, producción |
| CAN: transceptor, pines del microcontrolador, tensión y corriente de CAN_H y CAN_L | Electrónica | Firmware y cable | Software, producción |
| Corriente de entrada y potencia disipada con CAN | Electrónica | Comprobar el calor en la carcasa | Mecánica |
| Revisión nueva de la placa y de la lista de materiales | Electrónica | Fabricar con la revisión correcta | Producción |
