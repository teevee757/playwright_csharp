# Stop Demo Applications
# This script stops the demo API and Web applications

$ErrorActionPreference = "Stop"

Write-Host "🛑 Stopping Playwright Test Framework Demo Applications..." -ForegroundColor Cyan
Write-Host ""

docker compose down

Write-Host ""
Write-Host "✅ Demo applications stopped successfully!" -ForegroundColor Green
Write-Host ""
