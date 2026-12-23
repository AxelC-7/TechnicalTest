using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Users.Commands;

public class UpdateUserHandler
{
    private readonly AppDbContext _context;
    private readonly IValidator<UpdateUserCommand> _validator;

    public UpdateUserHandler(
        AppDbContext context,
        IValidator<UpdateUserCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<User?> Handle(UpdateUserCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == command.Id);

        if (user is null)
        {
            return null;
        }

        var emailExists = await _context.Users
            .AnyAsync(u => u.Email == command.Email && u.Id != command.Id);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "A user with this email already exists.");
        }

        user.Name = command.Name;
        user.Email = command.Email;
        user.IsActive = command.IsActive ?? user.IsActive;

        await _context.SaveChangesAsync();

        return user;
    }
}