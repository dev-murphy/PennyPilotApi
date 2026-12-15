using Microsoft.EntityFrameworkCore;

using PennyPilotApi.Data;
using PennyPilotApi.Models;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Exceptions;
using PennyPilotApi.DTOs.Transaction;

namespace PennyPilotApi.Services;

public class TransactionService(
  AppDbContext context
) : ITransactionService
{
  private readonly AppDbContext _context = context;

  public async Task<TransactionResponseDto> CreateAsync(
    CreateTransactionDto dto,
    Guid userId,
    Guid accountId,
    Guid? categoryId)
  {
    var account = await _context.Accounts.FirstOrDefaultAsync(
      acc => acc.Id == accountId && acc.UserId == userId
    ) ?? throw new NotFoundException("Account not found");

    if (
      (dto.TransactionType == TransactionType.Income ||
        dto.TransactionType == TransactionType.Expense) &&
      categoryId is null)
    {
      throw new UnprocessableEntityException("Category must be set if transaction type is Income or Expense");
    }
    else if (dto.TransactionType == TransactionType.Transfer)
    {
      throw new UnprocessableEntityException("Transfers must be created using the transfers endpoint.");
    }
    else if (dto.Amount <= 0)
    {
      throw new UnprocessableEntityException("Transaction amount must be greater than zero.");
    }

    var category = await _context.Categories.FirstOrDefaultAsync(
      ct => ct.Id == categoryId && (ct.UserId == userId || ct.UserId == null)
    );

    // Check if transaction is not income or expense
    // let it pass through else ensure it matches category
    bool isValid = dto.TransactionType switch
    {
      TransactionType.Income => category?.Type == CategoryType.Income,
      TransactionType.Expense => category?.Type == CategoryType.Expense,
      TransactionType.BalanceCorrection => true,
      _ => false
    };

    if (!isValid)
    {
      throw new UnprocessableEntityException("Category type does not match transaction type.");
    }

    // Check if transaction type is Balance Correction
    // and ensure BalanceCorrection is set
    if (dto.TransactionType == TransactionType.BalanceCorrection && dto.BalanceCorrectionType == null)
    {
      throw new UnprocessableEntityException("Balance correction direction must be set when doing balance correction");
    }

    var newTransaction = new Transaction
    {
      Amount = dto.Amount,
      Description = dto.Description,
      TransactionDate = dto.TransactionDate,
      TransactionType = dto.TransactionType,
      BalanceCorrectionType = dto.BalanceCorrectionType,
      CategoryId = category?.Id,
      UserId = userId,
      AccountId = accountId,
    };

    _context.Transactions.Add(newTransaction);
    await _context.SaveChangesAsync();
    return MapToResponse(newTransaction);
  }

  public async Task<IEnumerable<TransactionResponseDto>> GetAllAsync(Guid userId)
  {
    var transactions = await _context.Transactions
      .Where(t => t.UserId == userId)
      .Select(t => MapToResponse(t))
      .ToListAsync();

    return transactions;
  }

  public async Task<TransactionResponseDto> GetByIdAsync(Guid transactionId, Guid userId)
  {
    var transaction = await _context.Transactions.FirstOrDefaultAsync(
      t => t.Id == transactionId && t.UserId == userId
    ) ?? throw new NotFoundException("Transaction not found");

    return MapToResponse(transaction);
  }

  public async Task<IEnumerable<TransactionResponseDto>> GetAllForAccountAsync(Guid accountId, Guid userId)
  {
    var accountExists = await _context.Accounts.AnyAsync(acc => acc.Id == accountId && acc.UserId == userId);
    if (!accountExists)
    {
      throw new NotFoundException("Account not found");
    }

    var transactions = await _context.Transactions
      .Where(t => t.AccountId == accountId && t.UserId == userId)
      .Select(t => MapToResponse(t))
      .ToListAsync();

    return transactions;
  }

  public async Task UpdateAsync(UpdateTransactionDto dto, Guid transactionId, Guid userId)
  {
    if ((dto.TransactionType == TransactionType.Income || dto.TransactionType == TransactionType.Expense) && dto.CategoryId is null)
    {
      throw new UnprocessableEntityException("Category is required when transaction type is Income or Expense");
    }
    else if (dto.TransactionType == TransactionType.Transfer)
    {
      throw new UnprocessableEntityException("Transfers must be updated using the transfers endpoint.");
    }
    else if (dto.Amount <= 0)
    {
      throw new UnprocessableEntityException("Transaction amount must be greater than zero");
    }

    var category = await _context.Categories.FirstOrDefaultAsync(
      ct => ct.Id == dto.CategoryId && (ct.UserId == userId || ct.UserId == null)
    );

    // Check if transaction is not income or expense
    // let it pass through else ensure it matches category
    bool isValid = dto.TransactionType switch
    {
      TransactionType.Income => category?.Type == CategoryType.Income,
      TransactionType.Expense => category?.Type == CategoryType.Expense,
      TransactionType.BalanceCorrection => true,
      _ => false
    };

    if (!isValid)
    {
      throw new UnprocessableEntityException("Category type does not match transaction type.");
    }

    // Check if transaction type is Balance Correction
    // and ensure BalanceCorrection is set
    if (dto.TransactionType == TransactionType.BalanceCorrection && dto.BalanceCorrectionType == null)
    {
      throw new UnprocessableEntityException("Balance correction direction must be set when doing balance correction");
    }

    var transaction = await _context.Transactions
      .FirstOrDefaultAsync(t => t.Id == transactionId && t.UserId == userId)
        ?? throw new NotFoundException("Transaction not found");

    if(transaction.TransferId != null)
    {
      throw new UnprocessableEntityException("Transfers must be updated using the transfers endpoint.");
    }
   
    transaction.Amount = dto.Amount;
    transaction.Description = dto.Description;
    transaction.TransactionDate = dto.TransactionDate;
    transaction.TransactionType = dto.TransactionType;
    transaction.BalanceCorrectionType = dto.BalanceCorrectionType;
    transaction.CategoryId = category?.Id;
    transaction.UpdatedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(Guid transactionId, Guid userId)
  {
    var transaction = await _context.Transactions
      .FirstOrDefaultAsync(t => t.Id == transactionId && t.UserId == userId)
        ?? throw new NotFoundException("Transaction not found");

    if(transaction.TransferId != null)
    {
      throw new UnprocessableEntityException("Transfers must be deleted using the transfers endpoint.");
    }

    _context.Transactions.Remove(transaction);
    await _context.SaveChangesAsync();
  }

  public static TransactionResponseDto MapToResponse(Transaction t)
  {
    return new TransactionResponseDto
    {
      Id = t.Id,
      Amount = t.Amount,
      TransactionDate = t.TransactionDate,
      TransactionType = t.TransactionType,
      TransferDirection = t.TransferDirection,
      BalanceCorrectionType = t.BalanceCorrectionType,
      UserId = t.UserId,
      AccountId = t.AccountId,
      CategoryId = t.CategoryId,
      Description = t.Description,
    };
  }
}