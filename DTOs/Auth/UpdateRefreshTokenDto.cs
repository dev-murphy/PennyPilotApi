using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs.Auth;

public class UpdateRefreshTokenDto
{
  public RefreshToken RefreshToken { get; set; } = null!;
}