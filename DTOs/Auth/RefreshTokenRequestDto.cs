using System.ComponentModel.DataAnnotations;

namespace PennyPilotApi.DTOs.Auth;

public class RefreshTokenRequest
{
  [Required]
  public string RefreshToken { get; set; } = "";
}