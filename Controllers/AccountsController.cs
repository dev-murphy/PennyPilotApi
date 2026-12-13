using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

using PennyPilotApi.DTOs.Account;
using PennyPilotApi.Interfaces;

namespace PennyPilotApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("SensitivePolicy")]
public class AccountsController(IAccountService accountService) : ControllerBase
{
  private readonly IAccountService _accountService = accountService;
  
  [HttpGet]
  public async Task<IActionResult> GetAllAccounts()
  {
    var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (Guid.TryParse(id, out Guid userId))
    {
      var accounts = await _accountService.GetAllAsync(userId);
      return Ok(accounts);
    }
    else
    {
      return Unauthorized();
    }
  }

  [HttpGet("{accountId:guid}")]
  public async Task<IActionResult> GetAccountById([FromRoute] Guid accountId)
  {
    var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (Guid.TryParse(id, out Guid userId))
    {
      var account = await _accountService.GetByIdAsync(accountId, userId);
      return account is null ? NotFound() : Ok(account);
    }
    else
    {
      return Unauthorized();
    }
  }

  [HttpPost]
  public async Task<IActionResult> CreateAccount(CreateAccountDto dto)
  {
    var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (Guid.TryParse(id, out Guid userId))
    {
      var newAccount = await _accountService.CreateAsync(dto, userId);
      return Ok(newAccount);
    }
    else
    {
      return Unauthorized();
    }
  }

  [HttpPut("{accountId:guid}")]
  public async Task<IActionResult> UpdateAccount([FromRoute] Guid accountId, UpdateAccountDto dto)
  {
    var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (Guid.TryParse(id, out Guid userId))
    {
      var updatedAccount = await _accountService.UpdateAsync(accountId, userId, dto);
      return updatedAccount is null ? NotFound() : Ok(updatedAccount);
    }
    else
    {
      return Unauthorized();
    }
  }

  [HttpDelete("{accountId:guid}")]
  public async Task<IActionResult> DeleteAccount([FromRoute] Guid accountId)
  {
    var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (Guid.TryParse(id, out Guid userId))
    {
      var isAccountDeleted = await _accountService.DeleteAsync(accountId, userId);
      return isAccountDeleted ? NoContent() : NotFound();
    }
    else
    {
      return Unauthorized();
    }
  }
}