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
      .Select(acc => MapToResponse(acc))
      .ToListAsync();
      
    return accounts;
  }

  public async Task<AccountResponseDto?> GetByIdAsync(Guid id, Guid userId)
  {
    var account = await _context.Accounts
      .FirstOrDefaultAsync(acc =>
        acc.Id == id && acc.UserId == userId);

    return account is null ? null : MapToResponse(account);
  }

  public async Task<AccountResponseDto> CreateAsync(CreateAccountDto dto, Guid userId)
  {
    var currency = await _context.Currencies.FirstOrDefaultAsync(curr => curr.Code == dto.CurrencyCode) 
      ?? throw new InvalidCurrencyException(
        $"Currency {dto.CurrencyCode} was not found."
      );
    
    var newAccount = new Account
    {
      Name = dto.Name,
      AccountType = dto.AccountType,
      CurrencyCode = dto.CurrencyCode,
      Balance = dto.Balance,
      UserId = userId,
    };

    _context.Accounts.Add(newAccount);
    await _context.SaveChangesAsync();
    return MapToResponse(newAccount);
  }

  public async Task<AccountResponseDto?> UpdateAsync(Guid id, Guid userId, UpdateAccountDto dto)
  {
    var account = await _context.Accounts.FirstOrDefaultAsync(acc => acc.Id == id && acc.UserId == userId);
    var currency = await _context.Currencies.FirstOrDefaultAsync(curr => curr.Code == dto.CurrencyCode) 
      ?? throw new InvalidCurrencyException(
        $"Currency {dto.CurrencyCode} was not found."
      );;

    if (account is null) return null;

    account.Name = dto.Name;
    account.AccountType = dto.AccountType;
    account.CurrencyCode = dto.CurrencyCode;
    account.UpdatedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();
    return MapToResponse(account);
  }

  public async Task<bool> DeleteAsync(Guid id, Guid userId)
  {
    var account = await _context.Accounts.FirstOrDefaultAsync(acc => acc.Id == id && acc.UserId == userId);
    if (account is null) return false;

    _context.Accounts.Remove(account);
    await _context.SaveChangesAsync();
    return true;
  }

  private static AccountResponseDto MapToResponse(Account account)
  {
    return new AccountResponseDto
    {
      Id = account.Id,
      Name = account.Name,
      AccountType = account.AccountType,
      Currency = account.CurrencyCode,
      Balance = account.Balance,
      UserId = account.UserId
    };
  }
}