#Requires -Version 7

<#
.SYNOPSIS
    Lanza en esta ventana el panel web. Necesita el servidor en marcha.
#>
$ErrorActionPreference = 'Stop'
$panel = Join-Path $PSScriptRoot '../panel'

if (-not (Test-Path (Join-Path $panel 'node_modules'))) { npm ci --prefix $panel }
Write-Host 'Panel  http://localhost:5173'
Write-Host 'Para detenerlo, pulsa Ctrl+C.'
npm run dev --prefix $panel
