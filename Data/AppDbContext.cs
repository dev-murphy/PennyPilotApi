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
  public DbSet<Transfer> Transfers => Set<Transfer>();
  public DbSet<User> Users => Set<User>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // User 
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
      .HasIndex(acc => new { acc.UserId });

    // Account -> Currency
    modelBuilder.Entity<Account>()
      .HasOne(acc => acc.Currency)
      .WithMany()
      .HasPrincipalKey(c => c.Code)
      .HasForeignKey(acc => acc.CurrencyCode)
      .OnDelete(DeleteBehavior.Restrict);

    // Transaction
    modelBuilder.Entity<Transaction>()
      .HasIndex(t => new { t.AccountId, t.UserId });

    // Transaction -> Category
    modelBuilder.Entity<Transaction>()
      .HasOne(t => t.Category)
      .WithMany()
      .HasForeignKey(t => t.CategoryId)
      .OnDelete(DeleteBehavior.SetNull);

    // Currency
    modelBuilder.Entity<Currency>()
      .HasIndex(curr => new { curr.Code })
      .IsUnique();

    // Refresh Tokens
    modelBuilder.Entity<RefreshToken>()
      .HasIndex(token => new { token.TokenHash })
      .IsUnique();

    // Refresh Tokens FamilyId Index
    modelBuilder.Entity<RefreshToken>()
      .HasIndex(token => token.FamilyId);

    // Transfer -> Source Account
    modelBuilder.Entity<Transfer>()
      .HasOne(t => t.SourceAccount)
      .WithMany()
      .HasForeignKey(t => t.SourceAccountId)
      .OnDelete(DeleteBehavior.Restrict);

    // Transfer -> Destination Account
    modelBuilder.Entity<Transfer>()
      .HasOne(t => t.DestinationAccount)
      .WithMany()
      .HasForeignKey(t => t.DestinationAccountId)
      .OnDelete(DeleteBehavior.Restrict);

    // Transfers -> Transactions
    modelBuilder.Entity<Transfer>()
      .HasMany(t => t.Transactions)
      .WithOne(tx => tx.Transfer)
      .HasForeignKey(tx => tx.TransferId); 
  }
}