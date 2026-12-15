using PennyPilotApi.DTOs.Transaction;

namespace PennyPilotApi.Interfaces;

public interface ITransactionService
{
  Task<TransactionResponseDto> CreateAsync(CreateTransactionDto dto, Guid userId, Guid accountId, Guid? categoryId);
  Task<IEnumerable<TransactionResponseDto>> GetAllAsync(Guid userId);
  Task<TransactionResponseDto> GetByIdAsync(Guid transactionId, Guid userId);
  Task<IEnumerable<TransactionResponseDto>> GetAllForAccountAsync(Guid accountId, Guid userId);
  Task UpdateAsync(UpdateTransactionDto dto, Guid transactionId, Guid userId);
  Task DeleteAsync(Guid transactionId, Guid userId);
}