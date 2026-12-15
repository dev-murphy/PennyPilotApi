namespace PennyPilotApi.Models;

public class Category : BaseEntity
{
  public string Name { get; set; } = "";
  public CategoryType Type { get; set; }
  public Guid? UserId { get; set; }
  public User? User { get; set; }
}

public enum CategoryType
{
  Income,
  Expense
}