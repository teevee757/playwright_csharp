# Kiro Skills

This directory contains Kiro skills that provide AI-powered assistance for the Playwright Test Framework.

## What are Kiro Skills?

Kiro skills are AI-powered capabilities that understand natural language commands and execute complex operations. They make working with the framework easier by translating simple commands into the appropriate technical actions.

## Available Skills

### 1. Demo Manager (`demo-manager.md`)

**Purpose:** Manage demo applications with simple commands

**Example Usage:**
```
You: "start demo"
Kiro: ✅ Starting demo applications...
      [Executes ./scripts/start-demo-apps.sh]
      Demo API: http://localhost:5000
      Demo Web: http://localhost:5001

You: "demo status"
Kiro: [Shows Docker container status]

You: "stop demo"
Kiro: ✅ Demo applications stopped
```

**Supported Commands:**
- Start: "start demo", "launch demo", "run demo apps"
- Stop: "stop demo", "shut down demo", "kill demo"
- Status: "demo status", "check demo", "is demo running"
- Logs: "demo logs", "show logs", "api logs", "web logs"
- Restart: "restart demo", "reboot demo"
- Rebuild: "rebuild demo", "build demo from scratch"

### 2. Test Design Validator (Planned)

**Purpose:** Validate test scenarios follow atomic principles

**Planned Features:**
- Detect multiple behaviors in single test
- Suggest test decomposition
- Validate naming conventions
- Check for duplicate coverage

### 3. Code Quality Validator (Planned)

**Purpose:** Enforce DRY principles and detect duplication

**Planned Features:**
- Detect duplicate scenarios
- Identify repeated code patterns
- Suggest refactoring to reusable components
- Validate proper abstraction levels

## How Skills Work

1. **Natural Language Processing:** Skills understand various ways of expressing the same command
2. **Context Awareness:** Skills know your operating system and project structure
3. **Automatic Execution:** Skills run the appropriate commands for your environment
4. **Clear Feedback:** Skills provide status updates and helpful messages

## Using Skills

Simply chat with Kiro using natural language:

```
"start demo"
"show me the demo logs"
"are the demo apps running?"
"rebuild the demo applications"
```

Kiro will understand your intent and execute the appropriate actions.

## Skill Development

Skills are defined in Markdown files with:
- **Frontmatter:** Name, description, keywords
- **Capabilities:** What the skill can do
- **Trigger Phrases:** Natural language patterns
- **Actions:** Commands to execute
- **Error Handling:** How to handle failures

## Best Practices

1. **Use natural language:** Don't memorize exact commands
2. **Be conversational:** "Can you start the demo?" works just as well as "start demo"
3. **Ask for help:** "How do I check if demo is running?"
4. **Combine with other tasks:** "Start demo and run smoke tests"

## Troubleshooting

If a skill doesn't work:
1. Check that the skill file exists in `.kiro/skills/`
2. Verify Docker is installed (for Demo Manager)
3. Ensure scripts have execute permissions (macOS/Linux)
4. Try being more specific: "start demo applications"

## Contributing Skills

To add a new skill:
1. Create a new `.md` file in `.kiro/skills/`
2. Add frontmatter with name, description, keywords
3. Document trigger phrases and actions
4. Test with various natural language inputs
5. Update this README
