using Beam.Abstractions.Services.Infrastructure.Email;
using Beam.Services.Infrastructure.Email.Models;

namespace Beam.Services.Infrastructure.Email;

internal class EmailTemplateEngine
{
    private readonly IRazorTemplateRenderer _templateRenderer;

    public EmailTemplateEngine(IRazorTemplateRenderer templateRenderer)
    {
        _templateRenderer = templateRenderer;
    }

    public async Task<EmailMessage> GenerateEmailAsync(EmailRequest request)
    {
        EmailMessage message = await GetTemplateForTypeAsync(request);
        return message;
    }

    private async Task<EmailMessage> GetTemplateForTypeAsync(EmailRequest request)
    {
        return request switch
        {
            ConfirmationEmailRequest confirmation => await GetConfirmationBodyAsync(confirmation!),
            ReminderEmailRequest reminder => await GetReminderBodyAsync(reminder!),
            AppointmentBookedEmailRequest appointmentBooked => await GetAppointmentBookedBodyAsync(appointmentBooked!),
            AppointmentBookedDoctorEmailRequest appointmentBookedDoctor => await GetAppointmentBookedDoctorBodyAsync(appointmentBookedDoctor!),
            _ => throw new ArgumentException("Invalid email type"),
        };
    }

    private async Task<EmailMessage> GetConfirmationBodyAsync(ConfirmationEmailRequest request)
    {
        var model = new EmailConfirmationTemplateModel
        {
            ToEmail = request.Email,
            Name = request.Name,
            OTPCode = request.OTPCode
        };

        string body = await _templateRenderer.RenderTemplateAsync("EmailConfirmation", model);

        return new EmailMessage(
            request.Email,
            model.Subject,
            body
        );
    }

    private async Task<EmailMessage> GetReminderBodyAsync(ReminderEmailRequest request)
    {
        var model = new AppointmentReminderTemplateModel
        {
            ToEmail = request.Email,
            PatientName = request.PatientName,
            DoctorName = request.DoctorName,
            AppointmentTime = request.AppointmentTime,
            AppointmentType = request.AppointmentType
        };

        string body = await _templateRenderer.RenderTemplateAsync("AppointmentReminder", model);

        return new EmailMessage(
            request.Email,
            model.Subject,
            body
        );
    }
    private async Task<EmailMessage> GetAppointmentBookedBodyAsync(AppointmentBookedEmailRequest request)
    {
        var model = new AppointmentBookedTemplateModel
        {
            ToEmail = request.Email,
            PatientName = request.PatientName,
            DoctorName = request.DoctorName,
            AppointmentTime = request.AppointmentTime,
            AppointmentType = request.AppointmentType
        };

        string body = await _templateRenderer.RenderTemplateAsync("AppointmentBooked", model);

        return new EmailMessage(
            request.Email,
            model.Subject,
            body
        );
    }

    private async Task<EmailMessage> GetAppointmentBookedDoctorBodyAsync(AppointmentBookedDoctorEmailRequest request)
    {
        var model = new AppointmentBookedDoctorTemplateModel
        {
            ToEmail = request.Email,
            PatientName = request.PatientName,
            DoctorName = request.DoctorName,
            AppointmentTime = request.AppointmentTime,
            AppointmentType = request.AppointmentType
        };

        string body = await _templateRenderer.RenderTemplateAsync("AppointmentBookedDoctor", model);

        return new EmailMessage(
            request.Email,
            model.Subject,
            body
        );
    }
}
