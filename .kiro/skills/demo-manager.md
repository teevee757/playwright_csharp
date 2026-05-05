---
name: Demo Manager
description: Manages demo applications (start, stop, status, logs) using simple commands
keywords: [demo, start, stop, restart, logs, status, docker, applications]
---

# Demo Manager Skill

This skill provides simple commands to manage the Playwright Test Framework demo applications.

## Capabilities

The Demo Manager skill responds to natural language commands and executes the appropriate Docker Compose operations.

## Supported Commands

### Start Demo Applications

**Trigger phrases:**
- "start demo"
- "start demo apps"
- "start demo applications"
- "launch demo"
- "run demo apps"
- "bring up demo"

**Action:**
Executes the appropriate start script based on the operating system:
- **macOS/Linux:** `./scripts/start-demo-apps.sh`
- **Windows:** `.\scripts\start-demo-apps.ps1`

**What it does:**
1. Builds Docker images if needed
2. Starts demo-api on port 5000
3. Starts demo-web on port 5001
4. Waits for health checks to pass
5. Displays endpoints and useful commands

---

### Stop Demo Applications

**Trigger phrases:**
- "stop demo"
- "stop demo apps"
- "stop demo applications"
- "shut down demo"
- "kill demo apps"
- "bring down demo"

**Action:**
Executes the appropriate stop script based on the operating system:
- **macOS/Linux:** `./scripts/stop-demo-apps.sh`
- **Windows:** `.\scripts\stop-demo-apps.ps1`

**What it does:**
1. Stops all demo containers
2. Removes containers
3. Cleans up resources

---

### Restart Demo Applications

**Trigger phrases:**
- "restart demo"
- "restart demo apps"
- "restart demo applications"
- "reboot demo"

**Action:**
Executes: `docker compose restart`

**What it does:**
1. Restarts both demo-api and demo-web containers
2. Preserves container state
3. Faster than stop + start

---

### Check Demo Status

**Trigger phrases:**
- "demo status"
- "check demo"
- "are demo apps running"
- "demo health"
- "is demo up"

**Action:**
Executes: `docker compose ps`

**What it does:**
1. Shows status of all demo containers
2. Displays ports and health status
3. Shows uptime

---

### View Demo Logs

**Trigger phrases:**
- "demo logs"
- "show demo logs"
- "view demo logs"
- "tail demo logs"
- "demo output"

**Action:**
Executes: `docker compose logs -f --tail=100`

**What it does:**
1. Shows last 100 lines of logs
2. Follows logs in real-time (Ctrl+C to exit)
3. Shows logs from both API and Web

**Variations:**
- "api logs" → `docker compose logs -f demo-api`
- "web logs" → `docker compose logs -f demo-web`

---

### Rebuild Demo Applications

**Trigger phrases:**
- "rebuild demo"
- "rebuild demo apps"
- "rebuild demo applications"
- "build demo from scratch"

**Action:**
Executes: `docker compose up -d --build --force-recreate`

**What it does:**
1. Rebuilds Docker images from Dockerfiles
2. Recreates containers
3. Starts applications
4. Useful after code changes

---

## Implementation Instructions

When the user provides a command matching any of the trigger phrases above:

1. **Detect the operating system** from the system context
2. **Select the appropriate command** based on OS and trigger phrase
3. **Execute the command** using the `executeBash` tool
4. **Report the result** to the user with clear status

### Example Execution Flow

**User says:** "start demo"

**Agent should:**
1. Check OS (macOS in this case)
2. Execute: `./scripts/start-demo-apps.sh`
3. Wait for completion
4. Report: "✅ Demo applications started successfully! API: http://localhost:5000, Web: http://localhost:5001"

**User says:** "demo logs"

**Agent should:**
1. Execute: `docker compose logs -f --tail=100`
2. Show the output
3. Inform: "Showing demo logs (Ctrl+C to stop following)"

## Error Handling

If a command fails:
1. Show the error message
2. Suggest troubleshooting steps:
   - Check if Docker is running
   - Check if ports 5000/5001 are available
   - Try `docker compose down` and start again
   - View logs with `docker compose logs`

## Quick Reference

| Command | Action |
|---------|--------|
| start demo | Start demo applications |
| stop demo | Stop demo applications |
| restart demo | Restart demo applications |
| demo status | Check if apps are running |
| demo logs | View application logs |
| api logs | View API logs only |
| web logs | View Web logs only |
| rebuild demo | Rebuild and restart apps |

## Integration with Tests

After starting demo apps, remind the user they can now run tests:
```bash
dotnet test
dotnet test --filter "Category=Smoke"
```

## Notes

- Demo apps must be running before executing tests
- Apps run on ports 5000 (API) and 5001 (Web)
- Health checks ensure apps are ready before tests run
- Use `stop demo` to free up resources when done
- Docker Desktop must be installed and running
