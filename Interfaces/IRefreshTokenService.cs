using PennyPilotApi.Models;

namespace PennyPilotApi.Interfaces;

public interface IRefreshTokenService
{
  Task CreateAsync(Guid userId, string refreshToken);
  Task<string> UpdateAsync(RefreshToken token);
}