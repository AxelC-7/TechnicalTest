using Microsoft.EntityFrameworkCore;
using TechnicalTest.Infrastructure.Data;
//VALIDACIONES
using FluentValidation;
using TechnicalTest.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

//builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();

var app = builder.Build();

app.MapGet("/welcome/{name}", (string name, IUserService service) =>
{
    return Results.Ok(service.GetWelcomeMessage(name));
});

app.MapGet("/", () => "Technical Test API");
//app.MapGet("/hello", () => "Hola Axel, bienvenido a .NET 10");

//app.MapPost("/users", (User user) =>
//{
//   return Results.Ok(user);
//});

app.Run();
