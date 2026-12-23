using Microsoft.EntityFrameworkCore;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Addresses.Commands;

public class DeleteAddressHandler
{
    private readonly AppDbContext _context;

    public DeleteAddressHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteAddressCommand command)
    {
        var address = await _context.Addresses
            .FirstOrDefaultAsync(a => a.Id == command.Id);

        if (address is null)
        {
            return false;
        }

        _context.Addresses.Remove(address);

        await _context.SaveChangesAsync();

        return true;
    }
}