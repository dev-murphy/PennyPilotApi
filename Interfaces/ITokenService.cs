namespace PennyPilotApi.Interfaces;

public interface ITokenService
{
  string CreateToken(string userId, string role);
  string GenerateRefreshToken();
  string HashRefreshToken(string token);
}