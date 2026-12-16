using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using PennyPilotApi.Models;
using PennyPilotApi.Enums;
using PennyPilotApi.DTOs.Database;

namespace PennyPilotApi.Data.Seeders;

public class AdminUserSeeder(
  AppDbContext context,
  IPasswordHasher<User> passwordHasher,
  IConfiguration configuration): IDatabaseSeeder
{
  private readonly AppDbContext _context = context;
  private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;
  private readonly IConfiguration _configuration = configuration;

  public async Task SeedAsync(CancellationToken cancellationToken = default)
  {
    var email = _configuration["SeedAdmin:Email"]?.Trim().ToLowerInvariant();
    var password = _configuration["SeedAdmin:Password"];

    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
    {
      throw new InvalidOperationException(
        "Admin seed credentials are missing."
      );
    }

    var adminExists = await _context.Users.AnyAsync(u => u.Email.Equals(email), cancellationToken);
    if (adminExists) return;

    var admin = new User
    {
      Id = Guid.NewGuid(),
      Email = email,
      FirstName = "Administrator",
      LastName = "PennyPilot",
      Role = UserRole.Admin,
      CreatedAt = DateTime.UtcNow,
      UpdatedAt = DateTime.UtcNow,
    };

    admin.PasswordHash = _passwordHasher.HashPassword(
      admin,
      password
    );

    _context.Users.Add(admin);
    await _context.SaveChangesAsync(cancellationToken);
  }
}