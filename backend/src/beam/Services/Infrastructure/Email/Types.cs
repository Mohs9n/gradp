using FluentValidation;

namespace Beam.Services.Infrastructure.Email;

public record EmailMessage(string To, string Subject, string Body);

public enum EmailType
{
    Confirmation,
    Reminder,
    Notification,
}

internal abstract record EmailRequest(EmailType Type);
internal record ConfirmationEmailRequest(string Email, string Name, string OTPCode) 
    : EmailRequest(EmailType.Confirmation);
internal record ReminderEmailRequest(string Email, string PatientName, string DoctorName, DateTime AppointmentTime, string AppointmentType) 
    : EmailRequest(EmailType.Reminder);

internal record AppointmentBookedEmailRequest(string Email, string PatientName, string DoctorName, DateTime AppointmentTime, string AppointmentType)
    : EmailRequest(EmailType.Notification);

internal record AppointmentBookedDoctorEmailRequest(string Email, string DoctorName, string PatientName, DateTime AppointmentTime, string AppointmentType)
    : EmailRequest(EmailType.Notification);

internal class EmailRequestValidator : AbstractValidator<EmailRequest>
{
    public EmailRequestValidator()
    {
        RuleFor(x => x.Type).IsInEnum();
    }

    class ConfirmationRequestValidator : AbstractValidator<ConfirmationEmailRequest>
    {
        public ConfirmationRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.OTPCode).NotEmpty();
        }
    }

    class AppointmentReminderRequestValidator : AbstractValidator<ReminderEmailRequest>
    {
        public AppointmentReminderRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.PatientName).NotEmpty();
            RuleFor(x => x.DoctorName).NotEmpty();
            RuleFor(x => x.AppointmentTime).NotEmpty();
            RuleFor(x => x.AppointmentType).NotEmpty();
        }
    }
}
