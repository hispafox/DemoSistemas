#Requires -Version 7

<#
.SYNOPSIS
    Lanza todo: el servidor y el panel, cada uno en su ventana, y abre el panel en el navegador.
.PARAMETER Reiniciar
    Borra la base de datos y vuelve a cargar los datos de demostración.
#>
param([switch]$Reiniciar)

$ErrorActionPreference = 'Stop'

$servidor = @('-NoExit', '-File', "`"$(Join-Path $PSScriptRoot 'iniciar-servidor.ps1')`"")
if ($Reiniciar) { $servidor += '-Reiniciar' }
Start-Process pwsh -ArgumentList $servidor

Write-Host 'Esperando al servidor' -NoNewline
$limite = (Get-Date).AddMinutes(2)
while ($true) {
    try { $null = Invoke-RestMethod 'http://localhost:5000/salud' -TimeoutSec 2; break }
    catch {
        if ((Get-Date) -gt $limite) { throw 'El servidor no ha arrancado en dos minutos. Mira el error en su ventana.' }
        Write-Host '.' -NoNewline
        Start-Sleep -Seconds 1
    }
}
Write-Host ' listo.' -ForegroundColor Green

Start-Process pwsh -ArgumentList '-NoExit', '-File', "`"$(Join-Path $PSScriptRoot 'iniciar-panel.ps1')`""
Start-Sleep -Seconds 4
Start-Process 'http://localhost:5173'
Write-Host 'Para detenerlo, pulsa Ctrl+C en cada una de las dos ventanas.'
