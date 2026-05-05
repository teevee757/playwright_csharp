# Docker Setup Guide

This guide explains how to use Docker Compose to run the demo applications for testing.

## Quick Start

### Start Demo Applications

**macOS/Linux:**
```bash
chmod +x scripts/start-demo-apps.sh
./scripts/start-demo-apps.sh
```

**Windows (PowerShell):**
```powershell
.\scripts\start-demo-apps.ps1
```

**Manual:**
```bash
docker compose up -d
```

### Run Tests

```bash
dotnet test
```

### Stop Demo Applications

**macOS/Linux:**
```bash
./scripts/stop-demo-apps.sh
```

**Windows (PowerShell):**
```powershell
.\scripts\stop-demo-apps.ps1
```

**Manual:**
```bash
docker compose down
```

## Architecture

The Docker Compose setup includes:

- **demo-api** - REST API service (port 5000)
- **demo-web** - Web application (port 5001)
- **playwright-network** - Isolated Docker network

### Service Configuration

```yaml
services:
  demo-api:
    ports: ["5000:8080"]
    healthcheck: /health endpoint
    
  demo-web:
    ports: ["5001:8080"]
    depends_on: demo-api (with health check)
    healthcheck: /health endpoint
```

## Common Workflows

### Development Workflow

```bash
# 1. Start demo apps
./scripts/start-demo-apps.sh

# 2. Run tests during development
dotnet test --filter "Category=Smoke"
dotnet test --filter "Category=Integration"

# 3. View logs if needed
docker compose logs -f

# 4. Stop when done
./scripts/stop-demo-apps.sh
```

### CI/CD Workflow

```bash
# 1. Start apps
docker compose up -d

# 2. Wait for health checks
timeout 60 bash -c 'until curl -sf http://localhost:5000/health; do sleep 2; done'
timeout 60 bash -c 'until curl -sf http://localhost:5001/health; do sleep 2; done'

# 3. Run all test suites
dotnet test --filter "Category=Smoke"
dotnet test --filter "Category=Integration"
dotnet test --filter "Category=Regression"

# 4. Cleanup
docker compose down
```

### Parallel Test Execution

Docker Compose allows multiple test suites to run in parallel against the same demo applications:

```bash
# Start apps once
docker compose up -d

# Run test suites in parallel (different terminals or CI jobs)
dotnet test --filter "Category=Smoke" &
dotnet test --filter "Category=Integration" &
dotnet test --filter "Category=API" &
wait

# Stop apps once
docker compose down
```

## Troubleshooting

### Services Not Starting

```bash
# Check service status
docker compose ps

# View logs
docker compose logs demo-api
docker compose logs demo-web

# Restart services
docker compose restart
```

### Port Conflicts

If ports 5000 or 5001 are already in use:

```bash
# Check what's using the ports
# macOS/Linux
lsof -i :5000
lsof -i :5001

# Windows
netstat -ano | findstr :5000
netstat -ano | findstr :5001

# Stop conflicting services or modify docker-compose.yml ports
```

### Health Check Failures

```bash
# Check if services are responding
curl http://localhost:5000/health
curl http://localhost:5001/health

# View detailed logs
docker compose logs -f demo-api
docker compose logs -f demo-web
```

### Clean Slate

```bash
# Stop and remove everything
docker compose down -v

# Remove images
docker compose down --rmi all

# Rebuild from scratch
docker compose up -d --build --force-recreate
```

## Advanced Usage

### Custom Configuration

Create a `docker-compose.override.yml` file for local customization:

```yaml
version: '3.8'

services:
  demo-api:
    environment:
      - CUSTOM_SETTING=value
    ports:
      - "5002:8080"  # Use different port
```

### Debugging

Run services in foreground to see logs:

```bash
docker compose up
```

Attach to a running container:

```bash
docker compose exec demo-api bash
```

### Performance

View resource usage:

```bash
docker stats
```

## Best Practices

1. **Always use health checks** - Wait for services to be ready before running tests
2. **Clean up after tests** - Run `docker compose down` to free resources
3. **Use scripts** - The provided scripts handle health checks automatically
4. **Monitor logs** - Use `docker compose logs -f` to debug issues
5. **Rebuild when needed** - Use `--build` flag after code changes

## Integration with Tests

Tests should assume demo applications are already running. The test framework does NOT start/stop Docker containers - this is handled externally:

- **Local development:** Start apps manually with scripts
- **CI/CD:** GitHub Actions starts apps before running tests
- **Team environments:** Apps can run continuously on shared infrastructure

This separation ensures:
- ✅ Tests run faster (no startup overhead per test run)
- ✅ Parallel execution works correctly (no conflicts)
- ✅ Flexibility in deployment (Docker, Kubernetes, bare metal, etc.)
- ✅ Clear separation of concerns (tests vs infrastructure)
