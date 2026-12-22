using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Users.Commands;

public class CreateUserHandler
{
    private readonly AppDbContext _context;
    private readonly IValidator<CreateUserCommand> _validator;
    private readonly PasswordHasher<User> _passwordHasher;
    public CreateUserHandler(
        AppDbContext context,
        IValidator<CreateUserCommand> validator)
    {
        _context = context;
        _validator = validator;
        _passwordHasher = new PasswordHasher<User>();
    }

    public async Task<User> Handle(CreateUserCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var emailExists = await _context.Users
            .AnyAsync(u => u.Email == command.Email);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "A user with this email already exists.");
        }

        var user = new User
        {
            Name = command.Name,
            Email = command.Email,
            IsActive = true
        };

        var temporaryPassword = Convert.ToBase64String(
                   System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)
               );
        
        user.PasswordHash = _passwordHasher.HashPassword(
                   user,
                   temporaryPassword
               );

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return user;
    }
}