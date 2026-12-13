using System.ComponentModel.DataAnnotations;
using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs.Account;

public class UpdateAccountDto
{
  [StringLength(100, MinimumLength = 3)]
  public string Name { get; set; } = "";
  
  public AccountType AccountType { get; set; }
  public string Currency { get; set; } = "";
  public decimal Balance { get; set; }
}