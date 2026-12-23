using Microsoft.EntityFrameworkCore;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Users.Commands;

public class DeleteUserHandler
{
    private readonly AppDbContext _context;

    public DeleteUserHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteUserCommand command)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == command.Id);

        if (user is null)
        {
            return false;
        }

        _context.Users.Remove(user);

        await _context.SaveChangesAsync();

        return true;
    }
}