# Scripts Directory

This directory contains helper scripts for managing the Playwright Test Framework.

## Available Scripts

### Demo Application Management

#### `start-demo-apps.sh` / `start-demo-apps.ps1`
Starts the demo API and Web applications using Docker Compose.

**Features:**
- Builds and starts Docker containers
- Waits for health checks to pass
- Provides clear status messages
- Shows useful commands for managing apps

**Usage:**
```bash
# macOS/Linux
chmod +x start-demo-apps.sh
./start-demo-apps.sh

# Windows
.\start-demo-apps.ps1
```

#### `stop-demo-apps.sh` / `stop-demo-apps.ps1`
Stops and removes the demo application containers.

**Usage:**
```bash
# macOS/Linux
./stop-demo-apps.sh

# Windows
.\stop-demo-apps.ps1
```

## Making Scripts Executable (macOS/Linux)

```bash
chmod +x scripts/*.sh
```

## Script Conventions

- `.sh` files are for macOS/Linux (Bash)
- `.ps1` files are for Windows (PowerShell)
- All scripts include error handling and clear output
- Scripts exit with non-zero code on failure
