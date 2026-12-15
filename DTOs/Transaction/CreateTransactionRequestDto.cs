using System.ComponentModel.DataAnnotations;
using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs.Transaction;

public class CreateTransactionRequestDto
{
  [Required]
  public Guid AccountId { get; set; }
  
  public decimal Amount { get; set; }
  public DateOnly TransactionDate { get; set; }
  public TransactionType TransactionType { get; set; }
  
  public Guid? CategoryId { get; set; }
  public string? Description { get; set; }
  public BalanceCorrectionType? BalanceCorrectionType { get; set; }
  public TransferDirection? TransferDirection { get; set; }
}