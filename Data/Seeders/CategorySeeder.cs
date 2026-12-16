using Microsoft.EntityFrameworkCore;
using PennyPilotApi.DTOs.Database;
using PennyPilotApi.Models;

namespace PennyPilotApi.Data.Seeders;

public class CategorySeeder(AppDbContext context): IDatabaseSeeder
{
  private readonly AppDbContext _context = context;
  private readonly List<Category> systemCategories = [ 
    // Expense categories
    new()
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
        Name = "Food & Dining",
        Type = CategoryType.Expense,
        UserId = null
    },
    new()
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
        Name = "Transportation",
        Type = CategoryType.Expense,
        UserId = null
    },
    new()
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000003"),
        Name = "Housing",
        Type = CategoryType.Expense,
        UserId = null
    },
    new()
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000004"),
        Name = "Utilities",
        Type = CategoryType.Expense,
        UserId = null
    },

    // Income categories
    new()
    {
        Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
        Name = "Salary",
        Type = CategoryType.Income,
        UserId = null
    },
    new()
    {
        Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
        Name = "Business",
        Type = CategoryType.Income,
        UserId = null
    },
    new()
    {
        Id = Guid.Parse("20000000-0000-0000-0000-000000000003"),
        Name = "Investments",
        Type = CategoryType.Income,
        UserId = null
    }];

  public async Task SeedAsync(CancellationToken cancellationToken = default)
  {
    foreach (var item in systemCategories)
    {
      var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == item.Id, cancellationToken);
      if (category is null)
      {
        _context.Categories.Add(item);
      }

      await _context.SaveChangesAsync(cancellationToken);
    }
  }
}