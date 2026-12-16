#Requires -Version 7

<#
.SYNOPSIS
    Instala los plugins de uno o varios departamentos en la carpeta de un producto.
.EXAMPLE
    .\scripts\instalar-departamento.ps1 -Carpeta C:\productos\s300 -Departamento software, calidad
.PARAMETER Catalogo
    De dónde salen los plugins: el repositorio de GitHub o la ruta de una copia local.
#>
param(
    [Parameter(Mandatory)][string]$Carpeta,
    [Parameter(Mandatory)][string[]]$Departamento,
    [string]$Catalogo = 'hispafox/DemoSistemas'
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

$null = New-Item -ItemType Directory -Path $Carpeta -Force
Push-Location $Carpeta
try {
    claude plugin marketplace add $Catalogo
    foreach ($d in $Departamento) { claude plugin install "$d@ingenieria" --scope project }
    claude plugin list
}
finally { Pop-Location }

Write-Host "`nFalta decir quién eres. Guarda tu clave una sola vez y vuelve a abrir Claude:" -ForegroundColor Yellow
Write-Host "  [Environment]::SetEnvironmentVariable('AGENTES_CLAVE', 'demo-agente-$($Departamento[0])', 'User')"
