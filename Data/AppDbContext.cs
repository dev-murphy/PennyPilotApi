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
}