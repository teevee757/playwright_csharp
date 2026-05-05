# Start Demo Applications using Docker Compose
# This script starts the demo API and Web applications for testing

$ErrorActionPreference = "Stop"

Write-Host "🚀 Starting Playwright Test Framework Demo Applications..." -ForegroundColor Cyan
Write-Host ""

# Check if Docker is installed
if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
    Write-Host "❌ Error: Docker is not installed" -ForegroundColor Red
    Write-Host "Please install Docker from https://www.docker.com/get-started"
    exit 1
}

# Check if Docker Compose is available
try {
    docker compose version | Out-Null
} catch {
    Write-Host "❌ Error: Docker Compose is not available" -ForegroundColor Red
    Write-Host "Please install Docker Compose or update Docker Desktop"
    exit 1
}

# Start the services
Write-Host "📦 Building and starting services..." -ForegroundColor Yellow
docker compose up -d --build

# Wait for services to be healthy
Write-Host ""
Write-Host "⏳ Waiting for services to be healthy..." -ForegroundColor Yellow

# Wait for API
Write-Host -NoNewline "Waiting for Demo API (http://localhost:5000)... "
$timeout = 60
$elapsed = 0
$apiReady = $false

while ($elapsed -lt $timeout) {
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:5000/health" -UseBasicParsing -TimeoutSec 2 -ErrorAction SilentlyContinue
        if ($response.StatusCode -eq 200) {
            Write-Host "✅ Ready" -ForegroundColor Green
            $apiReady = $true
            break
        }
    } catch {
        # Service not ready yet
    }
    Start-Sleep -Seconds 2
    $elapsed += 2
}

if (-not $apiReady) {
    Write-Host "❌ Timeout" -ForegroundColor Red
    Write-Host "API failed to start. Check logs with: docker compose logs demo-api"
    exit 1
}

# Wait for Web
Write-Host -NoNewline "Waiting for Demo Web (http://localhost:5001)... "
$elapsed = 0
$webReady = $false

while ($elapsed -lt $timeout) {
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:5001/health" -UseBasicParsing -TimeoutSec 2 -ErrorAction SilentlyContinue
        if ($response.StatusCode -eq 200) {
            Write-Host "✅ Ready" -ForegroundColor Green
            $webReady = $true
            break
        }
    } catch {
        # Service not ready yet
    }
    Start-Sleep -Seconds 2
    $elapsed += 2
}

if (-not $webReady) {
    Write-Host "❌ Timeout" -ForegroundColor Red
    Write-Host "Web app failed to start. Check logs with: docker compose logs demo-web"
    exit 1
}

Write-Host ""
Write-Host "✅ Demo applications are running!" -ForegroundColor Green
Write-Host ""
Write-Host "📍 Endpoints:" -ForegroundColor Cyan
Write-Host "   - Demo API: http://localhost:5000"
Write-Host "   - Demo Web: http://localhost:5001"
Write-Host ""
Write-Host "📋 Useful commands:" -ForegroundColor Cyan
Write-Host "   - View logs:        docker compose logs -f"
Write-Host "   - Stop apps:        docker compose down"
Write-Host "   - Restart apps:     docker compose restart"
Write-Host "   - View status:      docker compose ps"
Write-Host ""
Write-Host "🧪 You can now run tests:" -ForegroundColor Cyan
Write-Host "   dotnet test"
Write-Host ""
