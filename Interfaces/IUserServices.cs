using PennyPilotApi.DTOs;

namespace PennyPilotApi.Interfaces;

public interface IUserService
{
  Task<IEnumerable<UserResponseDto>> GetAllAsync();
  Task<UserResponseDto?> GetByEmailAsync(string email);
  Task<UserResponseDto> CreateAsync(CreateUserDto dto);
  Task<UserResponseDto?> UpdateAsync(UpdateUserDto dto);
  Task<bool> DeleteAsync(string email);
}