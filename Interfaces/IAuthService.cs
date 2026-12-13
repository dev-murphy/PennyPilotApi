using PennyPilotApi.DTOs.Auth;
using PennyPilotApi.DTOs.User;

namespace PennyPilotApi.Interfaces;

public interface IAuthService
{
  Task<AuthResponseDto> RegisterAsync(CreateUserDto dto);
  Task<AuthResponseDto> LoginAsync(LoginDto dto);
  Task<AuthResponseDto> RefreshTokenAsync(string token);
  Task LogoutAsync(string token, Guid userId);
}