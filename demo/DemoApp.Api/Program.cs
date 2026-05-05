// Copyright (c) Playwright Test Framework. All rights reserved.

using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);

// Enable CORS for demo web app
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();

// In-memory data stores
var products = new ConcurrentBag<Product>(GenerateProducts());
var users = new ConcurrentBag<User>();
var orders = new ConcurrentBag<Order>();
int nextOrderId = 1;

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "demo-api" }));

// Products endpoints
app.MapGet("/api/products", () => Results.Ok(products));

app.MapGet("/api/products/{id}", (int id) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);
    return product != null ? Results.Ok(product) : Results.NotFound();
});

app.MapPost("/api/products", (Product product) =>
{
    products.Add(product);
    return Results.Created($"/api/products/{product.Id}", product);
});

app.MapPut("/api/products/{id}", (int id, Product updatedProduct) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);
    if (product == null) return Results.NotFound();
    
    // In a real app, update the product
    return Results.Ok(updatedProduct);
});

app.MapDelete("/api/products/{id}", (int id) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);
    return product != null ? Results.NoContent() : Results.NotFound();
});


// Authentication endpoints
app.MapPost("/api/auth/register", (UserRegistration registration) =>
{
    var existingUser = users.FirstOrDefault(u => u.Email == registration.Email);
    if (existingUser != null)
    {
        return Results.BadRequest(new { message = "User already exists" });
    }
    
    var user = new User
    {
        Id = users.Count + 1,
        Name = registration.Name,
        Email = registration.Email
    };
    
    users.Add(user);
    return Results.Ok(new { user, token = "demo-token-" + Guid.NewGuid() });
});

app.MapPost("/api/auth/login", (UserLogin login) =>
{
    var user = users.FirstOrDefault(u => u.Email == login.Email);
    
    if (user == null)
    {
        // For demo purposes, create user on login
        user = new User
        {
            Id = users.Count + 1,
            Name = login.Email.Split('@')[0],
            Email = login.Email
        };
        users.Add(user);
    }
    
    return Results.Ok(new { user, token = "demo-token-" + Guid.NewGuid() });
});

// Orders endpoints
app.MapPost("/api/orders", (Order order) =>
{
    order.Id = nextOrderId++;
    order.OrderDate = DateTime.UtcNow;
    order.Status = "Pending";
    orders.Add(order);
    
    return Results.Ok(new { orderId = order.Id, message = "Order placed successfully" });
});

app.MapGet("/api/orders/{id}", (int id) =>
{
    var order = orders.FirstOrDefault(o => o.Id == id);
    return order != null ? Results.Ok(order) : Results.NotFound();
});

app.Run();

// Local functions
static List<Product> GenerateProducts() => new()
{
    new(1, "MacBook Pro 16\"", 2499, "laptops", "apple", true, "💻"),
    new(2, "iPhone 15 Pro", 999, "phones", "apple", true, "📱"),
    new(3, "iPad Air", 599, "tablets", "apple", true, "📱"),
    new(4, "Samsung Galaxy S24", 899, "phones", "samsung", true, "📱"),
    new(5, "Dell XPS 15", 1799, "laptops", "dell", true, "💻"),
    new(6, "HP Spectre x360", 1499, "laptops", "hp", false, "💻"),
    new(7, "Samsung Galaxy Tab S9", 799, "tablets", "samsung", true, "📱"),
    new(8, "AirPods Pro", 249, "accessories", "apple", true, "🎧"),
    new(9, "Magic Mouse", 79, "accessories", "apple", true, "🖱️"),
    new(10, "Dell UltraSharp Monitor", 499, "accessories", "dell", true, "🖥️"),
    new(11, "HP Wireless Keyboard", 59, "accessories", "hp", true, "⌨️"),
    new(12, "Samsung Galaxy Buds", 149, "accessories", "samsung", true, "🎧")
};

// Model classes
record Product(int Id, string Name, decimal Price, string Category, string Brand, bool InStock, string Image);

record User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

record UserRegistration(string Name, string Email, string Password);
record UserLogin(string Email, string Password);

record Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public Customer? Customer { get; set; }
    public Shipping? Shipping { get; set; }
    public List<CartItem>? Items { get; set; }
    public string Total { get; set; } = string.Empty;
}

record Customer(string FirstName, string LastName, string Email, string Phone);
record Shipping(string Address, string Address2, string City, string State, string Zip, string Method);
record CartItem(int Id, string Name, decimal Price, int Quantity);
