using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PennyPilotApi.DTOs.Currency;
using PennyPilotApi.DTOs.Database;
using PennyPilotApi.Models;

namespace PennyPilotApi.Data.Seeders;

public class CurrencySeeder(AppDbContext context): IDatabaseSeeder
{
  private readonly AppDbContext _context = context;
  private readonly string FilePath =
    Path.Combine(
      AppContext.BaseDirectory,
      "Data/SeedData",
      "currencies.json"
    );
  private readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };
  private Dictionary<string, CurrencySeedDto> Parse(string json) =>
    JsonSerializer.Deserialize<Dictionary<string, CurrencySeedDto>>(json, jsonOptions) ?? [];
    
  
  public Dictionary<string, CurrencySeedDto> ReadCurrencies() => Parse(File.ReadAllText(FilePath));
  
  public async Task SeedAsync(CancellationToken cancellationToken = default)
  {
    var currencies = Parse(await File.ReadAllTextAsync(FilePath, cancellationToken));
    var existing = await _context.Currencies.ToDictionaryAsync(c => c.Code, cancellationToken);
    Upsert(currencies, existing);
    await _context.SaveChangesAsync(cancellationToken);
  }

  public void Upsert(
    Dictionary<string, CurrencySeedDto> currencies,
    Dictionary<string, Currency> existing)
  {
    foreach (var item in currencies)
    {
      if (existing.TryGetValue(item.Key, out var currency))
      {
        currency.Name = item.Value.Name;
        currency.Symbol = item.Value.Symbol;
        currency.Precision = item.Value.Precision;
        currency.Country = item.Value.Country;
        currency.Code = item.Key;
      }
      else
      {
        _context.Currencies.Add(new Currency
        {
          Id = Guid.NewGuid(),
          Code = item.Key,
          Name = item.Value.Name,
          Symbol = item.Value.Symbol,
          Precision = item.Value.Precision,
          Country = item.Value.Country,
          CreatedAt = DateTime.UtcNow,
          UpdatedAt = DateTime.UtcNow,
          IsActive = true,
        });
      }
    }
  }
}

