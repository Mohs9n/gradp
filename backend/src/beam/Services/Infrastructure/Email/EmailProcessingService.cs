using Beam.Configurations.Options.Email;
using Microsoft.Extensions.Options;

namespace Beam.Services.Infrastructure.Email;

public class EmailProcessingService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<EmailProcessingService> _logger;
    private readonly int _batchSize;
    private readonly TimeSpan _delay; // Wait seconds between batches
    private readonly IOptions<EmailSettings> _options;

    public EmailProcessingService(
        IServiceProvider serviceProvider,
        ILogger<EmailProcessingService> logger,
        IOptions<EmailSettings> options
    )
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _options = options;

        _batchSize = _options.Value.ProcessingBatchSize;
        _delay = TimeSpan.FromSeconds(_options.Value.ProcessingInterval);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                int processedCount = 0;

                for (int i = 0; i < _batchSize; i++)
                {
                    var email = await emailService.DequeueEmailAsync();
                    if (email == null)
                        break; // No more emails in the queue

                    try
                    {
                        await emailService.SendEmailAsync(email);
                        processedCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error sending email to {Recipient}", email.To);
                    }
                }

                if (processedCount > 0)
                {
                    _logger.LogInformation("Processed {Count} emails", processedCount);
                }
                else
                {
                    await Task.Delay(_delay, stoppingToken); // Wait before checking for new emails
                }
            }
        }
    }
}
