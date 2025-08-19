namespace Beam.Data.Persistance.Seeder;

public class DatabaseSeeder : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(IServiceProvider serviceProvider, ILogger<DatabaseSeeder> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Wait until the application is fully started
        await Task.Delay(1000, stoppingToken);

        using (var scope = _serviceProvider.CreateScope())
        {
            var seeders = scope.ServiceProvider.GetServices<ISeeder>();
            foreach (var seeder in seeders.OrderBy(s => s.ExecutionOrder))
            {
                _logger.LogInformation($"Seeding {seeder.GetType().Name}");
                await seeder.SeedAsync();
            }
        }
    }
}
