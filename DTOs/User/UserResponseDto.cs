using System.ComponentModel.DataAnnotations;

using PennyPilotApi.Enums;

namespace PennyPilotApi.DTOs.User;

public class UserResponseDto
{
  public Guid Id { get; set; }

  [StringLength(100, MinimumLength = 1)]
  public string FirstName { get; set; } = "";

  [StringLength(100, MinimumLength = 1)]
  public string LastName { get; set; } = "";

  [EmailAddress]
  public string Email { get; set; } = "";

  public UserRole Role { get; set; }
}