#!/bin/bash

# Stop Demo Applications
# This script stops the demo API and Web applications

set -e

echo "🛑 Stopping Playwright Test Framework Demo Applications..."
echo ""

docker compose down

echo ""
echo "✅ Demo applications stopped successfully!"
echo ""
