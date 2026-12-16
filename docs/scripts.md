# Scripts

Están en la carpeta `scripts` y son de PowerShell 7.

## Cómo se ejecutan

1. Abre **PowerShell 7**. En el menú Inicio aparece como «PowerShell 7»; desde otra terminal, escribe `pwsh`. El «Windows PowerShell» que viene con Windows es la versión 5.1 y no sirve.
2. Ve a la raíz del repositorio:

   ```powershell
   cd F:\ruta\de\DemoSistemas
   ```

3. Ejecuta el script con `.\` delante:

   ```powershell
   .\scripts\iniciar.ps1
   ```

Si Windows dice que la ejecución de scripts está deshabilitada, permite los tuyos una sola vez:

```powershell
Set-ExecutionPolicy -Scope CurrentUser RemoteSigned
```

Para ver la ayuda de cualquiera: `Get-Help .\scripts\iniciar.ps1 -Detailed`.

## Cuál usar

| Script | Cuándo |
|---|---|
| [`preparar.ps1`](#preparar) | Una vez, después de clonar |
| [`iniciar.ps1`](#iniciar) | Cada día: lanza todo |
| [`iniciar-servidor.ps1`](#iniciar-servidor) | Solo quieres los servidores MCP |
| [`iniciar-panel.ps1`](#iniciar-panel) | Solo quieres el panel |
| [`probar.ps1`](#probar) | Has cambiado código o configuración |
| [`instalar-departamento.ps1`](#instalar-departamento) | Quieres los plugins en la carpeta de un producto |

## Preparar

```powershell
.\scripts\preparar.ps1
```

Comprueba que están .NET, Node, Git y el certificado de desarrollo, compila el servidor y descarga las dependencias del panel. No lanza nada.

Cada línea empieza por `Bien`, `Falta` o `Aviso`. Con un `Falta` se detiene y dice cómo resolverlo. Puedes ejecutarlo las veces que quieras. Vuelve a hacerlo si después de un `git pull` algo deja de compilar.

## Iniciar

```powershell
.\scripts\iniciar.ps1
```

1. Abre una ventana con el servidor.
2. Espera a que responda, dos minutos como mucho.
3. Abre otra ventana con el panel, y el navegador en <http://localhost:5173>.

Para pararlo, pulsa Ctrl+C en cada una de las dos ventanas.

Con `-Reiniciar` empieza con los datos de ejemplo como el primer día:

```powershell
.\scripts\iniciar.ps1 -Reiniciar
```

**Borra la base de datos**, con todos los documentos, encargos y registro que se hayan creado. Para el servidor antes: si está en marcha, el archivo está en uso y el script falla.

## Iniciar servidor

```powershell
.\scripts\iniciar-servidor.ps1
.\scripts\iniciar-servidor.ps1 -Reiniciar
```

Lanza en esa misma ventana los dos servidores MCP y la API. Está listo cuando aparece `Now listening on: http://localhost:5000`. Basta con esto para trabajar desde Claude. `-Reiniciar` hace lo mismo que en `iniciar.ps1`.

Para comprobar que responde, abre <http://localhost:5000/salud>: tiene que decir `ok`.

## Iniciar panel

```powershell
.\scripts\iniciar-panel.ps1
```

Lanza el panel en esa misma ventana. Si faltan sus dependencias, las descarga. Necesita el servidor en marcha, en otra ventana.

## Probar

```powershell
.\scripts\probar.ps1
```

Ejecuta los tests del servidor y los del panel. No lanza las aplicaciones ni toca tus datos: cada test usa su propia base de datos temporal. Para el servidor antes, porque compilar necesita sus archivos libres.

## Instalar departamento

```powershell
.\scripts\instalar-departamento.ps1 -Carpeta C:\productos\s300 -Departamento software, calidad
```

| Parámetro | Qué es |
|---|---|
| `-Carpeta` | La carpeta del producto. Si no existe, la crea |
| `-Departamento` | Uno o varios, separados por comas |
| `-Catalogo` | Opcional. De dónde salen los plugins. Por defecto, GitHub; admite la ruta de una copia local para probar cambios sin subirlos |

Necesita que el comando `claude` funcione en la terminal. Al terminar, recuerda cómo guardar tu clave. El proceso completo está en [Instalación](instalacion.md#instalar-los-plugins-en-la-carpeta-de-un-producto).

Para crear un departamento que todavía no existe no hay script: son unos minutos y conviene pensarlo. Está en [Administración](administracion.md#crear-un-departamento).
