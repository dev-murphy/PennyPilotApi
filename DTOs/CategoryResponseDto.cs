using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs;

public class CategoryResponseDto
{
  public Guid Id { get; set; }
  public string Name { get; set; } = "";
  public TransactionType Type { get; set; }
}