using Beam.Data.Persistance;
using Beam.Data.Persistance.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace Beam.Configurations.DI;

internal static class Persistance
{
    public static IServiceCollection AddPersistance(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddDbConfig(configuration);

        return services;
    }

    public static IServiceCollection AddDbConfig(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        // var hostingEnvironment = services.BuildServiceProvider().GetService<IHostingEnvironment>();
        // if env is dev use local db
        // string connectionString;
        // if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
        //     connectionString = configuration.GetConnectionString("Local")!;
        // else
        //     connectionString = configuration.GetConnectionString("Neon")!;

        var connectionString = configuration.GetConnectionString("Neon")!;

        services.AddSingleton<DBSavingChangesInterceptor>();

        services.AddDbContext<AppDbContext>(
            (sp, optionsBuilder) =>
            {
                optionsBuilder.UseNpgsql(connectionString);
                optionsBuilder.EnableSensitiveDataLogging();
                optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);
                optionsBuilder.AddInterceptors(sp.GetRequiredService<DBSavingChangesInterceptor>());
            }
        );

        return services;
    }
}
