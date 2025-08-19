using Beam.Services.Infrastructure.Email;

internal interface IEmailService
{
    public Task QueueEmailAsync(EmailMessage message);
    public Task QueueEmailAsync(EmailRequest request);
    public Task SendEmailAsync(EmailMessage message);
    public Task<EmailMessage?> DequeueEmailAsync();
}
