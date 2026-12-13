using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PennyPilotApi.DTOs.Currency;
using PennyPilotApi.Models;

namespace PennyPilotApi.Data.Seeders;

public static class CurrencySeeder
{
  private static readonly string FilePath =
    Path.Combine(
      AppContext.BaseDirectory,
      "Data/SeedData",
      "currencies.json"
    );
  private static readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };
  private static Dictionary<string, CurrencySeedDto> Parse(string json) =>
    JsonSerializer.Deserialize<Dictionary<string, CurrencySeedDto>>(json, jsonOptions) ?? [];

  public static Dictionary<string, CurrencySeedDto> ReadCurrencies() => Parse(File.ReadAllText(FilePath));

  public static void Seed(AppDbContext context)
  {
    var currencies = ReadCurrencies();
    var existing = context.Currencies.ToDictionary(c => c.Code);
    Upsert(context, currencies, existing);
    context.SaveChanges();
  }

  public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
  {
    var currencies = Parse(await File.ReadAllTextAsync(FilePath, cancellationToken));
    var existing = await context.Currencies.ToDictionaryAsync(c => c.Code, cancellationToken);
    Upsert(context, currencies, existing);
    await context.SaveChangesAsync(cancellationToken);
  }

  public static void Upsert(
    AppDbContext context,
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
        context.Currencies.Add(new Currency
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

