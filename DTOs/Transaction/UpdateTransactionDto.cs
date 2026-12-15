using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs.Transaction;

public class UpdateTransactionDto
{
  public decimal Amount { get; set; }
  public string? Description { get; set; }
  public DateOnly TransactionDate { get; set; }
  public TransactionType TransactionType { get; set; }
  public BalanceCorrectionType? BalanceCorrectionType { get; set; }
  public TransferDirection? TransferDirection { get; set; }
  public Guid? CategoryId { get; set; }
}