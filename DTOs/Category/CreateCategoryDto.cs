using System.ComponentModel.DataAnnotations;
using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs.Category;

public class CreateCategoryDto
{
  [Required]
  [StringLength(100, MinimumLength = 4)]
  public string Name { get; set; } = "";

  [Required]
  public TransactionType Type { get; set; }
}