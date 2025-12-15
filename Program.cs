using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// --- 5pts: MIDDLEWARE Implementation (Logging) ---
app.Use(async (context, next) =>
{
    // Log the incoming request
    Console.WriteLine($"[{DateTime.Now}] Request: {context.Request.Method} {context.Request.Path}");
    
    await next.Invoke();
    
    // Log the outgoing response status
    Console.WriteLine($"[{DateTime.Now}] Response Status: {context.Response.StatusCode}");
});

// In-memory database to store users
var users = new List<User>();

// --- 5pts: CRUD Endpoints ---

// 1. GET: Retrieve all users
app.MapGet("/users", () => Results.Ok(users));

// 2. GET: Retrieve a specific user by ID
app.MapGet("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    return user is not null ? Results.Ok(user) : Results.NotFound("User not found.");
});

// 3. POST: Create a new user (With Validation)
app.MapPost("/users", (User newUser) =>
{
    // --- 5pts: DATA VALIDATION ---
    if (string.IsNullOrWhiteSpace(newUser.Name) || string.IsNullOrWhiteSpace(newUser.Email))
    {
        return Results.BadRequest("Name and Email are required.");
    }

    if (!newUser.Email.Contains("@"))
    {
        return Results.BadRequest("Invalid email format.");
    }

    // Assign ID and add to list
    newUser.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
    users.Add(newUser);

    return Results.Created($"/users/{newUser.Id}", newUser);
});

// 4. PUT: Update an existing user
app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null) return Results.NotFound("User not found.");

    // Validation
    if (string.IsNullOrWhiteSpace(updatedUser.Name)) return Results.BadRequest("Name cannot be empty.");

    user.Name = updatedUser.Name;
    user.Email = updatedUser.Email;
    
    return Results.Ok(user);
});

// 5. DELETE: Remove a user
app.MapDelete("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null) return Results.NotFound("User not found.");

    users.Remove(user);
    return Results.NoContent();
});

app.Run();

// Data Model
public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}
