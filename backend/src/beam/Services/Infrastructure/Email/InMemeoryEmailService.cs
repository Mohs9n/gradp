using System.Collections.Concurrent;
using Beam.Abstractions.Services.Infrastructure.Email;
using FluentValidation;

namespace Beam.Services.Infrastructure.Email;

internal class InMemoryEmailService : IEmailService
{
    private readonly ConcurrentQueue<EmailMessage> _emailQueue =
        new ConcurrentQueue<EmailMessage>();
    private readonly ILogger<InMemoryEmailService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly EmailTemplateEngine _templateEngine;

    public InMemoryEmailService(
        ILogger<InMemoryEmailService> logger,
        IServiceProvider serviceProvider,
        EmailTemplateEngine templateEngine
    )
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _templateEngine = templateEngine;
    }

    public Task QueueEmailAsync(EmailMessage message)
    {
        _emailQueue.Enqueue(message);
        return Task.CompletedTask;
    }

    public async Task QueueEmailAsync(EmailRequest request)
    {
        using var scope = _serviceProvider.CreateScope();
        var validator = scope.ServiceProvider.GetRequiredService<IValidator<EmailRequest>>();
        validator.ValidateAndThrow(request);

        var email = await _templateEngine.GenerateEmailAsync(request);
        _emailQueue.Enqueue(email);

        return;
    }

    public async Task SendEmailAsync(EmailMessage message)
    {
        using var scope = _serviceProvider.CreateScope();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

        try
        {
            await emailSender.SendAsync(message);
            _logger.LogInformation($"Email sent to {message.To} with subject: {message.Subject}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to send email to {message.To}");
            throw;
        }
    }

    public Task<EmailMessage?> DequeueEmailAsync()
    {
        var res = _emailQueue.TryDequeue(out var email);

        return Task.FromResult(email);
    }
}
