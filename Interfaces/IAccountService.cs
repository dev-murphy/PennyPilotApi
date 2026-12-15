using PennyPilotApi.DTOs.Account;

namespace PennyPilotApi.Interfaces;

public interface IAccountService
{
  Task<IEnumerable<AccountResponseDto>> GetAllAsync(Guid id);
  Task<AccountResponseDto?> GetByIdAsync(Guid id, Guid userId);
  Task<AccountResponseDto> CreateAsync(CreateAccountDto dto, Guid id);
  Task<decimal> GetBalance(Guid id, Guid userId);
  Task<AccountResponseDto?> UpdateAsync(Guid id, Guid userId, UpdateAccountDto dto);
  Task<bool> DeleteAsync(Guid id, Guid userId);
}