using PennyPilotApi.DTOs.Account;
using PennyPilotApi.Models;

namespace PennyPilotApi.Interfaces;

public interface IAccountService
{
  Task<IEnumerable<AccountResponseDto>> GetAllAsync(Guid id);
  Task<AccountResponseDto?> GetByIdAsync(Guid id, Guid userId);
  Task<AccountResponseDto> CreateAsync(CreateAccountDto dto, Guid id);
  Task<AccountResponseDto?> UpdateAsync(Guid id, Guid userId, UpdateAccountDto dto);
  Task<bool> DeleteAsync(Guid id, Guid userId);
}