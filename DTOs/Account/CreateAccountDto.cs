using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs.Account;

public class CreateAccountDto
{
  [Required]
  [StringLength(100, MinimumLength = 3)]
  public string Name { get; set; } = "";

  [Required]
  public AccountType AccountType { get; set; }

  [Required]
  [Precision(18,2)]
  public decimal Balance { get; set; } 

  public string Currency { get; set; } = "JMD";
}