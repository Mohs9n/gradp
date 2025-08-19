using Beam.Entities.Appointments;

namespace Beam.Abstractions.Services.Application;

internal interface IAppointmentRepository
{
    Task<Appointment?> GetByIdAsync(int id, bool includeRelated = false, CancellationToken cancellationToken = default);
    Task<List<Appointment>> GetUserAppointmentsAsync(string userId, DateTime? startDate, DateTime? endDate, AppointmentStatus? status, CancellationToken cancellationToken = default);
    Task<bool> IsTimeSlotAvailableAsync(string doctorId, DateTime appointmentDateTime, CancellationToken cancellationToken = default);
    Task<List<DateTime>> GetAvailableSlotsAsync(string doctorId, DateTime date, CancellationToken cancellationToken = default);
    Task<bool> UserInvolvedInAppointmentAsync(int appointmentId, string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets appointments scheduled between the specified start and end times that haven't had reminders sent yet
    /// </summary>
    /// <param name="startTime">The start of the time window to check</param>
    /// <param name="endTime">The end of the time window to check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A list of appointments that need reminders</returns>
    Task<List<Appointment>> GetAppointmentsForReminderAsync(DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default);
    Task<Appointment?> GetUpcompingAppointmentByPatientIdAsync(string patientId, CancellationToken cancellationToken = default);

    Task AddAsync(Appointment appointment, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}