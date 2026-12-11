using PennyPilotApi.DTOs;

namespace PennyPilotApi.Interfaces;

public interface IAuthService
{
  Task<AuthResponseDto> RegisterAsync(CreateUserDto dto);
  Task<AuthResponseDto> LoginAsync(LoginDto dto);
  Task LogoutAsync();
}