[CmdletBinding()]
param(
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$dataPath = Join-Path $projectRoot 'data'
$csvPath = Join-Path $dataPath 'vgsales.csv'
New-Item -ItemType Directory -Force -Path $dataPath | Out-Null

Write-Host 'GameVault · descarga del dataset Video Game Sales de Kaggle' -ForegroundColor Cyan
Write-Host 'Dataset: gregorut/videogamesales'

# La API de Kaggle requiere que el alumno acepte los términos del dataset y configure
# sus credenciales personales. El token nunca se incluye en el repositorio.
$kaggleCommand = Get-Command kaggle -ErrorAction SilentlyContinue
if (-not $kaggleCommand) {
    $pythonCommand = Get-Command python -ErrorAction SilentlyContinue
    if (-not $pythonCommand) {
        $pythonCommand = Get-Command py -ErrorAction SilentlyContinue
    }
    if (-not $pythonCommand) {
        throw 'No se encuentra Python. Instala Python 3 y vuelve a ejecutar este script.'
    }

    Write-Host 'Instalando Kaggle CLI para el usuario actual...'
    & $pythonCommand.Source -m pip install --user --upgrade kaggle
    if ($LASTEXITCODE -ne 0) { throw 'No se pudo instalar Kaggle CLI.' }

    $scriptsDirectory = & $pythonCommand.Source -c "import sysconfig; print(sysconfig.get_path('scripts', scheme='nt_user'))"
    $candidate = Join-Path $scriptsDirectory 'kaggle.exe'
    if (Test-Path $candidate) {
        $kaggleExe = $candidate
    }
    else {
        $kaggleCommand = Get-Command kaggle -ErrorAction SilentlyContinue
        if (-not $kaggleCommand) { throw 'Kaggle CLI instalado pero kaggle.exe no está en PATH. Añade la carpeta Scripts de Python al PATH y vuelve a ejecutar.' }
        $kaggleExe = $kaggleCommand.Source
    }
}
else {
    $kaggleExe = $kaggleCommand.Source
}

$credentialsFile = Join-Path $HOME '.kaggle\kaggle.json'
$hasEnvironmentCredentials =
    (-not [string]::IsNullOrWhiteSpace($env:KAGGLE_USERNAME) -and -not [string]::IsNullOrWhiteSpace($env:KAGGLE_KEY)) -or
    (-not [string]::IsNullOrWhiteSpace($env:KAGGLE_API_TOKEN))
if (-not (Test-Path $credentialsFile) -and -not $hasEnvironmentCredentials) {
    throw @'
No se han encontrado credenciales de Kaggle.
1. Inicia sesión en Kaggle y acepta las condiciones de uso del dataset.
2. Genera/descarga tu token de API desde la configuración de tu cuenta.
3. Guarda kaggle.json en %USERPROFILE%\.kaggle\kaggle.json (o configura KAGGLE_USERNAME/KAGGLE_KEY).
4. Ejecuta de nuevo scripts\descargar-kaggle.ps1.
El archivo de credenciales no debe subirse a GitHub.
'@
}

if ((Test-Path $csvPath) -and -not $Force) {
    $answer = Read-Host 'Ya existe data\vgsales.csv. ¿Quieres reemplazarlo? (S/N)'
    if ($answer -notin @('S', 's', 'SI', 'si', 'Sí', 'sí')) {
        Write-Host 'Descarga cancelada; se conserva el fichero existente.' -ForegroundColor Yellow
        exit 0
    }
}

Write-Host 'Descargando el fichero original desde Kaggle...'
& $kaggleExe datasets download -d gregorut/videogamesales --path $dataPath --unzip --force
if ($LASTEXITCODE -ne 0) { throw 'Kaggle CLI no pudo descargar el dataset. Comprueba conexión, credenciales y permisos.' }

if (-not (Test-Path $csvPath)) {
    throw "La descarga terminó, pero no se ha encontrado $csvPath. Comprueba el contenido del ZIP descargado."
}

$header = (Get-Content -Path $csvPath -TotalCount 1 -Encoding UTF8).TrimStart([char]0xFEFF)
$required = @('Rank','Name','Platform','Year','Genre','Publisher','NA_Sales','EU_Sales','JP_Sales','Other_Sales','Global_Sales')
$actual = $header.Split(',') | ForEach-Object { $_.Trim().Trim('"') }
$missing = $required | Where-Object { $_ -notin $actual }
if ($missing.Count -gt 0) {
    throw "El CSV descargado no contiene las columnas esperadas: $($missing -join ', ')."
}

$rowCount = (Import-Csv -Path $csvPath).Count
if ($rowCount -lt 10000) {
    throw "El fichero tiene solo $rowCount registros. No parece ser el dataset completo esperado."
}

Write-Host "Dataset descargado y validado: $rowCount registros." -ForegroundColor Green
Write-Host "Fichero: $csvPath"
Write-Host 'Ahora puedes importarlo desde la ventana de Configuración / Importación de GameVault.' -ForegroundColor Green
