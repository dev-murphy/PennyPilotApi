using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs.Category;

public class UpdateCategoryDto
{
  public string Name { get; set; } = "";
  public TransactionType Type { get; set; }
}