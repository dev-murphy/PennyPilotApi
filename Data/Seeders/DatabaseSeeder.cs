using PennyPilotApi.DTOs.Database;

namespace PennyPilotApi.Data.Seeders;

public class DatabaseSeeder(IEnumerable<IDatabaseSeeder> seeders)
{
  private readonly IEnumerable<IDatabaseSeeder> _seeders = seeders;
  
  public async Task SeedAsync(CancellationToken cancellationToken = default)
  {
    foreach (var seeder in _seeders)
    {
      await seeder.SeedAsync(cancellationToken);
    }
  }
}