using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<TodoDb>(o => o.UseInMemoryDatabase("todos"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/todos", async (TodoDb db) => await db.Todos.ToListAsync());
app.MapGet("/todos/{id}", async (int id, TodoDb db) =>
    await db.Todos.FindAsync(id) is Todo t ? Results.Ok(t) : Results.NotFound());
app.MapPost("/todos", async (Todo t, TodoDb db) => { db.Todos.Add(t); await db.SaveChangesAsync(); return Results.Created($"/todos/{t.Id}", t); });
app.MapPut("/todos/{id}", async (int id, Todo input, TodoDb db) =>
{
    var t = await db.Todos.FindAsync(id);
    if (t is null) return Results.NotFound();
    t.Title = input.Title; t.Done = input.Done;
    await db.SaveChangesAsync();
    return Results.NoContent();
});
app.MapDelete("/todos/{id}", async (int id, TodoDb db) =>
{
    var t = await db.Todos.FindAsync(id);
    if (t is null) return Results.NotFound();
    db.Todos.Remove(t); await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

public class Todo { public int Id { get; set; } public string Title { get; set; } = ""; public bool Done { get; set; } }
public class TodoDb : DbContext
{
    public TodoDb(DbContextOptions<TodoDb> o) : base(o) { }
    public DbSet<Todo> Todos => Set<Todo>();
}