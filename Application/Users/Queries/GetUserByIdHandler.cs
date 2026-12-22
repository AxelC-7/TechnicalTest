using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Users.Queries;

public class GetUserByIdHandler
{
    private readonly AppDbContext _context;

    public GetUserByIdHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> Handle(GetUserByIdQuery query)
    {
        return await _context.Users
            .Where(user => user.Id == query.Id)
            .Select(user => new User
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                IsActive = user.IsActive
            })
            .FirstOrDefaultAsync();
    }
}