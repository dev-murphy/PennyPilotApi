namespace PennyPilotApi.Models;

public class Category()
{
  public Guid Id { get; set; }
  public string Name { get; set; } = "";
  public string Type { get; set; } = "";
  public Guid OwnerUserId { get; set; }
}