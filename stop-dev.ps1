$ErrorActionPreference = "Continue"

Write-Host ""
Write-Host "==> Stopping Docker PostgreSQL" -ForegroundColor Cyan
docker compose down

Write-Host ""
Write-Host "Backend and frontend were started in separate PowerShell windows." -ForegroundColor Yellow
Write-Host "Close those windows to stop the API and frontend dev server." -ForegroundColor Yellow
