using Microsoft.AspNetCore.Mvc;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Models;

namespace PennyPilotApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CurrenciesController(ICurrencyService currencyService) : ControllerBase
{
  private readonly ICurrencyService _currencyService = currencyService;

  [HttpGet]
  public async Task<IActionResult> GetAllCurrencies(
    [FromQuery] string? code,
    [FromQuery] string? country)
  {
    Currency? currency = null;
    
    if (code != null)
    {
      var normalizedCode = code.Trim().ToUpperInvariant();
      currency = await _currencyService.GetByCodeAsync(normalizedCode);
    }
    else if (country != null)
    {
      var normalizedCountry = country.Trim().ToLowerInvariant();
      currency = await _currencyService.GetByCountryAsync(normalizedCountry);
    }

    if (code != null || country != null)
    {
      return currency is null ? NotFound() : Ok(currency);
    }
    else
    {
      var currencies = await _currencyService.GetAllAsync();
      return Ok(currencies);
    }
  }
}