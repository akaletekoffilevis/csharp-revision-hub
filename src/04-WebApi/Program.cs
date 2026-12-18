using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDb>(o => o.UseInMemoryDatabase("app"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

// Global exception handler
app.UseExceptionHandler(errApp =>
{
    errApp.Run(async ctx =>
    {
        ctx.Response.StatusCode = 500;
        await ctx.Response.WriteAsJsonAsync(new { error = "Internal server error" });
    });
});

// Request logging middleware
app.Use(async (ctx, next) =>
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {ctx.Request.Method} {ctx.Request.Path}");
    await next();
});

app.MapGet("/health", () => Results.Ok(new { status = "healthy", time = DateTime.UtcNow }));

// Todos
app.MapGet("/todos", async (AppDb db, int? page, int? pageSize) =>
{
    var q = db.Todos.AsQueryable();
    if (page is > 0 && pageSize is > 0) q = q.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);
    return await q.ToListAsync();
});
app.MapGet("/todos/{id}", async (int id, AppDb db) =>
    await db.Todos.FindAsync(id) is Todo t ? Results.Ok(t) : Results.NotFound());
app.MapPost("/todos", async (Todo t, AppDb db) =>
{
    if (string.IsNullOrWhiteSpace(t.Title)) return Results.BadRequest("Title required");
    db.Todos.Add(t); await db.SaveChangesAsync();
    return Results.Created($"/todos/{t.Id}", t);
});
app.MapPut("/todos/{id}", async (int id, Todo input, AppDb db) =>
{
    var t = await db.Todos.FindAsync(id);
    if (t is null) return Results.NotFound();
    t.Title = input.Title; t.Done = input.Done;
    await db.SaveChangesAsync();
    return Results.NoContent();
});
app.MapDelete("/todos/{id}", async (int id, AppDb db) =>
{
    var t = await db.Todos.FindAsync(id);
    if (t is null) return Results.NotFound();
    db.Todos.Remove(t); await db.SaveChangesAsync();
    return Results.NoContent();
});

// Products
app.MapGet("/products", async (AppDb db) => await db.Products.ToListAsync());
app.MapGet("/products/{id}", async (int id, AppDb db) =>
    await db.Products.FindAsync(id) is Product p ? Results.Ok(p) : Results.NotFound());
app.MapPost("/products", async (Product p, AppDb db) =>
{
    if (string.IsNullOrWhiteSpace(p.Name) || p.Price < 0) return Results.BadRequest("Invalid product");
    db.Products.Add(p); await db.SaveChangesAsync();
    return Results.Created($"/products/{p.Id}", p);
});

app.Run();

public class Todo { public int Id { get; set; } public string Title { get; set; } = ""; public bool Done { get; set; } }
public class Product { public int Id { get; set; } public string Name { get; set; } = ""; public decimal Price { get; set; } public int Stock { get; set; } }
public class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> o) : base(o) { }
    public DbSet<Todo> Todos => Set<Todo>();
    public DbSet<Product> Products => Set<Product>();
}