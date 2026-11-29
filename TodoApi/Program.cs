using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlite("Data Source=todo.db"));
builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseCors("AllowAll");
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/tasks", async (TodoDbContext db) =>
    Results.Ok(await db.Tasks.AsNoTracking().OrderBy(task => task.Id).ToListAsync()))
    .WithName("GetTasks");

app.MapPost("/tasks", async (TodoItem task, TodoDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(task.Title))
    {
        return Results.BadRequest(new { message = "Title is required." });
    }

    task.Id = 0;
    task.Title = task.Title.Trim();
    db.Tasks.Add(task);
    await db.SaveChangesAsync();
    return Results.Created($"/tasks/{task.Id}", task);
})
    .WithName("CreateTask");

app.MapPut("/tasks/{id:int}", async (int id, TodoItem updatedTask, TodoDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(updatedTask.Title))
    {
        return Results.BadRequest(new { message = "Title is required." });
    }

    var task = await db.Tasks.FindAsync(id);
    if (task is null)
    {
        return Results.NotFound();
    }

    task.Title = updatedTask.Title.Trim();
    task.IsDone = updatedTask.IsDone;
    await db.SaveChangesAsync();
    return Results.Ok(task);
})
    .WithName("UpdateTask");

app.MapDelete("/tasks/{id:int}", async (int id, TodoDbContext db) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task is null)
    {
        return Results.NotFound();
    }

    db.Tasks.Remove(task);
    await db.SaveChangesAsync();
    return Results.NoContent();
})
    .WithName("DeleteTask");

app.Run();
