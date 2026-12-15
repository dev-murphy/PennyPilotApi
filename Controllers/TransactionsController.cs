using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PennyPilotApi.Interfaces;
using PennyPilotApi.Extensions;
using PennyPilotApi.DTOs.Transaction;

namespace PennyPilotApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransactionsController(
  ITransactionService transactionService
) : ControllerBase
{
  private readonly ITransactionService _transactionService = transactionService;

  [HttpGet]
  public async Task<IActionResult> GetAllTransactions()
  {
    var userId = User.GetUserId();
    var transactions = await _transactionService.GetAllAsync(userId);
    return Ok(transactions);
  }

  [HttpGet("{id:guid}")]
  public async Task<IActionResult> GetTransactionById([FromRoute] Guid id)
  {
    var userId = User.GetUserId();
    var transaction = await _transactionService.GetByIdAsync(id, userId);
    return Ok(transaction);
  }

  [HttpPost]
  public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionRequestDto dto)
  {
    var userId = User.GetUserId();
    var transactionData = new CreateTransactionDto
    {
      Amount = dto.Amount,
      Description = dto.Description,
      TransactionDate = dto.TransactionDate,
      TransactionType = dto.TransactionType,
      TransferDirection = dto.TransferDirection,
      BalanceCorrectionType = dto.BalanceCorrectionType
    };
    
    var newTransaction = await _transactionService.CreateAsync(
      transactionData,
      userId,
      dto.AccountId,
      dto.CategoryId
    );
    return Ok(newTransaction);
  }

  [HttpPut("{id:guid}")]
  public async Task<IActionResult> UpdateTransaction(
    [FromBody] UpdateTransactionDto dto,
    [FromRoute] Guid id)
  {
    var userId = User.GetUserId();
    await _transactionService.UpdateAsync(dto, id, userId);
    return NoContent();
  }

  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> DeleteTransaction([FromRoute] Guid id)
  {
    var userId = User.GetUserId();
    await _transactionService.DeleteAsync(id, userId);
    return NoContent();
  }
}