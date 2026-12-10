namespace PennyPilotApi.Models;

public class Category: BaseEntity
{
  public string Name { get; set; } = "";
  public string Type { get; set; } = "";
  public Guid OwnerUserId { get; set; }
}