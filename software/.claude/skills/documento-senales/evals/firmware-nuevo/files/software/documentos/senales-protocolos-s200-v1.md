# Señales y protocolos: S200

| | |
|---|---|
| Versión | 1 |
| Estado | Liberada |
| Fecha | 2026-11-21 |
| Dueño | Software |
| Deben dar su conforme | Electrónica, calidad |
| Placa y conectores | Versión 3 |
| Firmware | 2.4.0 |

## Cambios

Primera versión.

## Avisos

Ninguno.

## Uso de cada pin

| Señal | Pin del microcontrolador | Para qué se usa |
|---|---|---|
| RS485_DE | PA1 | Activa el transceptor solo mientras se transmite |
| RS485_TX | PA2 | Envío de medidas y respuestas |
| RS485_RX | PA3 | Órdenes del equipo principal |
| SWDIO, SWCLK, SWO | PA13, PA14, PB3 | Carga de firmware y depuración. Sin uso en funcionamiento normal |

## Mensajes por RS-485

Velocidad: 115 200 baudios, 8 bits, sin paridad, 1 bit de parada.

| Mensaje | Sentido | Tamaño | Cada cuánto |
|---|---|---|---|
| Medida | S200 → equipo principal | 32 bytes | 1 s |
| Estado y temperatura interna | S200 → equipo principal | 16 bytes | 10 s |
| Configuración | Equipo principal → S200 | Hasta 64 bytes | Solo al cambiarla |

El transceptor transmite unos 3 ms por segundo, menos del 0,5 % del tiempo.

## Arranque

| Fase | Duración | Consumo aproximado |
|---|---|---|
| Comprobación interna | 0,8 s | 2 W |
| Calentamiento del sensor | 45 s | 4 W, el máximo |
| Funcionamiento normal | Continuo | 2,5 W |

## Temperatura

El firmware mide la temperatura interna junto al regulador U3 y la envía en el mensaje de estado. Por encima de 85 °C apaga el sensor y manda una alarma.

## Pendiente

Nada pendiente.
