namespace Beam.Services.Infrastructure.Email.Models;

/// <summary>
/// Base class for all email template models
/// </summary>
public abstract class BaseEmailTemplateModel
{
    public string ToEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
}

/// <summary>
/// Model for email confirmation templates
/// </summary>
public class EmailConfirmationTemplateModel : BaseEmailTemplateModel
{
    public EmailConfirmationTemplateModel()
    {
        Subject = "Email Confirmation Code";
    }

    public string Name { get; set; } = string.Empty;
    public string OTPCode { get; set; } = string.Empty;
}

/// <summary>
/// Model for appointment reminder templates
/// </summary>
public class AppointmentReminderTemplateModel : BaseEmailTemplateModel
{
    public AppointmentReminderTemplateModel()
    {
        Subject = "Upcoming Appointment Reminder";
    }

    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public DateTime AppointmentTime { get; set; }
    public string AppointmentType { get; set; } = string.Empty;
}

public class AppointmentBookedTemplateModel : BaseEmailTemplateModel
{
    public AppointmentBookedTemplateModel()
    {
        Subject = "Appointment Booked Confirmation";
    }

    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public DateTime AppointmentTime { get; set; }
    public string AppointmentType { get; set; } = string.Empty;
}

public class AppointmentBookedDoctorTemplateModel : BaseEmailTemplateModel
{
    public AppointmentBookedDoctorTemplateModel()
    {
        Subject = "New Appointment Booked";
    }

    public string DoctorName { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public DateTime AppointmentTime { get; set; }
    public string AppointmentType { get; set; } = string.Empty;
}