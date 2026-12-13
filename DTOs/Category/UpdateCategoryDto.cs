using System.ComponentModel.DataAnnotations;
using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs.Category;

public class UpdateCategoryDto
{
  [StringLength(100, MinimumLength = 4)]
  public string Name { get; set; } = "";
  public TransactionType Type { get; set; }
}