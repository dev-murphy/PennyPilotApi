using System.ComponentModel.DataAnnotations;
using PennyPilotApi.Models;

namespace PennyPilotApi.DTOs.Transaction;

public class CreateTransactionDto
{
  [Required]
  public decimal Amount { get; set; }

  [Required]
  public TransactionType TransactionType { get; set; }
  
  [Required]
  public DateOnly TransactionDate { get; set; }

  public BalanceCorrectionType? BalanceCorrectionType { get; set; }
  public TransferDirection? TransferDirection { get; set; }
  public string? Description { get; set; }
}