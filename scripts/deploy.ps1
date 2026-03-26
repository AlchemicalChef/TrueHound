#Requires -Modules Az.Accounts, Az.Resources, Az.Kusto

<#
.SYNOPSIS
    Deploys TrueHound infrastructure and application.

.DESCRIPTION
    Deploys Bicep infrastructure, creates Kusto tables, publishes the Function App,
    and grants Microsoft Graph API permissions to the managed identity.

.PARAMETER ResourceGroupName
    Target resource group name.

.PARAMETER Environment
    Deployment environment (dev, staging, prod).

.PARAMETER Location
    Azure region for resource group creation.

.PARAMETER SkipInfra
    Skip Bicep infrastructure deployment.

.PARAMETER SkipKusto
    Skip Kusto table creation.

.PARAMETER SkipPublish
    Skip Function App publishing.
#>

param(
    [Parameter(Mandatory)]
    [string]$ResourceGroupName,

    [ValidateSet('dev', 'staging', 'prod')]
    [string]$Environment = 'dev',

    [string]$Location = 'eastus2',

    [switch]$SkipInfra,
    [switch]$SkipKusto,
    [switch]$SkipPublish
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " TrueHound Deployment — $Environment" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Ensure resource group exists
Write-Host "`n[1/4] Ensuring resource group exists..." -ForegroundColor Yellow
$rg = Get-AzResourceGroup -Name $ResourceGroupName -ErrorAction SilentlyContinue
if (-not $rg) {
    Write-Host "  Creating resource group $ResourceGroupName in $Location"
    New-AzResourceGroup -Name $ResourceGroupName -Location $Location | Out-Null
}

# Deploy Bicep
if (-not $SkipInfra) {
    Write-Host "`n[2/4] Deploying Bicep infrastructure..." -ForegroundColor Yellow
    $deployment = New-AzResourceGroupDeployment `
        -ResourceGroupName $ResourceGroupName `
        -TemplateFile "$repoRoot/infra/main.bicep" `
        -TemplateParameterFile "$repoRoot/infra/parameters/$Environment.bicepparam" `
        -Verbose

    $functionAppName = $deployment.Outputs.functionAppName.Value
    $kustoClusterUri = $deployment.Outputs.kustoClusterUri.Value
    Write-Host "  Function App: $functionAppName" -ForegroundColor Green
    Write-Host "  Kusto Cluster: $kustoClusterUri" -ForegroundColor Green
} else {
    Write-Host "`n[2/4] Skipping infrastructure deployment" -ForegroundColor DarkGray
}

# Create Kusto tables
if (-not $SkipKusto) {
    Write-Host "`n[3/4] Creating Kusto tables..." -ForegroundColor Yellow
    Write-Host "  Run the following KQL script in Kusto Explorer or ADX Web UI:"
    Write-Host "  $repoRoot/scripts/create-kusto-tables.kql" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "  Or use Kusto CLI:" -ForegroundColor DarkGray
    Write-Host "  Kusto.Cli $kustoClusterUri/TrueHound -script:$repoRoot/scripts/create-kusto-tables.kql" -ForegroundColor DarkGray
} else {
    Write-Host "`n[3/4] Skipping Kusto table creation" -ForegroundColor DarkGray
}

# Publish Function App
if (-not $SkipPublish) {
    Write-Host "`n[4/4] Publishing Function App..." -ForegroundColor Yellow
    $publishDir = "$repoRoot/publish"
    dotnet publish "$repoRoot/src/TrueHound.Functions" -c Release -o $publishDir

    $zipPath = "$repoRoot/publish.zip"
    if (Test-Path $zipPath) { Remove-Item $zipPath }
    Compress-Archive -Path "$publishDir/*" -DestinationPath $zipPath

    Publish-AzWebApp -ResourceGroupName $ResourceGroupName -Name $functionAppName -ArchivePath $zipPath -Force

    Remove-Item $publishDir -Recurse -Force
    Remove-Item $zipPath -Force

    Write-Host "  Function App published successfully" -ForegroundColor Green
} else {
    Write-Host "`n[4/4] Skipping Function App publish" -ForegroundColor DarkGray
}

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host " Deployment complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "IMPORTANT: Grant Microsoft Graph API permissions to the Function App managed identity:" -ForegroundColor Yellow
Write-Host "  1. Get the Function App's managed identity object ID from Azure Portal"
Write-Host "  2. Run: Grant-MgServicePrincipalAppRoleAssignment for these permissions:"
Write-Host "     - Directory.Read.All"
Write-Host "     - Application.Read.All"
Write-Host "     - RoleManagement.Read.All"
Write-Host "     - Policy.Read.All"
Write-Host "     - Device.Read.All"
Write-Host "     - AuditLog.Read.All (required for signInActivity)"
Write-Host "     - User.Read.All"
Write-Host "     - Group.Read.All"
Write-Host ""
