using PennyPilotApi.Enums;

namespace PennyPilotApi.Interfaces;

public interface ITokenService
{
  string CreateToken(string userId, UserRole role, DateTime expiryTime);
  string GenerateRefreshToken();
  string HashRefreshToken(string token);
}