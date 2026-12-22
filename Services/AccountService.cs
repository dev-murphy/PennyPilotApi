using Microsoft.EntityFrameworkCore;
using PennyPilotApi.Data;
using PennyPilotApi.DTOs.Account;
using PennyPilotApi.Exceptions;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Models;

namespace PennyPilotApi.Services;

public class AccountService(AppDbContext context): IAccountService
{
  private readonly AppDbContext _context = context;

  public async Task<IEnumerable<AccountResponseDto>> GetAllAsync(Guid id)
  {
    var accounts = await _context.Accounts
      .Where(acc => acc.UserId == id)
      .ToListAsync();

    var balances = await _context.Transactions
      .Where(tx => accounts.Select(acc => acc.Id).Contains(tx.AccountId))
      .GroupBy(tx => tx.AccountId)
      .Select(g => new
      {
        AccountId = g.Key,
        Income = g
          .Where(tx => tx.TransactionType == TransactionType.Income || (tx.TransactionType == TransactionType.BalanceCorrection && tx.BalanceCorrectionType == BalanceCorrectionType.Increase) || (tx.TransactionType == TransactionType.Transfer && tx.TransferDirection == TransferDirection.Incoming))
          .Sum(tx => tx.Amount),
        Expenses = g
          .Where(tx => tx.TransactionType == TransactionType.Expense || (tx.TransactionType == TransactionType.BalanceCorrection && tx.BalanceCorrectionType == BalanceCorrectionType.Decrease) || (tx.TransactionType == TransactionType.Transfer && tx.TransferDirection == TransferDirection.Outgoing))
          .Sum(tx => tx.Amount)
      })
      .ToDictionaryAsync(x => x.AccountId);
      
    return accounts.Select(acc =>
      {
        decimal balance = 0m;
        if (balances.TryGetValue(acc.Id, out var b))
        {
          balance = b.Income - b.Expenses;
        }
        return MapToResponse(acc, balance);
      });
  }

  public async Task<AccountResponseDto?> GetByIdAsync(Guid id, Guid userId)
  {
    var account = await _context.Accounts
      .FirstOrDefaultAsync(acc =>
        acc.Id == id && acc.UserId == userId);

    var income = await _context.Transactions
      .Where(tx => tx.AccountId == id && (tx.TransactionType == TransactionType.Income) || (tx.TransactionType == TransactionType.BalanceCorrection && tx.BalanceCorrectionType == BalanceCorrectionType.Increase) || (tx.TransactionType == TransactionType.Transfer && tx.TransferDirection == TransferDirection.Incoming))
      .SumAsync(tx => (decimal?)tx.Amount) ?? 0m;

    var expenses = await _context.Transactions
      .Where(tx => tx.AccountId == id && (tx.TransactionType == TransactionType.Expense) || (tx.TransactionType == TransactionType.BalanceCorrection && tx.BalanceCorrectionType == BalanceCorrectionType.Decrease) || (tx.TransactionType == TransactionType.Transfer && tx.TransferDirection == TransferDirection.Outgoing))
      .SumAsync(tx => (decimal?)tx.Amount) ?? 0m;

    return account is null ? null : MapToResponse(account, income - expenses);
  }

  public async Task<decimal> GetBalance(Guid id, Guid userId)
  {
    var account = await _context.Accounts.FirstOrDefaultAsync(acc => acc.Id == id && acc.UserId == userId) ?? throw new NotFoundException("Account not found");
    var balance = await _context.Transactions
      .Where(t => t.AccountId == id && t.UserId == userId)
      .SumAsync(t =>
        t.TransactionType == TransactionType.Income ? t.Amount :
        t.TransactionType == TransactionType.Expense ? -t.Amount :
        t.TransactionType == TransactionType.BalanceCorrection ?
          (t.BalanceCorrectionType == BalanceCorrectionType.Increase ? t.Amount :
            -t.Amount) :
        t.TransactionType == TransactionType.Transfer ?
          (t.TransferDirection == TransferDirection.Incoming ? t.Amount :
            -t.Amount) :
        0m
      );

    return balance + account.OriginalBalance;
  }

  public async Task<AccountResponseDto> CreateAsync(CreateAccountDto dto, Guid userId)
  {
    var currency = await _context.Currencies.FirstOrDefaultAsync(curr => curr.Code == dto.CurrencyCode)
      ?? throw new NotFoundException(
        $"Currency {dto.CurrencyCode} was not found."
      );

    var newAccount = new Account
    {
      Name = dto.Name,
      AccountType = dto.AccountType,
      CurrencyCode = dto.CurrencyCode,
      OriginalBalance = dto.OriginalBalance,
      UserId = userId,
    };

    _context.Accounts.Add(newAccount);
    await _context.SaveChangesAsync();
    return MapToResponse(newAccount, 0m);
  }

  public async Task<AccountResponseDto?> UpdateAsync(Guid id, Guid userId, UpdateAccountDto dto)
  {
    var account = await _context.Accounts.FirstOrDefaultAsync(acc => acc.Id == id && acc.UserId == userId);
    if (account is null) return null;

    var transactions = await _context.Transactions
      .Where(tx => tx.AccountId == account.Id)
      .ToListAsync();
    if (transactions.Count > 0 && dto.CurrencyCode != account.CurrencyCode)
    {
      throw new UnprocessableEntityException("Cannot change account's currency when it has transactions");
    }

    var currency = await _context.Currencies.FirstOrDefaultAsync(curr => curr.Code == dto.CurrencyCode)
      ?? throw new NotFoundException(
        $"Currency {dto.CurrencyCode} was not found."
      );

    var balance = transactions.Sum(
      t =>
        t.TransactionType == TransactionType.Income ? t.Amount :
        t.TransactionType == TransactionType.Expense ? -t.Amount :
        t.TransactionType == TransactionType.BalanceCorrection ?
          (t.BalanceCorrectionType == BalanceCorrectionType.Increase ? t.Amount :
            -t.Amount) :
        t.TransactionType == TransactionType.Transfer ?
          (t.TransferDirection == TransferDirection.Incoming ? t.Amount :
            -t.Amount) :
        0m
    );

    account.Name = dto.Name;
    account.AccountType = dto.AccountType;
    account.CurrencyCode = dto.CurrencyCode;
    account.UpdatedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();
    return MapToResponse(account, balance);
  }

  public async Task<bool> DeleteAsync(Guid id, Guid userId)
  {
    var account = await _context.Accounts.FirstOrDefaultAsync(acc => acc.Id == id && acc.UserId == userId);
    if (account is null) return false;

    var transfersExists = await _context.Transfers.AnyAsync(t => t.SourceAccountId == account.Id || t.DestinationAccountId == account.Id);
    var transactionExists = await _context.Transactions.AnyAsync(tx => tx.AccountId == account.Id);
    if (transfersExists || transactionExists)
    {
      throw new UnprocessableEntityException(
        "Transactions / Transfers must be deleted before deleting account"
      );
    }

    _context.Accounts.Remove(account);
    await _context.SaveChangesAsync();
    return true;
  }

  private static AccountResponseDto MapToResponse(Account account, decimal balance)
  {
    return new AccountResponseDto
    {
      Id = account.Id,
      Name = account.Name,
      AccountType = account.AccountType,
      Currency = account.CurrencyCode,
      OriginalBalance = account.OriginalBalance,
      Balance = account.OriginalBalance + balance,
      UserId = account.UserId
    };
  }
}
