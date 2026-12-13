using PennyPilotApi.DTOs.User;
using PennyPilotApi.Models;

namespace PennyPilotApi.Interfaces;

public interface IUserService
{
  Task<IEnumerable<UserResponseDto>> GetAllAsync();
  Task<User?> GetByIdAsync(Guid id);
  Task<UserResponseDto?> GetByEmailAsync(string email);
  Task<User> CreateAsync(CreateUserDto dto);
  Task<UserResponseDto?> UpdateAsync(UpdateUserDto dto);
  Task<bool> DeleteAsync(Guid id);
  Task UpdatePasswordHashAsync(User user);
}