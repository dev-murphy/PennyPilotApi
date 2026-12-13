using PennyPilotApi.Models;
using Microsoft.EntityFrameworkCore;

namespace PennyPilotApi.Data;

public class AppDbContext(
  DbContextOptions<AppDbContext> options
) : DbContext(options)
{
  public DbSet<Account> Accounts => Set<Account>();
  public DbSet<Category> Categories => Set<Category>();
  public DbSet<Currency> Currencies => Set<Currency>();
  public DbSet<ExchangeRate> ExchangeRate => Set<ExchangeRate>();
  public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
  public DbSet<Transaction> Transactions => Set<Transaction>();
  public DbSet<User> Users => Set<User>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<User>()
      .HasIndex(user => new { user.Email })
      .IsUnique();

    // User -> Account
    modelBuilder.Entity<User>()
      .HasMany(u => u.Accounts)
      .WithOne(a => a.User)
      .HasForeignKey(a => a.UserId);

    // User -> Category
    modelBuilder.Entity<User>()
      .HasMany(u => u.Categories)
      .WithOne(c => c.User)
      .HasForeignKey(c => c.UserId)
      .OnDelete(DeleteBehavior.Cascade);

    // Account
    modelBuilder.Entity<Account>()
      .HasIndex(acc => new { acc.UserId })
      .IsUnique();

    // Refresh Tokens
    modelBuilder.Entity<RefreshToken>()
      .HasIndex(token => new { token.TokenHash })
      .IsUnique();
  }
}