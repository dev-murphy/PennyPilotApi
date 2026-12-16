namespace PennyPilotApi.DTOs.Auth;

public class JwtSettings
{
  public int ExpirationMinutes { get; set; }
  public int RefreshTokenExpirationDays { get; set; }
  public int FamilyExpirationDays { get; set; }
}