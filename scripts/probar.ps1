#Requires -Version 7

<#
.SYNOPSIS
    Ejecuta todos los tests: los del servidor y los del panel. No lanza nada, pero el servidor tiene que estar parado.
#>
$raiz = Split-Path $PSScriptRoot
dotnet test (Join-Path $raiz 'servidor') --nologo
$servidor = $LASTEXITCODE
npm test --prefix (Join-Path $raiz 'panel')
if ($servidor -ne 0 -or $LASTEXITCODE -ne 0) { Write-Host 'Hay tests que fallan.' -ForegroundColor Red; exit 1 }
Write-Host 'Todos los tests pasan.' -ForegroundColor Green
