using Beam.Abstractions.Services.Infrastructure.Email;
using FluentEmail.Core;

namespace Beam.Services.Infrastructure.Email;

internal class SmtpEmailSender(IFluentEmail fluentEmail) : IEmailSender
{
    public Task SendAsync(EmailMessage message)
    {
        return fluentEmail
            .To(message.To)
            .Subject(message.Subject)
            .Body(message.Body, true)
            .SendAsync();
    }
}
