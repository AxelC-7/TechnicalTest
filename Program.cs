using Microsoft.EntityFrameworkCore;
using TechnicalTest.Infrastructure.Data;
//VALIDATORS
using FluentValidation;
using TechnicalTest.Validators;
//COMMANDS and QUERIES
using TechnicalTest.Application.Users.Commands;
using TechnicalTest.Application.Users.Queries;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();

builder.Services.AddScoped<CreateUserHandler>();
builder.Services.AddScoped<GetUsersHandler>();
builder.Services.AddScoped<GetUserByIdHandler>();
builder.Services.AddScoped<UpdateUserHandler>();

var app = builder.Build();

app.MapPost("/users", async (
    CreateUserCommand command,
    CreateUserHandler handler) =>
{
    try
    {
        var user = await handler.Handle(command);

        return Results.Created($"/users/{user.Id}", new
        {
            user.Id,
            user.Name,
            user.Email,
            user.IsActive
        });
    }
    catch (ValidationException ex)
    {
        return Results.ValidationProblem(
            ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                )
        );
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(new { message = ex.Message });
    }
});

app.MapPut("/users/{id:int}", async (
    int id,
    UpdateUserCommand command,
    UpdateUserHandler handler) =>
{
    var updateCommand = command with { Id = id };

    try
    {
        var user = await handler.Handle(updateCommand);

        if (user is null)
        {
            return Results.NotFound(new
            {
                message = "User not found."
            });
        }

        return Results.Ok(new
        {
            user.Id,
            user.Name,
            user.Email,
            user.IsActive
        });
    }
    catch (ValidationException ex)
    {
        return Results.ValidationProblem(
            ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                )
        );
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(new { message = ex.Message });
    }
});

app.MapGet("/users", async (
    bool? isActive,
    GetUsersHandler handler) =>
{
    var query = new GetUsersQuery(isActive);

    var users = await handler.Handle(query);

    return Results.Ok(users);
});

app.MapGet("/users/{id:int}", async (
    int id,
    GetUserByIdHandler handler) =>
{
    var query = new GetUserByIdQuery(id);

    var user = await handler.Handle(query);

    if (user is null)
    {
        return Results.NotFound(new
        {
            message = "User not found."
        });
    }

    return Results.Ok(user);
});

app.MapGet("/", () => "Technical Test API");
//app.MapGet("/hello", () => "Hola Axel, bienvenido a .NET 10");

//app.MapPost("/users", (User user) =>
//{
//   return Results.Ok(user);
//});

app.Run();
