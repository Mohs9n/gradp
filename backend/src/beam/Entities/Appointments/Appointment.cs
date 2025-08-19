using Beam.Entities.Users;

namespace Beam.Entities.Appointments;

internal class Appointment
{
    public int Id { get; set; }
    public string PatientId { get; set; } = null!;
    public string DoctorId { get; set; } = null!;
    public DateTime AppointmentDateTime { get; set; }
    public TimeSpan Duration { get; set; } = TimeSpan.FromMinutes(30); // Default 30 min
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    public string? ReasonForVisit { get; set; }
    public string? PatientNotes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Appointment type (virtual visits, in-person, etc.)
    public AppointmentType Type { get; set; } = AppointmentType.InPerson;

    // Notification tracking
    public bool ReminderSent { get; set; } = false;
    public DateTime? ReminderSentAt { get; set; }

    // Navigation properties
    public Patient Patient { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;
}

internal enum AppointmentStatus
{
    Scheduled,
    Confirmed,
    InProgress,
    Completed,
    Cancelled,
    NoShow
}

internal enum AppointmentType
{
    InPerson,
    Virtual
}
