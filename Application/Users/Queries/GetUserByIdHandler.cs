using Microsoft.EntityFrameworkCore;
using TechnicalTest.Application.Users.DTOs;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Users.Queries;

public class GetUserByIdHandler
{
    private readonly AppDbContext _context;

    public GetUserByIdHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<UserResponse?> Handle(GetUserByIdQuery query)
    {
        return await _context.Users
            .Where(user => user.Id == query.Id)
            .Select(user => new UserResponse
            (
                user.Id,
                user.Name,
                user.Email,
                user.IsActive
            ))
            .FirstOrDefaultAsync();
    }
}