using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Currencies.Queries;

public class GetCurrenciesHandler
{
    private readonly AppDbContext _context;

    public GetCurrenciesHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Currency>> Handle(GetCurrenciesQuery query)
    {
        return await _context.Currencies.ToListAsync();
    }
}