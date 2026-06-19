<#
.SYNOPSIS
    Publica a EBL.FIG.Process.Identity.Api no IIS local.

.DESCRIPTION
    Executa dotnet publish, para o site IIS, copia os artefactos e reinicia o site.

.PARAMETER SiteName
    Nome do site no IIS. Default: EBL.Identity.API

.PARAMETER PublishPath
    Caminho de destino da publicação. Default: C:\inetpub\wwwroot\EBL.Identity.API

.PARAMETER Configuration
    Configuração de build. Default: Release

.EXAMPLE
    .\publish-iis-local.ps1

.EXAMPLE
    .\publish-iis-local.ps1 -SiteName "EBL.Identity.API" -PublishPath "C:\inetpub\wwwroot\EBL.Identity.API" -Configuration "Release"
#>

[CmdletBinding()]
param(
    [string]$SiteName    = "EBL.Identity.API",
    [string]$PublishPath = "C:\inetpub\wwwroot\EBL.Identity.API",
    [string]$Configuration = "Release"
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$ProjectRoot  = Split-Path -Parent $PSScriptRoot
$ProjectFile  = Join-Path $ProjectRoot "src\EBL.FIG.Process.Identity.Api\EBL.FIG.Process.Identity.Api.csproj"
$OutputPath   = Join-Path $ProjectRoot "publish-output"

# ---------------------------------------------------------------------------
# 1. Validar WebAdministration
# ---------------------------------------------------------------------------
Write-Host "[1/5] A verificar modulo WebAdministration..." -ForegroundColor Cyan

if (-not (Get-Module -ListAvailable -Name "WebAdministration")) {
    Write-Error @"
O modulo 'WebAdministration' nao esta disponivel nesta maquina.
Verifique se o IIS e o modulo de gestao do IIS estao instalados:
  - Adicionar/Remover Funcionalidades do Windows
    -> Internet Information Services
    -> Ferramentas de Gestao Web
    -> Consola de Gestao do IIS
"@
    exit 1
}

Import-Module WebAdministration

# ---------------------------------------------------------------------------
# 2. dotnet publish
# ---------------------------------------------------------------------------
Write-Host "[2/5] A publicar o projeto ($Configuration)..." -ForegroundColor Cyan

if (-not (Test-Path $ProjectFile)) {
    Write-Error "Ficheiro de projeto nao encontrado: $ProjectFile"
    exit 1
}

if (Test-Path $OutputPath) {
    Remove-Item $OutputPath -Recurse -Force
}

dotnet publish $ProjectFile `
    --configuration $Configuration `
    --runtime win-x64 `
    --self-contained false `
    --output $OutputPath `
    --no-restore

if ($LASTEXITCODE -ne 0) {
    Write-Error "dotnet publish falhou com codigo $LASTEXITCODE"
    exit $LASTEXITCODE
}

# ---------------------------------------------------------------------------
# 3. Parar o site IIS
# ---------------------------------------------------------------------------
Write-Host "[3/5] A parar o site IIS '$SiteName'..." -ForegroundColor Cyan

$site = Get-WebSite -Name $SiteName -ErrorAction SilentlyContinue

if ($null -eq $site) {
    Write-Warning "Site '$SiteName' nao encontrado no IIS. Os ficheiros serao copiados mas o site nao sera (re)iniciado."
} else {
    if ($site.State -eq "Started") {
        Stop-WebSite -Name $SiteName
        Write-Host "  Site '$SiteName' parado." -ForegroundColor Green
    } else {
        Write-Host "  Site '$SiteName' ja estava parado." -ForegroundColor Yellow
    }
}

# ---------------------------------------------------------------------------
# 4. Copiar artefactos
# ---------------------------------------------------------------------------
Write-Host "[4/5] A copiar artefactos para '$PublishPath'..." -ForegroundColor Cyan

if (-not (Test-Path $PublishPath)) {
    New-Item -ItemType Directory -Force -Path $PublishPath | Out-Null
    Write-Host "  Directorio criado: $PublishPath" -ForegroundColor Green
}

# Preservar appsettings locais — copiar tudo excepto appsettings.*.json ja existentes no destino
Get-ChildItem $OutputPath | ForEach-Object {
    $destFile = Join-Path $PublishPath $_.Name
    $isAppSettings = $_.Name -like "appsettings.*.json"

    if ($isAppSettings -and (Test-Path $destFile)) {
        Write-Host "  Preservado: $($_.Name)" -ForegroundColor Yellow
    } else {
        Copy-Item $_.FullName -Destination $destFile -Force -Recurse
    }
}

Write-Host "  Copia concluida." -ForegroundColor Green

# ---------------------------------------------------------------------------
# 5. Iniciar o site IIS
# ---------------------------------------------------------------------------
Write-Host "[5/5] A iniciar o site IIS '$SiteName'..." -ForegroundColor Cyan

if ($null -ne $site) {
    Start-WebSite -Name $SiteName
    $updatedSite = Get-WebSite -Name $SiteName
    Write-Host "  Site '$SiteName' estado: $($updatedSite.State)" -ForegroundColor Green
} else {
    Write-Warning "Site '$SiteName' nao existe no IIS. Crie o site manualmente apontando para '$PublishPath'."
}

# ---------------------------------------------------------------------------
# Concluido
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "Publicacao concluida com sucesso!" -ForegroundColor Green
Write-Host "  Site    : $SiteName" -ForegroundColor White
Write-Host "  Destino : $PublishPath" -ForegroundColor White
