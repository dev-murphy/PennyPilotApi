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
    if (code != null) currency = await _currencyService.GetByCodeAsync(code);
    else if (country != null) currency = await _currencyService.GetByCountryAsync(country);

    if (code != null || country != null)
    {
      return currency is null ? NotFound() : Ok(currency);
    }
    else {
      var currencies = await _currencyService.GetAllAsync();
      return Ok(currencies);
    }
  }
}