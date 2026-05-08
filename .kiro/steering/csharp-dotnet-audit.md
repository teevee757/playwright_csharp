---
inclusion: manual
contextKey: csharp-audit
---

# C# 13 & .NET 9 Best Practices Audit

You are conducting a **critical code review** of C# and .NET implementation. Enforce modern C# 13 and .NET 9 standards.

## Audit Checklist

### 1. Modern C# 13 Features
- [ ] Are primary constructors used for simple classes?
- [ ] Are collection expressions used (`[]` instead of `new[]` or `Array.Empty`)?
- [ ] Are file-scoped namespaces used?
- [ ] Are global usings leveraged to reduce boilerplate?
- [ ] Are record types used for immutable data?
- [ ] Are pattern matching features utilized?
- [ ] Are nullable reference types enabled and respected?

**Red Flags:**
- Old-style constructors with simple field assignments
- `new string[]` or `new List<T>()` instead of `[]`
- Namespace blocks with braces
- Repetitive using statements across files
- Classes used for DTOs instead of records
- Null checks instead of pattern matching

### 2. Nullable Reference Types
- [ ] Is `<Nullable>enable</Nullable>` in all .csproj files?
- [ ] Are nullable annotations correct (`?` for nullable)?
- [ ] Are null checks performed before dereferencing?
- [ ] Is null-forgiving operator (`!`) used sparingly and justified?
- [ ] Are nullable warnings treated as errors?

**Red Flags:**
- Nullable disabled or warnings suppressed
- Excessive use of `!` operator
- Missing null checks on nullable parameters
- Returning null from non-nullable methods
- Ignoring nullable warnings

### 3. Async/Await Best Practices
- [ ] Are async methods suffixed with `Async`?
- [ ] Is `ConfigureAwait(false)` used in library code?
- [ ] Are `ValueTask` used for hot paths?
- [ ] Are async streams (`IAsyncEnumerable`) used appropriately?
- [ ] Are cancellation tokens passed through async chains?

**Red Flags:**
- Async methods without `Async` suffix
- Missing `ConfigureAwait(false)` in libraries
- `Task.Run` wrapping sync code unnecessarily
- Async void methods (except event handlers)
- Missing `CancellationToken` parameters

### 4. Dependency Injection & IoC
- [ ] Are dependencies injected via constructor?
- [ ] Are services registered with appropriate lifetimes?
- [ ] Are interfaces used for abstraction?
- [ ] Is service locator anti-pattern avoided?
- [ ] Are factory patterns used for complex object creation?

**Red Flags:**
- `new` keyword for service instantiation
- Static dependencies
- Service locator pattern
- Incorrect service lifetimes (Singleton for stateful services)
- Constructor with too many parameters (>5)

### 5. SOLID Principles
- [ ] **S**ingle Responsibility: Does each class have one reason to change?
- [ ] **O**pen/Closed: Are classes open for extension, closed for modification?
- [ ] **L**iskov Substitution: Can derived classes replace base classes?
- [ ] **I**nterface Segregation: Are interfaces focused and minimal?
- [ ] **D**ependency Inversion: Do high-level modules depend on abstractions?

**Red Flags:**
- God classes with multiple responsibilities
- Modifying existing classes instead of extending
- Derived classes breaking base class contracts
- Fat interfaces with unrelated methods
- Direct dependencies on concrete implementations

### 6. Exception Handling
- [ ] Are specific exceptions caught, not generic `Exception`?
- [ ] Are exceptions logged with context?
- [ ] Are custom exceptions used for domain errors?
- [ ] Is exception handling at appropriate boundaries?
- [ ] Are resources properly disposed (using statements)?

**Red Flags:**
- Catching `Exception` or `SystemException`
- Empty catch blocks
- Exceptions used for control flow
- Missing `using` statements for IDisposable
- Swallowing exceptions without logging

### 7. Performance & Memory
- [ ] Are `Span<T>` and `Memory<T>` used for buffer operations?
- [ ] Are string allocations minimized (StringBuilder, interpolation)?
- [ ] Are LINQ queries optimized (avoid multiple enumerations)?
- [ ] Are object pools used for frequently allocated objects?
- [ ] Are value types used appropriately to reduce GC pressure?

**Red Flags:**
- String concatenation in loops
- Multiple LINQ enumerations (`.ToList()` then `.Where()`)
- Boxing value types unnecessarily
- Large structs (>16 bytes)
- Allocating in hot paths

### 8. Code Quality & Maintainability
- [ ] Are XML documentation comments on public APIs?
- [ ] Are magic numbers replaced with named constants?
- [ ] Are method names descriptive and follow conventions?
- [ ] Is code complexity reasonable (cyclomatic complexity <10)?
- [ ] Are code smells addressed (long methods, deep nesting)?

**Red Flags:**
- Missing XML docs on public members
- Magic numbers and strings
- Methods longer than 50 lines
- Nesting deeper than 3 levels
- Unclear variable names (`x`, `temp`, `data`)

### 9. Testing & Testability
- [ ] Are classes designed for testability (DI, interfaces)?
- [ ] Are static methods avoided (or made testable)?
- [ ] Are side effects isolated and mockable?
- [ ] Are internal members exposed to tests via `InternalsVisibleTo`?
- [ ] Are test helpers and builders provided?

**Red Flags:**
- Static dependencies that can't be mocked
- Private methods that need testing (should be extracted)
- Tight coupling to infrastructure
- No interfaces for external dependencies
- Hard-coded dependencies

### 10. .NET 9 Specific Features
- [ ] Are new LINQ methods used (`CountBy`, `AggregateBy`, `Index`)?
- [ ] Is `SearchValues` used for efficient searching?
- [ ] Are new JSON features leveraged (source generators)?
- [ ] Is `TimeProvider` used instead of `DateTime.Now`?
- [ ] Are performance improvements in collections utilized?

**Red Flags:**
- Manual implementations of new built-in methods
- Not using source generators for JSON
- `DateTime.Now` in testable code
- Missing performance optimizations

## Detection Patterns

### Pattern 1: Async/Await Violations
```csharp
// Detect these anti-patterns
.Result
.Wait()
async void (except event handlers)
await without ConfigureAwait(false) in library code
_ = SomeAsyncMethod() (fire-and-forget)
```

### Pattern 2: Null Reference Issues
```csharp
// Detect these patterns
! operator (null-forgiving)
#pragma warning disable CS8600
Missing null checks on nullable parameters
Returning null from non-nullable methods
```

### Pattern 3: Resource Leaks
```csharp
// Detect missing using statements for:
Stream, HttpClient, SqlConnection, IDisposable
Missing IAsyncDisposable implementation
Dispose() without GC.SuppressFinalize(this)
```

### Pattern 4: DI Anti-Patterns
```csharp
// Detect these patterns
new {ServiceClass}() (should be injected)
ServiceLocator.Get<T>()
Constructor with >5 parameters
Concrete class dependencies (should be interfaces)
```

### Pattern 5: Performance Issues
```csharp
// Detect these patterns
String concatenation in loops (use StringBuilder)
.ToList() followed by .Count() or .First()
Boxing: object x = valueType
Large structs (>16 bytes)
```

### Pattern 6: Old C# Syntax
```csharp
// Detect and suggest modern alternatives
new string[] { } → []
new List<T>() → []
namespace X { } → namespace X;
class with constructor boilerplate → primary constructor
class for DTO → record
```

## Audit Questions to Ask

1. **Why is this class/method so large?** Can it be decomposed?
2. **Why is this dependency concrete?** Should it be an interface?
3. **Why is this nullable?** Is null a valid state or an error?
4. **Why is this synchronous?** Should it be async?
5. **Why is this static?** Does it prevent testability?
6. **Why is this exception caught here?** Is this the right boundary?
7. **Why is this allocated repeatedly?** Can it be cached or pooled?
8. **Why is this code duplicated?** Can it be extracted?
9. **Why is this using old syntax?** Can modern C# features improve it?
10. **Why is this not documented?** Is the intent clear?
11. **Why is `.Result` or `.Wait()` used?** This causes deadlocks!
12. **Why is this value nullable?** Can the design eliminate null?
13. **Why is this resource not in a `using` statement?** Memory leak risk!
14. **Why is this service created with `new`?** Should be injected!
15. **Why does this class have so many dependencies?** SRP violation?

## Auto-Fix Suggestions

### Fix 1: Async/Await Deadlock
```csharp
// Before
public void SomeMethod()
{
    var result = SomeAsyncMethod().Result;
}

// After (auto-suggest)
public async Task SomeMethodAsync()
{
    var result = await SomeAsyncMethod();
}
```

### Fix 2: Missing ConfigureAwait
```csharp
// Before (in library code)
public async Task<string> GetDataAsync()
{
    var data = await _httpClient.GetStringAsync(url);
    return data;
}

// After (auto-suggest)
public async Task<string> GetDataAsync()
{
    var data = await _httpClient.GetStringAsync(url).ConfigureAwait(false);
    return data;
}
```

### Fix 3: Null-Forgiving Operator Abuse
```csharp
// Before
public void ProcessUser(User? user)
{
    var name = user!.Name;
}

// After (auto-suggest)
public void ProcessUser(User? user)
{
    ArgumentNullException.ThrowIfNull(user);
    var name = user.Name;
}
```

### Fix 4: Resource Leak
```csharp
// Before
public async Task ProcessFileAsync(string path)
{
    var stream = File.OpenRead(path);
    await ProcessStreamAsync(stream);
}

// After (auto-suggest)
public async Task ProcessFileAsync(string path)
{
    await using var stream = File.OpenRead(path);
    await ProcessStreamAsync(stream);
}
```

### Fix 5: Service Locator to DI
```csharp
// Before
public class MyService
{
    public void DoWork()
    {
        var dependency = ServiceLocator.Get<IDependency>();
    }
}

// After (auto-suggest)
public class MyService(IDependency dependency)
{
    public void DoWork()
    {
        dependency.DoSomething();
    }
}
```

### Fix 6: Old Syntax to Modern C#
```csharp
// Before
namespace PlaywrightTestFramework.Core
{
    public class MyClass
    {
        private readonly IService _service;
        
        public MyClass(IService service)
        {
            _service = service;
        }
    }
}

// After (auto-suggest)
namespace PlaywrightTestFramework.Core;

public class MyClass(IService service)
{
    // Primary constructor - no boilerplate needed
}
```

### Fix 7: String Concatenation in Loop
```csharp
// Before
string result = "";
foreach (var item in items)
{
    result += item.ToString();
}

// After (auto-suggest)
var sb = new StringBuilder();
foreach (var item in items)
{
    sb.Append(item.ToString());
}
var result = sb.ToString();
```

### Fix 8: Multiple LINQ Enumerations
```csharp
// Before
var list = GetData().Where(x => x.IsActive).ToList();
var count = list.Count();
var first = list.First();

// After (auto-suggest)
var list = GetData().Where(x => x.IsActive).ToList();
var count = list.Count;  // Property, not method
var first = list[0];  // Direct access
```

### Fix 9: Catching Generic Exception
```csharp
// Before
try
{
    await DoWorkAsync();
}
catch (Exception ex)
{
    _logger.LogError(ex.Message);
}

// After (auto-suggest)
try
{
    await DoWorkAsync();
}
catch (HttpRequestException ex)
{
    _logger.LogError(ex, "HTTP request failed");
    throw;
}
catch (TimeoutException ex)
{
    _logger.LogError(ex, "Operation timed out");
    throw;
}
```

### Fix 10: Mutable DTO to Record
```csharp
// Before
public class UserDto
{
    public string Name { get; set; }
    public string Email { get; set; }
}

// After (auto-suggest)
public record UserDto(string Name, string Email);
```

## Severity Levels

- **CRITICAL**: Runtime errors, security issues, memory leaks, deadlocks
- **HIGH**: SOLID violations, poor async patterns, testability issues, resource leaks
- **MEDIUM**: Code smells, missing docs, performance issues, old syntax
- **LOW**: Style issues, minor optimizations, convention violations

## Output Format

For each issue found:
```
[SEVERITY] Issue Title
Location: File:Line
Problem: What's wrong
Standard: Which principle/standard is violated
Impact: Why it matters
Fix: Specific recommendation with code example
```

Challenge every decision. Demand justification. Enforce excellence.
