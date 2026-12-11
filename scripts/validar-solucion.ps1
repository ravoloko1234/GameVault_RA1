$ErrorActionPreference = "Stop"

Write-Host "== GameVault: comprobación local ==" -ForegroundColor Cyan
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
if (-not $dotnet) { throw "No se encuentra .NET SDK. Instala .NET 10 SDK y vuelve a ejecutar este script." }

Write-Host "SDK instalado:"
dotnet --version

Write-Host "Restaurando workloads declarados por la solución (incluye MAUI si está instalado)..."
dotnet workload restore .\MiSolucion.sln

Write-Host "Restaurando paquetes NuGet..."
dotnet restore .\MiSolucion.sln

Write-Host "Compilando la solución..."
dotnet build .\MiSolucion.sln --no-restore

$fullDataset = Join-Path $PSScriptRoot "..\data\vgsales.csv"
if (Test-Path $fullDataset) {
    $rows = (Import-Csv $fullDataset).Count
    Write-Host "Dataset completo detectado: $rows registros." -ForegroundColor Green
    if ($rows -lt 10000) { throw "data\vgsales.csv solo tiene $rows registros; descarga el dataset completo." }
} else {
    Write-Warning "No se encuentra data\vgsales.csv. Usa scripts\descargar-kaggle.ps1 antes de la prueba de importación completa."
}

Write-Host "Comprobando configuración Docker..."
$docker = Get-Command docker -ErrorAction SilentlyContinue
if ($docker) { docker compose config --quiet }
else { Write-Warning "Docker no está instalado; se omite docker compose config." }

Write-Host "Comprobación terminada. Ejecuta las pruebas manuales de docs\PRUEBAS_MANUALES.md." -ForegroundColor Green
