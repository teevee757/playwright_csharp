// Copyright (c) Playwright Test Framework. All rights reserved.

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Serve static files from wwwroot
app.UseStaticFiles();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "demo-web" }));

// Home page
app.MapGet("/", () => Results.Content(File.ReadAllText("wwwroot/index.html"), "text/html"));

// Login page
app.MapGet("/login", () => Results.Content(File.ReadAllText("wwwroot/login.html"), "text/html"));

// Products page
app.MapGet("/products", () => Results.Content(File.ReadAllText("wwwroot/products.html"), "text/html"));

// Cart page
app.MapGet("/cart", () => Results.Content(File.ReadAllText("wwwroot/cart.html"), "text/html"));

// Checkout page
app.MapGet("/checkout", () => Results.Content(File.ReadAllText("wwwroot/checkout.html"), "text/html"));

// Advanced elements page (for testing edge cases)
app.MapGet("/advanced", () => Results.Content(File.ReadAllText("wwwroot/advanced.html"), "text/html"));

app.Run();
