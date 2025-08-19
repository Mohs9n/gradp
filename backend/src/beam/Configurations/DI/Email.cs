using Beam.Abstractions.Services.Infrastructure.Email;
using Beam.Configurations.Options.Email;
using Beam.Services.Infrastructure.Email;
using FluentEmail.MailKitSmtp;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Beam.Configurations.DI;

public static class EmailConfiguration
{
    public static IServiceCollection AddEmail(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        EmailSettings emailSettings = new();
        configuration.Bind(EmailSettings.Section, emailSettings);

        if (!emailSettings.EnableEmailServices)
        {
            return services;
        }

        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.Section));

        services
            .AddFluentEmail(emailSettings.DefaultFromEmail, emailSettings.DefaultFromName)
            .AddMailKitSender(
                new SmtpClientOptions
                {
                    Server = emailSettings.SmtpSettings.Server,
                    Port = emailSettings.SmtpSettings.Port,
                    User = emailSettings.SmtpSettings.Username,
                    Password = emailSettings.SmtpSettings.Password,
                    RequiresAuthentication = true,
                    UseSsl = false,
                }
            );

        // Register our template services
        services.AddSingleton<IRazorTemplateRenderer, RazorTemplateRenderer>();
        services.AddSingleton<EmailTemplateEngine>();

        services.AddSingleton<IEmailService, InMemoryEmailService>();
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddHostedService<EmailProcessingService>();

        // Add appointment notification services
        services.AddScoped<IAppointmentNotificationService, AppointmentNotificationService>();
        services.AddHostedService<AppointmentReminderService>();

        services.AddOptions<EmailSettings>()
            .BindConfiguration("Email")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
}
