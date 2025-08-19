using Beam.Entities.Appointments;

namespace Beam.Abstractions.Services.Infrastructure.Email;

/// <summary>
/// Interface for managing appointment notifications
/// </summary>
internal interface IAppointmentNotificationService
{
    /// <summary>
    /// Sends a reminder for an upcoming appointment
    /// </summary>
    /// <param name="appointment">The appointment to send a reminder for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task SendAppointmentReminderAsync(Appointment appointment, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a notification when appointment status changes
    /// </summary>
    /// <param name="appointment">The appointment with updated status</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task SendAppointmentStatusChangeAsync(Appointment appointment, CancellationToken cancellationToken = default);
}