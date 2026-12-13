using PennyPilotApi.Models;

namespace PennyPilotApi.Interfaces;

public interface ICurrencyService
{
  Task<IEnumerable<Currency>> GetAllAsync();
  Task<Currency?> GetByCodeAsync(string code);
  Task<Currency?> GetByCountryAsync(string country);
}