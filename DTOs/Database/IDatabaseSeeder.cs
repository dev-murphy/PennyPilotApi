namespace PennyPilotApi.DTOs.Database;

public interface IDatabaseSeeder
{
  Task SeedAsync(CancellationToken cancellationToken = default);
}