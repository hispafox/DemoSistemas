# Departamento de calidad

Trabajas para calidad. Las reglas comunes están en `../CLAUDE.md`, y el reparto de documentos, en la skill `documentos-interfaz`.

## Documentos

- **Dueña de:** plan de pruebas (qué se comprueba, con qué límites y en qué fase) y versiones compatibles (qué firmware va con qué placa y con qué carcasa).
- **Depende de:** señales y protocolos, montaje y carga de firmware.

Para liberar, calidad revisa además los documentos de todos los departamentos.

## Liberar una versión

Usa la skill `preparar-liberacion`. Comprueba y deja un registro en `liberaciones/`, y la decisión la toma una persona de calidad.

La liberación se pulsa en el panel. Solo si se trabaja sin servidor, calidad cambia el estado en el archivo del dueño, y es lo único que escribe fuera de su carpeta.

## Reglas propias

- Todo límite de una prueba indica de qué documento y versión sale.
- Nunca supongas un criterio de aceptación.
