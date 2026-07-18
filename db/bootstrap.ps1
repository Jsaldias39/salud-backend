<#
.SYNOPSIS
  Reconstruye la base de datos SALUD de cero: schemas -> migraciones EF -> capa física (SQL).
.EXAMPLE
  ./db/bootstrap.ps1 -Port 5739 -User postgres -Password 'xxxx'
.NOTES
  Requiere: psql y dotnet en el PATH (o pasar -Psql / -Dotnet), y el .NET SDK 8 + dotnet-ef.
  PostGIS (para 060) es opcional: si no está instalado, se saltea con aviso.
#>
param(
  [string]$DbHost = 'localhost',
  [int]$Port = 5432,
  [string]$User = 'postgres',
  [string]$Password = '',
  [string]$Database = 'salud',
  [string]$Psql = 'psql',
  [string]$Dotnet = 'dotnet',
  [switch]$RunTests
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot   # carpeta salud-backend
$mig  = Join-Path $PSScriptRoot 'migrations'
if ($Password) { $env:PGPASSWORD = $Password }

function Invoke-Psql([string]$db, [string[]]$rest) {
  # psql escribe NOTICEs benignos a stderr; con ErrorActionPreference=Stop eso abortaria.
  # Juzgamos el exito por el exit code (ON_ERROR_STOP=1 => !=0 solo ante error SQL real).
  $prev = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
  & $Psql -h $DbHost -p $Port -U $User -d $db -v ON_ERROR_STOP=1 @rest 2>&1 | ForEach-Object { "$_" }
  $code = $LASTEXITCODE
  $ErrorActionPreference = $prev
  if ($code -ne 0) { throw "psql fallo (db=$db, exit=$code)" }
}

Write-Host "==> 1. Crear base '$Database' (si no existe)" -ForegroundColor Cyan
# 2>$null: evita que un warning de psql en stderr contamine el resultado (PowerShell lo mezcla).
$exists = (& $Psql -h $DbHost -p $Port -U $User -d postgres -tAc "SELECT 1 FROM pg_database WHERE datname='$Database';" 2>$null | Out-String).Trim()
if ($exists -ne '1') { Invoke-Psql 'postgres' @('-c', "CREATE DATABASE $Database;") } else { Write-Host "   ya existe" }

Write-Host "==> 2. Schemas + extensiones base (000)" -ForegroundColor Cyan
Invoke-Psql $Database @('-f', (Join-Path $mig '000_create_schemas.sql'))

Write-Host "==> 3. Migraciones EF (tablas, columnas, PK, FKs)" -ForegroundColor Cyan
$env:SALUD_DB = "Host=$DbHost;Port=$Port;Database=$Database;Username=$User;Password=$Password"
& $Dotnet ef database update -p (Join-Path $root 'src/Salud.Infrastructure') -s (Join-Path $root 'src/Salud.Infrastructure')
if ($LASTEXITCODE -ne 0) { throw "dotnet ef database update fallo" }

Write-Host "==> 4. Capa física (SQL)" -ForegroundColor Cyan
$scripts = @('019_app_role.sql','020_rls_policies.sql','030_polymorphic.sql','040_valuex.sql','050_partitioning.sql')
foreach ($s in $scripts) { Write-Host "   $s"; Invoke-Psql $Database @('-q','-f', (Join-Path $mig $s)) }

# 060 PostGIS: solo si la extensión está disponible
$pg = (& $Psql -h $DbHost -p $Port -U $User -d $Database -tAc "SELECT 1 FROM pg_available_extensions WHERE name='postgis';" 2>$null | Out-String).Trim()
if ($pg -eq '1') { Write-Host "   060_postgis.sql"; Invoke-Psql $Database @('-q','-f', (Join-Path $mig '060_postgis.sql')) }
else { Write-Host "   060_postgis.sql SALTEADO (PostGIS no instalado). Instalar y correr manualmente." -ForegroundColor Yellow }

Write-Host "   070_hardening_constraints.sql"; Invoke-Psql $Database @('-q','-f', (Join-Path $mig '070_hardening_constraints.sql'))

Write-Host "==> LISTO. Base '$Database' reconstruida." -ForegroundColor Green
if ($RunTests) { & (Join-Path $PSScriptRoot 'run_tests.ps1') -DbHost $DbHost -Port $Port -User $User -Password $Password -Database $Database -Psql $Psql }