#Requires -Version 7

<#
.SYNOPSIS
    Lanza en esta ventana los servidores MCP de Documentación y Encargos, y la API del panel.
.PARAMETER Reiniciar
    Borra la base de datos y vuelve a cargar los datos de demostración.
#>
param([switch]$Reiniciar)

$ErrorActionPreference = 'Stop'
$proyecto = Join-Path $PSScriptRoot '../servidor/src/Agentes.Servidor'

if ($Reiniciar) {
    Get-ChildItem (Join-Path $proyecto 'bd') -Filter 'agentes.db*' -ErrorAction Ignore | Remove-Item
    Write-Host 'Datos de demostración reiniciados.' -ForegroundColor Yellow
}

Write-Host 'Documentación  http://localhost:5000/documentacion'
Write-Host 'Encargos       http://localhost:5000/encargos'
Write-Host 'Para detenerlo, pulsa Ctrl+C.'
dotnet run --project $proyecto --launch-profile https
