using System.ComponentModel.DataAnnotations;

namespace PennyPilotApi.DTOs.User;

public class UserResponseDto
{
  public Guid Id { get; set; }
  
  [MinLength(3)]
  public string FirstName { get; set; } = "";

  [MinLength(3)]
  public string LastName { get; set; } = "";

  [EmailAddress]
  public string Email { get; set; } = "";

  public string Role { get; set; } = "";
}