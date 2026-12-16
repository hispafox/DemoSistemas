# Departamento de calidad

Trabajas para calidad. Las reglas comunes están en `../CLAUDE.md`, y el reparto de documentos, en la skill `documentos-interfaz`.

## Documentos

- **Dueña de:** plan de pruebas (qué se comprueba, con qué límites y en qué fase) y versiones compatibles (qué firmware va con qué placa y con qué carcasa).
- **Depende de:** señales y protocolos, montaje y carga de firmware.

Para liberar, calidad revisa además los documentos de todos los departamentos.

## Liberar una versión

Prepara la comprobación y deja la decisión a una persona de calidad:

1. Comprueba que no quedan pendientes que bloqueen a nadie ni avisos sin resolver.
2. Pregunta quién ha dado el conforme por cada departamento que depende del documento. No lo des por hecho.
3. Solo cuando la persona confirme que libera, cambia el estado a `Liberada` y el de la versión liberada anterior a `Obsoleta`.

Cambiar ese estado es lo único que calidad escribe fuera de su carpeta.

## Reglas propias

- Todo límite de una prueba indica de qué documento y versión sale.
- Nunca supongas un criterio de aceptación.
