param(
    [switch]$SkipInstall
)

$ErrorActionPreference = "Stop"

function Write-Step {
    param([string]$Message)
    Write-Host ""
    Write-Host "==> $Message" -ForegroundColor Cyan
}

function Test-Command {
    param([string]$Name)
    return $null -ne (Get-Command $Name -ErrorAction SilentlyContinue)
}

if (-not (Test-Command "docker")) {
    throw "Docker is not installed or not available in PATH."
}

if (-not (Test-Command "dotnet")) {
    throw ".NET SDK is not installed or not available in PATH."
}

if (-not (Test-Command "npm")) {
    throw "npm is not installed or not available in PATH."
}

$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$frontendPath = Join-Path $repoRoot "frontend"

Write-Step "Starting PostgreSQL on localhost:5433"
docker compose up -d postgres | Out-Host

if (-not $SkipInstall) {
    Write-Step "Restoring backend packages"
    dotnet restore (Join-Path $repoRoot "SponsorshipApproval.sln") | Out-Host

    Write-Step "Installing frontend packages"
    Push-Location $frontendPath
    try {
        npm install | Out-Host
    }
    finally {
        Pop-Location
    }
}

Write-Step "Launching backend API in a new window"
Start-Process powershell -ArgumentList @(
    "-NoExit",
    "-Command",
    "Set-Location '$repoRoot'; dotnet run --project SponsorshipApproval.Api"
)

Write-Step "Launching frontend dev server in a new window"
Start-Process powershell -ArgumentList @(
    "-NoExit",
    "-Command",
    "Set-Location '$frontendPath'; npm run dev"
)

Write-Step "Done"
Write-Host "Frontend: http://localhost:5173" -ForegroundColor Green
Write-Host "Backend API: http://localhost:5000/api" -ForegroundColor Green
Write-Host "Swagger: http://localhost:5000/swagger" -ForegroundColor Green
Write-Host ""
Write-Host "Demo login: requestor@sponsorflow.local / Password123!" -ForegroundColor Yellow
