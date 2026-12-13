using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs;

public class UpdateCategoryDto
{
  public string Name { get; set; } = "";
  public TransactionType Type { get; set; }
}