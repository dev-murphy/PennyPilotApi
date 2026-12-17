using PennyPilotApi.DTOs.User;

namespace PennyPilotApi.DTOs.Auth;

public class AuthResponseDto
{
  public string AccessToken { get; set; } = "";
  public string RefreshToken { get; set; } = "";
  public string TokenType { get; set; } = "Bearer";
  public DateTime ExpiresAt { get; set; }
  public DateTime RefreshTokenExpiresAt { get; set; }
  public UserResponseDto? User { get; set; } = null;
}