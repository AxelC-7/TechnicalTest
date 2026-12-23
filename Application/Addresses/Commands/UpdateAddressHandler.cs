using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Addresses.Commands;

public class UpdateAddressHandler
{
    private readonly AppDbContext _context;
    private readonly IValidator<UpdateAddressCommand> _validator;

    public UpdateAddressHandler(
        AppDbContext context,
        IValidator<UpdateAddressCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<Address?> Handle(UpdateAddressCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var address = await _context.Addresses
            .FirstOrDefaultAsync(a => a.Id == command.Id);

        if (address is null)
        {
            return null;
        }

        address.Street = command.Street;
        address.City = command.City;
        address.Country = command.Country;
        address.ZipCode = command.ZipCode;

        await _context.SaveChangesAsync();

        return address;
    }
}