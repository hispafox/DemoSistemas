#Requires -Version 7

<#
.SYNOPSIS
    Comprueba que el equipo tiene lo necesario y descarga las dependencias. Se ejecuta una vez, después de clonar.
#>
$ErrorActionPreference = 'Stop'
$raiz = Split-Path $PSScriptRoot
$script:fallos = 0

function Show-Comprobacion([string]$Nombre, [bool]$Correcto, [string]$Detalle, [string]$Solucion) {
    if ($Correcto) { Write-Host "  Bien   $Nombre  $Detalle" -ForegroundColor Green; return }
    Write-Host "  Falta  $Nombre. $Solucion" -ForegroundColor Red
    $script:fallos++
}
function Get-Salida([scriptblock]$Comando) { try { (& $Comando 2>$null) -join "`n" } catch { '' } }

Write-Host 'Comprobando el equipo'
$sdk = (Get-Salida { dotnet --list-sdks }) -split "`n" | Where-Object { $_ -match '^(\d+)\.' -and [int]$Matches[1] -ge 10 } | Select-Object -Last 1
Show-Comprobacion 'SDK de .NET 10' ([bool]$sdk) ($sdk -replace ' \[.*') 'Instálalo desde https://dotnet.microsoft.com/download/dotnet/10.0'

$aspnet = (Get-Salida { dotnet --list-runtimes }) -split "`n" | Where-Object { $_ -match '^Microsoft\.AspNetCore\.App 10\.' } | Select-Object -Last 1
Show-Comprobacion 'ASP.NET Core 10' ([bool]$aspnet) ($aspnet -replace ' \[.*' -replace '^\S+ ') 'Viene con el SDK de .NET 10. Si solo tienes uno más nuevo, instala también el 10.'

$node = (Get-Salida { node --version }) -replace '^v'
$nodeBien = $node -and (([version]$node -ge '22.22.2' -and ([version]$node).Major -eq 22) -or ([version]$node -ge '24.15.0' -and ([version]$node).Major -eq 24) -or ([version]$node).Major -ge 26)
Show-Comprobacion 'Node.js' ([bool]$nodeBien) $node "Hace falta la 22.22.2 o posterior de la rama 22, o la 24.15 o posterior. Tienes: $($node ? $node : 'ninguna'). https://nodejs.org"

$git = Get-Salida { git --version }
Show-Comprobacion 'Git' ([bool]$git) ($git -replace 'git version ') 'Instálalo desde https://git-scm.com'

$null = Get-Salida { dotnet dev-certs https --check --trust }
Show-Comprobacion 'Certificado de desarrollo' ($LASTEXITCODE -eq 0) '' 'Ejecuta: dotnet dev-certs https --trust'

$claude = Get-Salida { claude --version }
if ($claude) { Write-Host "  Bien   Claude Code  $claude" -ForegroundColor Green }
else { Write-Host '  Aviso  El comando claude no funciona en la terminal. Puedes usar la aplicación de escritorio, pero lo necesitas para instalar plugins. https://code.claude.com/docs' -ForegroundColor Yellow }

if ($script:fallos -gt 0) { Write-Host "`nResuelve lo que falta y vuelve a ejecutar este script." -ForegroundColor Red; exit 1 }

Write-Host "`nDescargando dependencias"
dotnet build (Join-Path $raiz 'servidor') --nologo -v quiet
if ($LASTEXITCODE -ne 0) { throw 'No se ha podido compilar el servidor.' }
npm ci --prefix (Join-Path $raiz 'panel')
if ($LASTEXITCODE -ne 0) { throw 'No se han podido descargar las dependencias del panel.' }

Write-Host "`nTodo listo. Para lanzarlo: .\scripts\iniciar.ps1" -ForegroundColor Green
