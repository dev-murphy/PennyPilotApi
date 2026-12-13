namespace PennyPilotApi.Interfaces;

public interface ITokenService
{
  string CreateToken(string userId, string role, DateTime expiryTime);
  string GenerateRefreshToken();
  string HashRefreshToken(string token);
}