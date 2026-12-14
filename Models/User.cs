using PennyPilotApi.Enums;

namespace PennyPilotApi.Models;

public class User : BaseEntity
{
  public string FirstName { get; set; } = "";
  public string LastName { get; set; } = "";
  public string Email { get; set; } = "";
  public string PasswordHash { get; set; } = "";
  public UserRole Role { get; set; } = UserRole.User;
  public ICollection<Account> Accounts { get; set; } = new HashSet<Account>();
  public ICollection<Category> Categories { get; set; } = new HashSet<Category>();
}