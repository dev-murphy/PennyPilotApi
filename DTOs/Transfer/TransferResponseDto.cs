namespace PennyPilotApi.DTOs.Transfer;

public class TransferResponseDto
{
  public Guid Id { get; set; }
  public Guid SourceAccountId { get; set; }
  public Guid DestinationAccountId { get; set; }
  public decimal Amount { get; set; }
  public decimal? DestinationAmount { get; set; }
  public DateOnly TransferDate { get; set; }
  public string? Description { get; set; }
  public Guid IncomingTransactionId { get; set; }
  public Guid OutgoingTransactionId { get; set; }
}