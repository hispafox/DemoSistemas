# Placa y conectores: S200

| | |
|---|---|
| Versión | 3 |
| Estado | Liberada |
| Fecha | 2026-11-18 |
| Dueño | Electrónica |
| Deben dar su conforme | Mecánica, software, producción |
| Carcasa y refrigeración | Plano S200-CAR-001 rev. B |
| Señales y protocolos | Sin documento |
| Proyecto de la placa | S200-PCB rev. C |
| Lista de materiales | S200-BOM rev. C |

## Cambios

| Dato | Antes | Ahora | Motivo | A quién afecta |
|---|---|---|---|---|
| Altura máxima, cara inferior | 2,5 mm | 3 mm | Cambio del regulador U3 | Mecánica, producción |

## Avisos

Ninguno.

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
| Altura máxima, cara superior | 10 (bobina L2) | 0 / -0,5 | S200-BOM rev. C |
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
| J1 | Alimentación y RS-485 | Regleta de paso 2,54, a lo largo de Y | 5 | Superior | 95 | 40 | 8 | Sí, por cable hasta un M12 de 5 polos montado en la pared derecha | S200-PCB rev. C |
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

### J2

| Pin | Señal | Tipo | Tensión (V) | Corriente máxima (A) |
|---|---|---|---|---|
| 1 | VREF | Referencia | 3,3 | 0,01 |
| 2 | SWDIO | Entrada y salida | 3,3 | 0,01 |
| 3 | GND | Masa | 0 | 0,01 |
| 4 | SWCLK | Entrada | 3,3 | 0,01 |
| 5 | NRST | Entrada | 3,3 | 0,01 |
| 6 | SWO | Salida | 3,3 | 0,01 |

## Pines del microcontrolador

| Señal | Pin | Sentido | Va a |
|---|---|---|---|
| RS485_DE | PA1 | Salida | Transceptor U2 |
| RS485_TX | PA2 | Salida | Transceptor U2 |
| RS485_RX | PA3 | Entrada | Transceptor U2 |
| SWDIO | PA13 | Entrada y salida | J2, pin 2 |
| SWCLK | PA14 | Entrada | J2, pin 4 |
| SWO | PB3 | Salida | J2, pin 6 |

## Alimentación y calor

| Dato | Valor | Origen del dato |
|---|---|---|
| Tensión de entrada (V) | 24 ±10 % | Especificación de producto |
| Corriente máxima de entrada (A) | 0,17 | Medida en prototipo, rev. C |
| Potencia máxima que disipa la placa (W) | 4 | Medida en prototipo, rev. C |
| Dónde se concentra el calor | Regulador U3, cara inferior | Medida en prototipo, rev. C |

## Pendiente

Nada pendiente.
