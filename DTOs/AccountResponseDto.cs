using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs;

public class AccountResponseDto
{
  public Guid Id { get; set; }
  public string Name { get; set; } = "";
  public AccountType AccountType { get; set; }
  public string Currency { get; set; } = "";
  public decimal Balance { get; set; }
  public Guid UserId { get; set; }
}