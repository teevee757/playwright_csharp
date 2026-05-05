#!/bin/bash

# Start Demo Applications using Docker Compose
# This script starts the demo API and Web applications for testing

set -e

echo "🚀 Starting Playwright Test Framework Demo Applications..."
echo ""

# Check if Docker is installed
if ! command -v docker &> /dev/null; then
    echo "❌ Error: Docker is not installed"
    echo "Please install Docker from https://www.docker.com/get-started"
    exit 1
fi

# Check if Docker Compose is available
if ! docker compose version &> /dev/null; then
    echo "❌ Error: Docker Compose is not available"
    echo "Please install Docker Compose or update Docker Desktop"
    exit 1
fi

# Start the services
echo "📦 Building and starting services..."
docker compose up -d --build

# Wait for services to be healthy
echo ""
echo "⏳ Waiting for services to be healthy..."

# Wait for API
echo -n "Waiting for Demo API (http://localhost:5000)... "
timeout=60
elapsed=0
while [ $elapsed -lt $timeout ]; do
    if curl -sf http://localhost:5000/health > /dev/null 2>&1; then
        echo "✅ Ready"
        break
    fi
    sleep 2
    elapsed=$((elapsed + 2))
done

if [ $elapsed -ge $timeout ]; then
    echo "❌ Timeout"
    echo "API failed to start. Check logs with: docker compose logs demo-api"
    exit 1
fi

# Wait for Web
echo -n "Waiting for Demo Web (http://localhost:5001)... "
elapsed=0
while [ $elapsed -lt $timeout ]; do
    if curl -sf http://localhost:5001/health > /dev/null 2>&1; then
        echo "✅ Ready"
        break
    fi
    sleep 2
    elapsed=$((elapsed + 2))
done

if [ $elapsed -ge $timeout ]; then
    echo "❌ Timeout"
    echo "Web app failed to start. Check logs with: docker compose logs demo-web"
    exit 1
fi

echo ""
echo "✅ Demo applications are running!"
echo ""
echo "📍 Endpoints:"
echo "   - Demo API: http://localhost:5000"
echo "   - Demo Web: http://localhost:5001"
echo ""
echo "📋 Useful commands:"
echo "   - View logs:        docker compose logs -f"
echo "   - Stop apps:        docker compose down"
echo "   - Restart apps:     docker compose restart"
echo "   - View status:      docker compose ps"
echo ""
echo "🧪 You can now run tests:"
echo "   dotnet test"
echo ""
