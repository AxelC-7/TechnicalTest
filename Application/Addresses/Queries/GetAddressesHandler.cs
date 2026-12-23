using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Addresses.Queries;

public class GetAddressesHandler
{
    private readonly AppDbContext _context;

    public GetAddressesHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Address>?> Handle(GetAddressesQuery query)
    {
        var userExists = await _context.Users
            .AnyAsync(user => user.Id == query.UserId);

        if (!userExists)
        {
            return null;
        }

        return await _context.Addresses
            .Where(address => address.UserId == query.UserId)
            .ToListAsync();
    }
}