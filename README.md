# Playwright Test Framework

An AI-assisted C# and Playwright test automation framework built on .NET 9 and C# 13.

## Overview

This framework provides a comprehensive solution for test automation with support for:

- **Multi-browser testing** (Chromium, Firefox, WebKit)
- **BDD with Reqnroll** for business-readable tests
- **Page Object Model** for maintainable UI tests
- **API testing** with Playwright's APIRequestContext
- **Database testing** with Entity Framework Core
- **Property-based testing** for comprehensive coverage
- **Parallel execution** for fast feedback
- **CI/CD integration** with GitHub Actions
- **AI assistance** through Kiro rules and skills

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- **Docker Desktop** (for running demo applications)
  - [Docker Desktop for Mac](https://docs.docker.com/desktop/install/mac-install/)
  - [Docker Desktop for Windows](https://docs.docker.com/desktop/install/windows-install/)
  - [Docker Engine for Linux](https://docs.docker.com/engine/install/)
- **IDE Options:**
  - **Windows:** [Visual Studio 2022](https://visualstudio.microsoft.com/)
  - **macOS:** [Visual Studio Code](https://code.visualstudio.com/) or [JetBrains Rider](https://www.jetbrains.com/rider/)
  - **Linux:** [Visual Studio Code](https://code.visualstudio.com/) or [JetBrains Rider](https://www.jetbrains.com/rider/)
- [Git](https://git-scm.com/)

### macOS Installation

```bash
# Install .NET 9 SDK via Homebrew
brew install dotnet-sdk

# Install Docker Desktop
brew install --cask docker

# Or download directly from Microsoft
# https://dotnet.microsoft.com/download/dotnet/9.0
```

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd PlaywrightTestFramework
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Install Playwright Browsers

**Windows (PowerShell):**
```bash
pwsh bin/Debug/net9.0/playwright.ps1 install
```

**macOS/Linux:**
```bash
./bin/Debug/net9.0/playwright.sh install
```

**Note:** On macOS, you may need to make the script executable first:
```bash
chmod +x bin/Debug/net9.0/playwright.sh
```

### 4. Build the Solution

```bash
dotnet build
```

### 5. Start Demo Applications

The framework includes demo applications (API and Web) for testing. Start them using Docker Compose:

**macOS/Linux:**
```bash
chmod +x scripts/start-demo-apps.sh
./scripts/start-demo-apps.sh
```

**Windows (PowerShell):**
```powershell
.\scripts\start-demo-apps.ps1
```

**Or manually with Docker Compose:**
```bash
docker compose up -d
```

The demo applications will be available at:
- **Demo API:** http://localhost:5000
- **Demo Web:** http://localhost:5001

### 6. Run Tests

```bash
# Run all tests
dotnet test

# Run specific test project
dotnet test tests/PlaywrightTestFramework.Tests.Unit

# Run with specific filter
dotnet test --filter "Category=Smoke"
```

### 7. Stop Demo Applications

**macOS/Linux:**
```bash
./scripts/stop-demo-apps.sh
```

**Windows (PowerShell):**
```powershell
.\scripts\stop-demo-apps.ps1
```

**Or manually:**
```bash
docker compose down
```

## Project Structure

```
PlaywrightTestFramework/
├── src/
│   ├── PlaywrightTestFramework.Core/          # Core framework components
│   ├── PlaywrightTestFramework.PageObjects/   # Page Object Model classes
│   ├── PlaywrightTestFramework.Api/           # API testing components
│   ├── PlaywrightTestFramework.Data/          # Database testing components
│   └── PlaywrightTestFramework.Mocks/         # Mocking and stubbing support
├── tests/
│   ├── PlaywrightTestFramework.Tests.BDD/     # BDD tests with Reqnroll
│   ├── PlaywrightTestFramework.Tests.Unit/    # Unit tests
│   └── PlaywrightTestFramework.Tests.Integration/ # Integration tests
├── demo/
│   ├── DemoApp.Web/                           # Demo web application
│   └── DemoApp.Api/                           # Demo API application
├── .kiro/                                     # Kiro rules and skills
├── config/                                    # Configuration files
└── .github/workflows/                         # CI/CD workflows
```

## Configuration

Configuration is managed through `appsettings.json` files with environment-specific overrides:

- `appsettings.json` - Base configuration
- `appsettings.Development.json` - Development overrides
- `appsettings.Staging.json` - Staging overrides
- `.env` - Local secrets (not committed to version control)

### Example Configuration

```json
{
  "Browser": {
    "Headless": true,
    "SlowMo": 0,
    "Args": []
  },
  "Api": {
    "BaseUrl": "https://api.example.com",
    "TimeoutSeconds": 30
  },
  "Database": {
    "ConnectionString": "Server=(localdb)\\mssqllocaldb;Database=TestDb;Trusted_Connection=True;",
    "Provider": "SqlServer"
  },
  "Parallel": {
    "MaxDegreeOfParallelism": 4,
    "EnableParallelExecution": true
  }
}
```

## Docker Compose

The demo applications are containerized using Docker Compose for consistent, isolated environments.

### Architecture

```
┌─────────────────────────────────────────┐
│         Docker Network                   │
│                                          │
│  ┌──────────────┐    ┌──────────────┐  │
│  │  Demo API    │    │  Demo Web    │  │
│  │  Port: 5000  │◄───│  Port: 5001  │  │
│  │              │    │              │  │
│  └──────────────┘    └──────────────┘  │
│         ▲                    ▲          │
└─────────┼────────────────────┼──────────┘
          │                    │
          └────────────────────┘
                  │
          ┌───────▼────────┐
          │  Test Runner   │
          │  (Host)        │
          └────────────────┘
```

### Benefits

- **Isolation:** Each test run uses fresh containers
- **Consistency:** Same environment across dev, CI, and team members
- **Parallel Testing:** Multiple test suites can run simultaneously
- **No Conflicts:** No port conflicts or shared state issues
- **Easy Cleanup:** `docker compose down` removes everything

### Docker Commands

```bash
# Start applications
docker compose up -d

# View logs
docker compose logs -f

# View specific service logs
docker compose logs -f demo-api

# Check status
docker compose ps

# Restart services
docker compose restart

# Stop and remove containers
docker compose down

# Rebuild and start
docker compose up -d --build
```

## Kiro Skills

The framework includes AI-powered Kiro skills for intelligent assistance:

### Demo Manager Skill

Manage demo applications with simple natural language commands:

```
"start demo"          → Starts demo API and Web applications
"stop demo"           → Stops demo applications
"restart demo"        → Restarts demo applications
"demo status"         → Shows status of demo apps
"demo logs"           → Views application logs
"rebuild demo"        → Rebuilds and restarts apps
```

The skill automatically detects your operating system and runs the appropriate scripts.

### Test Design Validator (Planned)

Validates that tests follow atomic principles and established patterns.

### Code Quality Validator (Planned)

Enforces DRY principles and detects code duplication.

## Key Features

### Modern C# 13 Features

The framework leverages the latest C# 13 features:

- **Primary constructors** for concise class definitions
- **Collection expressions** for cleaner initialization
- **File-scoped namespaces** for reduced indentation
- **Nullable reference types** for null safety
- **Records** for immutable data models

### Page Object Model

```csharp
public class LoginPage(IPage page, ILogger<LoginPage> logger) : BasePage(page, logger)
{
    private ILocator EmailInput => Page.GetByLabel("Email");
    private ILocator PasswordInput => Page.GetByLabel("Password");
    private ILocator LoginButton => Page.GetByRole(AriaRole.Button, new() { Name = "Log in" });
    
    public async Task<DashboardPage> LoginAsync(string email, string password)
    {
        await EmailInput.FillAsync(email);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
        return new DashboardPage(Page, logger);
    }
}
```

### BDD with Reqnroll

```gherkin
@smoke @authentication
Feature: User Authentication
  As a user
  I want to log in to the application
  So that I can access my account

  Scenario: Successful login with valid credentials
    Given I am on the login page
    When I enter valid credentials
    And I click the login button
    Then I should be redirected to the dashboard
```

### Property-Based Testing

```csharp
[Property]
public Property AuthenticationStateReuse()
{
    return Prop.ForAll<User>(user =>
    {
        // Test that authentication state is reused across tests
        var firstLogin = AuthenticateUser(user);
        var secondLogin = ReuseAuthState(user);
        return firstLogin.SessionId == secondLogin.SessionId;
    });
}
```

## Code Quality

The framework enforces code quality through:

- **StyleCop analyzers** for consistent code style
- **.editorconfig** for IDE-agnostic formatting
- **Nullable reference types** for null safety
- **Treat warnings as errors** for strict compilation
- **XML documentation** for all public APIs

## CI/CD Integration

GitHub Actions workflows are provided for:

- Automated test execution on PR and main branch
- Browser caching for faster builds
- Test report generation and publishing
- Parallel test execution across multiple runners

## Contributing

Please read [CONTRIBUTING.md](CONTRIBUTING.md) for details on our code of conduct and the process for submitting pull requests.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Support

For questions and support, please open an issue in the GitHub repository.
