using Microsoft.EntityFrameworkCore;
using PennyPilotApi.Data;
using PennyPilotApi.DTOs.Transfer;
using PennyPilotApi.Exceptions;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Models;

namespace PennyPilotApi.Services;

public class TransferService(AppDbContext context): ITransferService
{
  private readonly AppDbContext _context = context;

  public async Task<TransferResponseDto> CreateAsync(CreateTransferDto dto, Guid userId)
  {
    var source = await _context.Accounts.FirstOrDefaultAsync(acc => acc.Id == dto.SourceAccountId && acc.UserId == userId);
    var destination = await _context.Accounts.FirstOrDefaultAsync(acc => acc.Id == dto.DestinationAccountId && acc.UserId == userId);

    if (source == null || destination == null)
    {
      throw new NotFoundException("Accounts not found");
    }
    else if (source.Id == destination.Id)
    {
      throw new UnprocessableEntityException("Cannot transfer to the same account");
    }
    else if (dto.Amount <= 0)
    {
      throw new UnprocessableEntityException("Transfer amount must be greater than zero");
    }
    else if (source.CurrencyCode != destination.CurrencyCode)
    {
      if (dto.DestinationAmount == null)
      {
        throw new UnprocessableEntityException("Destination Amount must be set when transfer between accounts of different currencies");
      }
      else if (dto.DestinationAmount <= 0)
      {
        throw new UnprocessableEntityException("Destination Amount must be greater than zero");
      }
      else if (dto.DestinationAmount == dto.Amount)
      {
        throw new UnprocessableEntityException("Destination Amount must be different from source amount");
      }
    }
    else if (dto.DestinationAmount != null && dto.DestinationAmount != dto.Amount)
    {
      throw new UnprocessableEntityException("Destination Amount must be empty or match the source amount when account's currencies are the same.");
    }
    
    var transfer = new Transfer
    {
      UserId = userId,
      SourceAccountId = source.Id,
      DestinationAccountId = destination.Id,
      SourceAmount = dto.Amount,
      DestinationAmount = dto.DestinationAmount ?? dto.Amount,
      TransferDate = dto.TransferDate,
      Description = dto.Description
    };

    var outgoing = new Transaction
    {
      Amount = transfer.SourceAmount,
      AccountId = source.Id,
      TransactionDate = transfer.TransferDate,
      TransactionType = TransactionType.Transfer,
      TransferDirection = TransferDirection.Outgoing,
      TransferId = transfer.Id,
      Description = transfer.Description,
      UserId = userId
    };

    var incoming = new Transaction
    {
      Amount = transfer.DestinationAmount,
      AccountId = destination.Id,
      TransactionDate = transfer.TransferDate,
      TransactionType = TransactionType.Transfer,
      TransferDirection = TransferDirection.Incoming,
      TransferId = transfer.Id,
      Description = transfer.Description,
      UserId = userId
    };

    _context.Transfers.Add(transfer);
    _context.Transactions.AddRange(outgoing, incoming);

    await _context.SaveChangesAsync();
    return MapToResponse(transfer, incoming.Id, outgoing.Id);
  }

  public async Task DeleteAsync(Guid transferId, Guid userId)
  {
    var transfer = await _context.Transfers
      .FirstOrDefaultAsync(t => t.Id == transferId && t.UserId == userId) ??
      throw new NotFoundException("Transfer not found");

    var transactions = await _context.Transactions.Where(t => t.TransferId == transfer.Id && t.UserId == userId).ToListAsync();

    _context.RemoveRange(transactions);
    _context.Remove(transfer);

    await _context.SaveChangesAsync();
  }

  private static TransferResponseDto MapToResponse(Transfer t, Guid incomingId, Guid outgoingId)
  {
    return new TransferResponseDto
    {
      Id = t.Id,
      SourceAccountId = t.SourceAccountId,
      DestinationAccountId = t.DestinationAccountId,
      Amount = t.SourceAmount,
      DestinationAmount = t.DestinationAmount,
      TransferDate = t.TransferDate,
      Description = t.Description,
      OutgoingTransactionId = outgoingId,
      IncomingTransactionId = incomingId,
    };
  }
}