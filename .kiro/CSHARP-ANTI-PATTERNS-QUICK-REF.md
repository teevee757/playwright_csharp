# C# & .NET Anti-Patterns Quick Reference

## 🚨 Critical Anti-Patterns (Fix Immediately)

### 1. Async/Await Deadlocks
```csharp
// ❌ NEVER DO THIS
var result = SomeAsyncMethod().Result;  // DEADLOCK
SomeAsyncMethod().Wait();  // DEADLOCK

// ✅ ALWAYS DO THIS
var result = await SomeAsyncMethod();
```

### 2. Async Void Methods
```csharp
// ❌ NEVER (except event handlers)
public async void ProcessData()  // Exceptions crash app
{
    await DoWorkAsync();
}

// ✅ ALWAYS
public async Task ProcessDataAsync()
{
    await DoWorkAsync();
}
```

### 3. Missing ConfigureAwait in Libraries
```csharp
// ❌ LIBRARY CODE
public async Task<string> GetDataAsync()
{
    return await _client.GetStringAsync(url);  // Captures context
}

// ✅ LIBRARY CODE
public async Task<string> GetDataAsync()
{
    return await _client.GetStringAsync(url).ConfigureAwait(false);
}
```

### 4. Resource Leaks
```csharp
// ❌ NEVER
var stream = File.OpenRead(path);
await ProcessAsync(stream);
// stream never disposed

// ✅ ALWAYS
await using var stream = File.OpenRead(path);
await ProcessAsync(stream);
```

### 5. Null-Forgiving Operator Abuse
```csharp
// ❌ HIDING BUGS
public void Process(User? user)
{
    var name = user!.Name;  // NullReferenceException waiting to happen
}

// ✅ PROPER NULL HANDLING
public void Process(User? user)
{
    ArgumentNullException.ThrowIfNull(user);
    var name = user.Name;
}
```

---

## ⚠️ High-Priority Anti-Patterns

### 6. Service Locator Pattern
```csharp
// ❌ ANTI-PATTERN
public class MyService
{
    public void DoWork()
    {
        var dep = ServiceLocator.Get<IDependency>();  // Hidden dependency
    }
}

// ✅ DEPENDENCY INJECTION
public class MyService(IDependency dependency)
{
    public void DoWork()
    {
        dependency.DoSomething();
    }
}
```

### 7. Using 'new' for Services
```csharp
// ❌ TIGHT COUPLING
public class TestClass
{
    private readonly BrowserFactory _factory = new();  // Can't mock
}

// ✅ INJECT DEPENDENCIES
public class TestClass(IBrowserFactory factory)
{
    // Testable and flexible
}
```

### 8. Catching Generic Exception
```csharp
// ❌ TOO BROAD
try
{
    await DoWorkAsync();
}
catch (Exception ex)  // Catches everything!
{
}

// ✅ SPECIFIC EXCEPTIONS
try
{
    await DoWorkAsync();
}
catch (HttpRequestException ex)
{
    _logger.LogError(ex, "HTTP request failed");
    throw;
}
```

### 9. Empty Catch Blocks
```csharp
// ❌ SWALLOWING EXCEPTIONS
try
{
    await RiskyOperationAsync();
}
catch
{
    // Silent failure - impossible to debug
}

// ✅ LOG AND HANDLE
try
{
    await RiskyOperationAsync();
}
catch (Exception ex)
{
    _logger.LogError(ex, "Operation failed");
    throw;  // Or handle appropriately
}
```

### 10. Wrong DI Lifetimes
```csharp
// ❌ STATEFUL AS SINGLETON
services.AddSingleton<UserContext>();  // Shared across all requests!

// ✅ CORRECT LIFETIME
services.AddScoped<UserContext>();  // Per request
```

---

## 📊 SOLID Violations

### 11. God Classes (SRP Violation)
```csharp
// ❌ TOO MANY RESPONSIBILITIES
public class UserManager
{
    public void CreateUser() { }
    public void DeleteUser() { }
    public void SendEmail() { }
    public void LogActivity() { }
    public void GenerateReport() { }
    // ... 20 more methods
}

// ✅ SINGLE RESPONSIBILITY
public class UserService { }
public class EmailService { }
public class ActivityLogger { }
public class ReportGenerator { }
```

### 12. Concrete Dependencies (DIP Violation)
```csharp
// ❌ DEPENDS ON CONCRETE CLASS
public class OrderProcessor(SqlDatabase database)
{
}

// ✅ DEPENDS ON ABSTRACTION
public class OrderProcessor(IDatabase database)
{
}
```

### 13. Fat Interfaces (ISP Violation)
```csharp
// ❌ FORCES UNNECESSARY IMPLEMENTATION
public interface IUserService
{
    Task CreateAsync();
    Task DeleteAsync();
    Task SendEmailAsync();
    Task GenerateReportAsync();
}

// ✅ FOCUSED INTERFACES
public interface IUserRepository { }
public interface IEmailService { }
public interface IReportGenerator { }
```

---

## 🐌 Performance Anti-Patterns

### 14. String Concatenation in Loops
```csharp
// ❌ ALLOCATES NEW STRING EACH ITERATION
string result = "";
foreach (var item in items)
{
    result += item.ToString();
}

// ✅ USE STRINGBUILDER
var sb = new StringBuilder();
foreach (var item in items)
{
    sb.Append(item.ToString());
}
var result = sb.ToString();
```

### 15. Multiple LINQ Enumerations
```csharp
// ❌ ITERATES TWICE
var data = GetData().Where(x => x.IsActive);
var count = data.Count();  // First enumeration
var first = data.First();  // Second enumeration

// ✅ MATERIALIZE ONCE
var data = GetData().Where(x => x.IsActive).ToList();
var count = data.Count;  // Property access
var first = data[0];  // Direct access
```

### 16. Boxing Value Types
```csharp
// ❌ BOXING ALLOCATION
int value = 42;
object boxed = value;  // Heap allocation
Console.WriteLine(boxed);  // Boxing again

// ✅ AVOID BOXING
int value = 42;
Console.WriteLine(value);  // No boxing
```

---

## 🔧 Modern C# Under-Utilization

### 17. Old-Style Constructors
```csharp
// ❌ BOILERPLATE
public class MyClass
{
    private readonly IService _service;
    
    public MyClass(IService service)
    {
        _service = service;
    }
}

// ✅ PRIMARY CONSTRUCTOR (C# 12+)
public class MyClass(IService service)
{
    // No boilerplate needed
}
```

### 18. Verbose Collection Initialization
```csharp
// ❌ OLD SYNTAX
var browsers = new string[] { "Chromium", "Firefox", "WebKit" };
var list = new List<string>();

// ✅ COLLECTION EXPRESSIONS (C# 12+)
var browsers = ["Chromium", "Firefox", "WebKit"];
var list = new List<string>();  // Or just []
```

### 19. Namespace Blocks
```csharp
// ❌ EXTRA INDENTATION
namespace PlaywrightTestFramework.Core
{
    public class MyClass
    {
    }
}

// ✅ FILE-SCOPED NAMESPACE (C# 10+)
namespace PlaywrightTestFramework.Core;

public class MyClass
{
}
```

### 20. Mutable DTOs
```csharp
// ❌ MUTABLE
public class UserDto
{
    public string Name { get; set; }
    public string Email { get; set; }
}

// ✅ IMMUTABLE RECORD (C# 9+)
public record UserDto(string Name, string Email);
```

---

## 🧪 Testability Anti-Patterns

### 21. Static Dependencies
```csharp
// ❌ CAN'T MOCK
public class UserService
{
    public async Task<User> GetAsync(int id)
    {
        return await HttpClient.GetAsync($"/users/{id}");  // Static
    }
}

// ✅ INJECTABLE
public class UserService(IHttpClient httpClient)
{
    public async Task<User> GetAsync(int id)
    {
        return await httpClient.GetAsync($"/users/{id}");
    }
}
```

### 22. Hard-Coded Dependencies
```csharp
// ❌ CAN'T INJECT TEST DOUBLES
public class OrderProcessor
{
    public void Process(Order order)
    {
        var validator = new OrderValidator();  // Hard-coded
        var repo = new SqlOrderRepository();  // Hard-coded
    }
}

// ✅ INJECT DEPENDENCIES
public class OrderProcessor(
    IOrderValidator validator,
    IOrderRepository repository)
{
    public void Process(Order order)
    {
        if (validator.Validate(order))
        {
            repository.Save(order);
        }
    }
}
```

---

## 🔒 Thread Safety Anti-Patterns

### 23. Shared Mutable State
```csharp
// ❌ RACE CONDITION
public class Counter
{
    private static int _count = 0;
    
    public void Increment()
    {
        _count++;  // Not thread-safe
    }
}

// ✅ THREAD-SAFE
public class Counter
{
    private static int _count = 0;
    
    public void Increment()
    {
        Interlocked.Increment(ref _count);
    }
}
```

### 24. Thread-Unsafe Collections
```csharp
// ❌ NOT THREAD-SAFE
private readonly Dictionary<string, User> _cache = new();

public void Add(User user)
{
    _cache[user.Id] = user;  // Race condition
}

// ✅ CONCURRENT COLLECTION
private readonly ConcurrentDictionary<string, User> _cache = new();

public void Add(User user)
{
    _cache[user.Id] = user;  // Thread-safe
}
```

---

## 📝 Code Quality Anti-Patterns

### 25. Missing XML Documentation
```csharp
// ❌ NO DOCUMENTATION
public async Task<IBrowser> CreateBrowserAsync(BrowserType type)
{
}

// ✅ DOCUMENTED
/// <summary>
/// Creates a browser instance based on the specified browser type.
/// </summary>
/// <param name="type">The type of browser to create.</param>
/// <returns>A configured browser instance.</returns>
/// <exception cref="ArgumentException">Thrown when an unsupported browser type is specified.</exception>
public async Task<IBrowser> CreateBrowserAsync(BrowserType type)
{
}
```

### 26. Magic Numbers and Strings
```csharp
// ❌ MAGIC VALUES
await page.WaitForTimeoutAsync(5000);
if (retryCount > 3)
{
    var timeout = 30000;
}

// ✅ NAMED CONSTANTS
await page.WaitForTimeoutAsync(GlobalConstants.Timeouts.DefaultMs);
if (retryCount > GlobalConstants.Retry.MaxAttempts)
{
    var timeout = GlobalConstants.Timeouts.ExtendedMs;
}
```

### 27. Deep Nesting
```csharp
// ❌ HARD TO READ
if (user != null)
{
    if (user.IsActive)
    {
        if (user.HasPermission("admin"))
        {
            if (order != null)
            {
                // Finally do something
            }
        }
    }
}

// ✅ GUARD CLAUSES
if (user == null) return;
if (!user.IsActive) return;
if (!user.HasPermission("admin")) return;
if (order == null) return;

// Do something
```

---

## 🎯 Quick Decision Tree

### Should I use `.Result` or `.Wait()`?
**NO. NEVER. Use `await` instead.**

### Should I catch `Exception`?
**NO. Catch specific exceptions only.**

### Should I use `async void`?
**NO. Use `async Task` (except event handlers).**

### Should I use `!` (null-forgiving)?
**RARELY. Only when you're 100% certain it's not null.**

### Should I use `new` for services?
**NO. Inject dependencies via constructor.**

### Should I use `ConfigureAwait(false)`?
**YES in library code. NO in application code.**

### Should I use `class` for DTOs?
**NO. Use `record` for immutability.**

### Should I use `using` for IDisposable?
**YES. ALWAYS.**

---

## 📚 See Also

- `.kiro/CSHARP-DOTNET-PAIN-POINTS.md` - Detailed pain points analysis
- `.kiro/steering/csharp-dotnet-audit.md` - Comprehensive audit checklist
- `.kiro/steering/oop-principles-audit.md` - SOLID principles audit

---

## 🔍 How to Use This Guide

1. **During Development** - Reference before writing code
2. **During Code Review** - Check for these patterns
3. **During Refactoring** - Identify and fix anti-patterns
4. **During Audits** - Use `#csharp-audit` context key

**Remember**: These aren't just suggestions. They're enforced by the framework's audit system.
