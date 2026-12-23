using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Addresses.Commands;

public class CreateAddressHandler
{
    private readonly AppDbContext _context;
    private readonly IValidator<CreateAddressCommand> _validator;

    public CreateAddressHandler(
        AppDbContext context,
        IValidator<CreateAddressCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<Address?> Handle(CreateAddressCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var userExists = await _context.Users
            .AnyAsync(user => user.Id == command.UserId);

        if (!userExists)
        {
            return null;
        }

        var address = new Address
        {
            UserId = command.UserId,
            Street = command.Street,
            City = command.City,
            Country = command.Country,
            ZipCode = command.ZipCode
        };

        _context.Addresses.Add(address);

        await _context.SaveChangesAsync();

        return address;
    }
}