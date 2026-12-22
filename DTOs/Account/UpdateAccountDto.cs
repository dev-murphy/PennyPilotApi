using System.ComponentModel.DataAnnotations;
using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs.Account;

public class UpdateAccountDto
{
  [StringLength(100, MinimumLength = 3)]
  public string Name { get; set; } = "";

  [Required]
  public string CurrencyCode { get; set; } = "";

  [Required]
  public AccountType? AccountType { get; set; }

  [Required]
  public decimal? OriginalBalance { get; set; }
}