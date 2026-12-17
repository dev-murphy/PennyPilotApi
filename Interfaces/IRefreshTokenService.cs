using PennyPilotApi.Models;

namespace PennyPilotApi.Interfaces;

public interface IRefreshTokenService
{
  Task<DateTime> CreateAsync(Guid userId, string refreshToken);
  Task<(User User, string NewRefreshToken, DateTime RefreshTokenExpiryTime)> RotateAsync(string refreshToken);
  Task RevokeFamilyAsync(string refreshToken, Guid userId);
}