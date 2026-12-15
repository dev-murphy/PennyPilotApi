using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PennyPilotApi.DTOs.Transfer;
using PennyPilotApi.Extensions;
using PennyPilotApi.Interfaces;

namespace PennyPilotApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransfersController(ITransferService transferService) : ControllerBase
{
  private readonly ITransferService _transferService = transferService;

  [HttpPost]
  public async Task<IActionResult> CreateTransfer(CreateTransferDto dto)
  {
    var userId = User.GetUserId();
    var transfer = await _transferService.CreateAsync(dto, userId);
    return Ok(transfer);
  }

  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> DeleteTransfer([FromRoute] Guid id)
  {
    var userId = User.GetUserId();
    await _transferService.DeleteAsync(id, userId);
    return NoContent();
  }
}