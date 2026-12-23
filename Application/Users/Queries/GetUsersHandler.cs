using Microsoft.EntityFrameworkCore;
using TechnicalTest.Application.Users.DTOs;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Users.Queries;

public class GetUsersHandler
{
    private readonly AppDbContext _context;

    public GetUsersHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserResponse>> Handle(GetUsersQuery query)
    {
        var usersQuery = _context.Users.AsQueryable();

        if (query.IsActive.HasValue)
        {
            usersQuery = usersQuery.Where(
                user => user.IsActive == query.IsActive.Value
            );
        }

        return await usersQuery
            .Select(user => new UserResponse
            (
                user.Id,
                user.Name,
                user.Email,
                user.IsActive
            ))
            .ToListAsync();
    }
}