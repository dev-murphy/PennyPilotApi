using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

using PennyPilotApi.DTOs.Account;
using PennyPilotApi.Extensions;
using PennyPilotApi.Interfaces;

namespace PennyPilotApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("SensitivePolicy")]
public class AccountsController(
  IAccountService accountService,
  ITransactionService _transactionService) : ControllerBase
{
  private readonly IAccountService _accountService = accountService;
  
  [HttpGet]
  public async Task<IActionResult> GetAllAccounts()
  {
    var userId = User.GetUserId();
    var accounts = await _accountService.GetAllAsync(userId);
    return Ok(accounts);
  }

  [HttpGet("{accountId:guid}")]
  public async Task<IActionResult> GetAccountById([FromRoute] Guid accountId)
  {
    var userId = User.GetUserId();
    var account = await _accountService.GetByIdAsync(accountId, userId);
    return account is null ? NotFound() : Ok(account);
  }

  [HttpGet("{accountId:guid}/transactions")]
  public async Task<IActionResult> GetAllTransactionsForAccount([FromRoute] Guid accountId)
  {
    var userId = User.GetUserId();
    var transactions = await _transactionService.GetAllForAccountAsync(accountId, userId);
    return Ok(transactions);
  }

  [HttpPost]
  public async Task<IActionResult> CreateAccount(CreateAccountDto dto)
  {
    var userId = User.GetUserId();
    var newAccount = await _accountService.CreateAsync(dto, userId);
    return Ok(newAccount);
  }

  [HttpGet("{id:guid}/balance")]
  public async Task<IActionResult> GetBalanceForAccount([FromRoute] Guid id)
  {
    var userId = User.GetUserId();
    var balance = await _accountService.GetBalance(id, userId);
    return Ok(balance);
  }

  [HttpPut("{accountId:guid}")]
  public async Task<IActionResult> UpdateAccount([FromRoute] Guid accountId, UpdateAccountDto dto)
  {
    var userId = User.GetUserId();
    var updatedAccount = await _accountService.UpdateAsync(accountId, userId, dto);
    return updatedAccount is null ? NotFound() : Ok(updatedAccount);
  }

  [HttpDelete("{accountId:guid}")]
  public async Task<IActionResult> DeleteAccount([FromRoute] Guid accountId)
  {
    var userId = User.GetUserId();
    var isAccountDeleted = await _accountService.DeleteAsync(accountId, userId);
    return isAccountDeleted ? NoContent() : NotFound();
  }
}