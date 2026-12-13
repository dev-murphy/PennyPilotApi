using System.ComponentModel.DataAnnotations;

namespace PennyPilotApi.DTOs.User;

public class CreateUserDto
{
  [Required]
  [MinLength(3)]
  public string FirstName { get; set; } = "";

  [Required]
  [MinLength(3)]
  public string LastName { get; set; } = "";

  [Required]
  [EmailAddress]
  public string Email { get; set; } = "";

  [Required]
  [MinLength(8)]
  [RegularExpression(
    @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d.*\d)(?=.*[^a-zA-Z0-9]).{8,}$",
    ErrorMessage = "Password must contain at least 8 characters, one uppercase letter, one lowercase letter, two numbers, and one special character."
  )]
  public string Password { get; set; } = "";
}