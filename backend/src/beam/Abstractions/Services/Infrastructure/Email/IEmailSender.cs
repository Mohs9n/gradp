using Beam.Services.Infrastructure.Email;

namespace Beam.Abstractions.Services.Infrastructure.Email;

internal interface IEmailSender
{
    public Task SendAsync(EmailMessage message);
}
