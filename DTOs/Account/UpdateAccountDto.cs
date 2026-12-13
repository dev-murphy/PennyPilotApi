using Microsoft.EntityFrameworkCore;
using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs.Account;

public class UpdateAccountDto
{
  public string Name { get; set; } = "";
  public AccountType AccountType { get; set; }
  public string Currency { get; set; } = "";
  
  [Precision(18, 2)]
  public decimal Balance { get; set; }
}