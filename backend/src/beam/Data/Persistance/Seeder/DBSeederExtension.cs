namespace Beam.Data.Persistance.Seeder;

public static class DBSeederExtension
{
    public static IServiceCollection AddDBSeeder(this IServiceCollection services)
    {
        services.AddScoped<ISeeder, UsersSeeder>();

        services.AddHostedService<DatabaseSeeder>();
        return services;
    }
}
