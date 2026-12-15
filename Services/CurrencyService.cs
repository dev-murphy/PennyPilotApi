using Microsoft.EntityFrameworkCore;
using PennyPilotApi.Data;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Models;

namespace PennyPilotApi.Services;

public class CurrencyService(AppDbContext context): ICurrencyService
{
  private readonly AppDbContext _context = context;

  public async Task<IEnumerable<Currency>> GetAllAsync()
  {
    var currencies = await _context.Currencies.ToListAsync();
    return currencies;
  }

  public async Task<Currency?> GetByCodeAsync(string code)
  {
    var currency = await _context.Currencies.FirstOrDefaultAsync(c => c.Code.Equals(code));
    return currency;
  }

  public async Task<Currency?> GetByCountryAsync(string country)
  {
    var currency = await _context.Currencies.FirstOrDefaultAsync(
      c => c.Country.Any(name => EF.Functions.ILike(name,country))
    );
    return currency;
  }
}