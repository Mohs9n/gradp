using System.Text.Json.Serialization;
using Beam.Abstractions;
using Beam.Abstractions.Services.Application;
using Beam.Abstractions.Services.Auth;
using Beam.Abstractions.Services.Infrastructure;
using Beam.Configurations.DI;
using Beam.Configurations.Extensions;
using Beam.Configurations.Options;
using Beam.Data.Persistance.Seeder;
using Beam.Services.Application.Appointments;
using Beam.Services.Application.Users;
using Beam.Services.Auth;
using Beam.Services.Infrastructure;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;

public static class DI
{
    public static IServiceCollection ConfigureDI(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services
            .ConfigureAuthentication(configuration)
            .AddPersistance(configuration)
            .AddEmail(configuration)
            .AddServices(configuration)
            .AddDBSeeder()
            .ConfigureCors();

        return services;
    }

    public static IServiceCollection AddServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddHttpContextAccessor();

        // services.AddHttpClient();
        services.AddHttpClient(
            "ModelServerClient",
            client =>
            {
                // client.BaseAddress = new Uri("http://localhost:8000");
                client.BaseAddress = new Uri(
                    "https://commodities-tracks-athens-injection.trycloudflare.com"
                );
            }
        );

        services.AddApplicationServices(configuration);

        services.AddEndpoints();

        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

        services.AddSwagger();

        services.AddValidatorsFromAssemblyContaining(
            typeof(AssemblyReference),
            includeInternalTypes: true
        );

        // var hostingEnvironment = services.BuildServiceProvider().GetService<IWebHostEnvironment>();

        services.AddProblemDetails();
        // .AddExceptionHandler<GlobalExceptionHandler>();

        // if (!hostingEnvironment?.IsDevelopment() == true)
        // {
        //     services.AddExceptionHandler<GlobalExceptionHandler>();
        // }
        return services;
    }

    public static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddOpenApi();

        services.AddSwaggerGen(o =>
        {
            var securityScheme = new OpenApiSecurityScheme
            {
                Name = "JWT Authentication",
                Description = "Enter JWT Bearer token **_only_**",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = JwtBearerDefaults.AuthenticationScheme,
                BearerFormat = "JWT",
            };

            var securityRequirement = new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = JwtBearerDefaults.AuthenticationScheme,
                        },
                    },
                    []
                },
            };

            o.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);
            o.AddSecurityRequirement(securityRequirement);
        });

        return services;
    }

    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        /* services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>)); */
        /* services.AddScoped<IUnitOfWork, UnitOfWork>(); */

        services.Configure<ImageKitSettings>(configuration.GetSection(ImageKitSettings.Section));
        services.AddTransient<IImageKitService, ImageKitService>();
        services.Configure<CloudinarySettings>(
            configuration.GetSection(CloudinarySettings.Section)
        );
        services.AddTransient<ICloudinaryService, CloudinaryService>();

        services.AddScoped<IOTPService, OTPService>();

        services.AddScoped<IUserService, UserService>();

        services.AddScoped<ICurrentUserProvider, CurrentUserProvider>();

        services.AddScoped<IAppointmentRepository, AppointmentRepository>();

        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();

        services.AddScoped<ICookieService, CookieService>();

        return services;
    }

    public static IServiceCollection ConfigureCors(this IServiceCollection services)
    {
        services.AddCors(o =>
        {
            o.AddPolicy(
                "AllowFrontend",
                policy =>
                {
                    policy
                        .WithOrigins(
                            "https://localhost:4200", // Angular dev
                            "https://localhost", // Capacitor webview HTTPS
                            "capacitor://localhost" // Capacitor app
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                }
            );
            o.AddPolicy(
                "AllowAll",
                builder =>
                {
                    builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
                }
            );
            o.AddPolicy(
                "AngularLocal",
                builder =>
                {
                    builder
                        .WithOrigins("http://localhost:4200", "https://localhost:4200")
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                }
            );
        });
        return services;
    }
}
