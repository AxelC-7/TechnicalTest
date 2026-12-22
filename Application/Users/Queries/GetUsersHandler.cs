using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Users.Queries;

public class GetUsersHandler
{
    private readonly AppDbContext _context;

    public GetUsersHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<User>> Handle(GetUsersQuery query)
    {
        var usersQuery = _context.Users.AsQueryable();

        if (query.IsActive.HasValue)
        {
            usersQuery = usersQuery.Where(
                user => user.IsActive == query.IsActive.Value
            );
        }

        return await usersQuery
            .Select(user => new User
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                IsActive = user.IsActive
            })
            .ToListAsync();
    }
}