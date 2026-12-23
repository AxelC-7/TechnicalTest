using Microsoft.EntityFrameworkCore;
using TechnicalTest.Infrastructure.Data;
//VALIDATORS
using FluentValidation;
using TechnicalTest.Validators;
//COMMANDS and QUERIES
using TechnicalTest.Application.Users.Commands;
using TechnicalTest.Application.Users.Queries;
using TechnicalTest.Application.Addresses.Commands;
using TechnicalTest.Application.Addresses.Queries;
using TechnicalTest.Application.Currencies.Commands;
using TechnicalTest.Application.Currencies.Queries;
using TechnicalTest.Application.CurrencyConversion;
//dtos
using TechnicalTest.Application.Users.DTOs;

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
builder.Services.AddScoped<DeleteUserHandler>();

builder.Services.AddScoped<CreateAddressHandler>();
builder.Services.AddScoped<GetAddressesHandler>();
builder.Services.AddScoped<UpdateAddressHandler>();
builder.Services.AddScoped<DeleteAddressHandler>();

builder.Services.AddScoped<GetCurrenciesHandler>();
builder.Services.AddScoped<CreateCurrencyHandler>();
builder.Services.AddScoped<ConvertCurrencyHandler>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    var configuredApiKey = app.Configuration["ApiKey:Key"];
  
    if (!context.Request.Headers.TryGetValue("X-API-KEY", out var providedApiKey) ||
        string.IsNullOrWhiteSpace(configuredApiKey) ||
        !string.Equals(configuredApiKey, providedApiKey, StringComparison.Ordinal))
    {
    
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;

        await context.Response.WriteAsJsonAsync(new
        {
            message = "Invalid or missing API Key."
        });

        return;
    }

    await next();
});

app.MapPost("/users", async (
    CreateUserCommand command,
    CreateUserHandler handler) =>
{
    try
    {
        var user = await handler.Handle(command);

        return Results.Created($"/users/{user.Id}", new UserResponse
        (
            user.Id,
            user.Name,
            user.Email,
            user.IsActive
        ));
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

        return Results.Ok(new UserResponse
        (
            user.Id,
            user.Name,
            user.Email,
            user.IsActive
        ));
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

app.MapDelete("/users/{id:int}", async (int id, DeleteUserHandler handler) =>
{
    var command = new DeleteUserCommand(id);

    var deleted = await handler.Handle(command);

    if (!deleted)
    {
        return Results.NotFound(new
        {
            message = "User not found."
        });
    }

    return Results.NoContent();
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

app.MapPost("/users/{userId:int}/addresses",
    async (
        int userId,
        CreateAddressCommand command,
        CreateAddressHandler handler) =>
{
    var createCommand = command with { UserId = userId };

    try
    {
        var address = await handler.Handle(createCommand);

        if (address is null)
        {
            return Results.NotFound(new
            {
                message = "User not found."
            });
        }

        return Results.Created(
            $"/users/{userId}/addresses",
            new
            {
                address.Id,
                address.UserId,
                address.Street,
                address.City,
                address.Country,
                address.ZipCode
            }
        );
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
});

app.MapPut("/addresses/{id:int}",
    async (
        int id,
        UpdateAddressCommand command,
        UpdateAddressHandler handler) =>
{
    var updateCommand = command with { Id = id };

    try
    {
        var address = await handler.Handle(updateCommand);

        if (address is null)
        {
            return Results.NotFound(new
            {
                message = "Address not found."
            });
        }

        return Results.Ok(new
        {
            address.Id,
            address.UserId,
            address.Street,
            address.City,
            address.Country,
            address.ZipCode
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
});

app.MapDelete("/addresses/{id:int}",
    async (int id, DeleteAddressHandler handler) =>
{
    var command = new DeleteAddressCommand(id);

    var deleted = await handler.Handle(command);

    if (!deleted)
    {
        return Results.NotFound(new
        {
            message = "Address not found."
        });
    }

    return Results.NoContent();
});

app.MapGet("/users/{userId:int}/addresses",
    async (int userId, GetAddressesHandler handler) =>
{
    var query = new GetAddressesQuery(userId);

    var addresses = await handler.Handle(query);

    if (addresses is null)
    {
        return Results.NotFound(new
        {
            message = "User not found."
        });
    }

    return Results.Ok(addresses);
});

app.MapPost("/currencies", async (
    CreateCurrencyCommand command,
    CreateCurrencyHandler handler) =>
{
    try
    {
        var currency = await handler.Handle(command);

        return Results.Created(
            $"/currencies/{currency.Id}",
            currency
        );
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
        return Results.Conflict(new
        {
            message = ex.Message
        });
    }
});

app.MapPost("/currency/convert", async (
    ConvertCurrencyCommand command,
    ConvertCurrencyHandler handler) =>
{
    try
    {
        var convertedAmount = await handler.Handle(command);

        if (convertedAmount is null)
        {
            return Results.NotFound(new
            {
                message = "One or both currencies were not found."
            });
        }

        return Results.Ok(new
        {
            fromCurrency = command.FromCurrencyCode.Trim().ToUpperInvariant(),
            toCurrency = command.ToCurrencyCode.Trim().ToUpperInvariant(),
            originalAmount = command.Amount,
            convertedAmount = convertedAmount.Value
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
});

app.MapGet("/currencies", async (GetCurrenciesHandler handler) =>
{
    var query = new GetCurrenciesQuery();

    var currencies = await handler.Handle(query);

    return Results.Ok(currencies);
});

//app.MapGet("/", () => "Technical Test API");

app.Run();
