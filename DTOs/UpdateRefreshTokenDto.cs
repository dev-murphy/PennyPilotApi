using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs;

public class UpdateRefreshTokenDto
{
  public RefreshToken RefreshToken { get; set; } = null!;
}