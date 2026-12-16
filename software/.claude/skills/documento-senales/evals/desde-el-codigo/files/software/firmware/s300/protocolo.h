#pragma once
// Bus RS-485: 8 bits, sin paridad, 1 bit de parada

#define VELOCIDAD_BAUDIOS     9600

#define TAM_MSG_MEDIDA        64      // bytes
#define PERIODO_MEDIDA_MS     50

#define TAM_MSG_ESTADO        16      // bytes
#define PERIODO_ESTADO_MS     10000   // cada 5 s
