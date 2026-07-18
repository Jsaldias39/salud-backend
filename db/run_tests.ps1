<#  Corre todas las pruebas de la capa física (db/tests/*.sql) como superusuario.
    ./db/run_tests.ps1 -Port 5739 -User postgres -Password 'xxxx'  #>
param(
  [string]$DbHost = 'localhost', [int]$Port = 5432, [string]$User = 'postgres',
  [string]$Password = '', [string]$Database = 'salud', [string]$Psql = 'psql'
)
if ($Password) { $env:PGPASSWORD = $Password }
$tests = Get-ChildItem (Join-Path $PSScriptRoot 'tests') -Filter '*.sql' | Sort-Object Name
foreach ($t in $tests) {
  Write-Host "`n===== $($t.Name) =====" -ForegroundColor Cyan
  & $Psql -h $DbHost -p $Port -U $User -d $Database -f $t.FullName
}
Write-Host "`nNota: los INSERT 'DEBE fallar' muestran ERROR a proposito (el constraint los rechazo)." -ForegroundColor Yellow