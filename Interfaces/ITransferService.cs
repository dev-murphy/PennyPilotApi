using PennyPilotApi.DTOs.Transfer;

namespace PennyPilotApi.Interfaces;

public interface ITransferService
{
  Task<TransferResponseDto> CreateAsync(CreateTransferDto dto, Guid userId);
  Task DeleteAsync(Guid transferId, Guid userId);
}