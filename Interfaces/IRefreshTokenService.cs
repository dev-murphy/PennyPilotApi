using PennyPilotApi.Models;

namespace PennyPilotApi.Interfaces;

public interface IRefreshTokenService
{
  Task CreateAsync(Guid userId, string refreshToken);
  Task<(User User, string NewRefreshToken)> RotateAsync(string refreshToken);
  Task RevokeFamilyAsync(string refreshToken, Guid userId);
}