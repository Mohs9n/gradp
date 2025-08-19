using Beam.Abstractions.Services.Application;
using Beam.Data.Persistance;
using Beam.Entities.Appointments;
using Microsoft.EntityFrameworkCore;

namespace Beam.Services.Application.Appointments;

internal class AppointmentRepository : IAppointmentRepository
{
    private readonly AppDbContext _dbContext;

    public AppointmentRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Appointment?> GetByIdAsync(int id, bool includeRelated = false, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Appointments.AsQueryable();

        if (includeRelated)
        {
            query = query
                .Include(a => a.Patient)
                .Include(a => a.Doctor);
        }

        return await query.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<List<Appointment>> GetUserAppointmentsAsync(string userId, DateTime? startDate, DateTime? endDate, AppointmentStatus? status, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.PatientId == userId || a.DoctorId == userId);

        // Apply date filters if provided
        if (startDate.HasValue)
        {
            query = query.Where(a => a.AppointmentDateTime >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(a => a.AppointmentDateTime <= endDate.Value);
        }

        // Apply status filter if provided
        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        // Get the appointments ordered by date
        return await query
            .OrderBy(a => a.AppointmentDateTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsTimeSlotAvailableAsync(string doctorId, DateTime appointmentDateTime, CancellationToken cancellationToken = default)
    {
        return !await _dbContext.Appointments
            .AnyAsync(a => a.DoctorId == doctorId &&
                    a.AppointmentDateTime == appointmentDateTime &&
                    a.Status != AppointmentStatus.Cancelled,
                    cancellationToken);
    }

    /// <summary>
    /// Gets appointments that need reminders sent based on their scheduled time
    /// </summary>
    public async Task<List<Appointment>> GetAppointmentsForReminderAsync(DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.AppointmentDateTime >= startTime &&
                   a.AppointmentDateTime <= endTime &&
                   a.Status != AppointmentStatus.Cancelled &&
                   !a.ReminderSent)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<DateTime>> GetAvailableSlotsAsync(string doctorId, DateTime date, CancellationToken cancellationToken = default)
    {
        // Find the doctor
        var doctor = await _dbContext.Doctors
            .FirstOrDefaultAsync(d => d.Id == doctorId, cancellationToken);

        if (doctor == null)
            return [];

        // Normalize date to beginning of day
        var requestDate = date.Date;

        // Get the doctor's schedule for the day
        var workStart = new DateTime(requestDate.Year, requestDate.Month, requestDate.Day,
            doctor.WorkStart.Hours, doctor.WorkStart.Minutes, 0);

        var workEnd = new DateTime(requestDate.Year, requestDate.Month, requestDate.Day,
            doctor.WorkEnd.Hours, doctor.WorkEnd.Minutes, 0);

        // Get existing appointments for this doctor on this date
        var existingAppointments = await _dbContext.Appointments
            .Where(a => a.DoctorId == doctorId &&
                   a.AppointmentDateTime.Date == requestDate &&
                   a.Status != AppointmentStatus.Cancelled)
            .Select(a => new { a.AppointmentDateTime, a.Duration })
            .ToListAsync(cancellationToken);

        // Calculate available slots (30-minute intervals)
        var availableSlots = new List<DateTime>();
        var slotDuration = TimeSpan.FromMinutes(30);

        // Only calculate slots for today or future dates
        if (requestDate >= DateTime.Today)
        {
            // For today, don't show past time slots
            var startTime = requestDate.Date == DateTime.Today
                ? DateTime.Now.AddMinutes(30).RoundToNextHalfHour()
                : workStart;

            // Adjust if the calculated start time is earlier than work hours
            if (startTime.TimeOfDay < doctor.WorkStart)
            {
                startTime = workStart;
            }

            for (var slotTime = startTime; slotTime.Add(slotDuration) <= workEnd; slotTime = slotTime.Add(slotDuration))
            {
                // Check if the slot is available
                var isAvailable = !existingAppointments.Any(a =>
                    (slotTime >= a.AppointmentDateTime && slotTime < a.AppointmentDateTime.Add(a.Duration)) ||
                    (slotTime.Add(slotDuration) > a.AppointmentDateTime && slotTime.Add(slotDuration) <= a.AppointmentDateTime.Add(a.Duration)));

                if (isAvailable)
                {
                    availableSlots.Add(slotTime);
                }
            }
        }

        return availableSlots;
    }

    public async Task<bool> UserInvolvedInAppointmentAsync(int appointmentId, string userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Appointments
            .AnyAsync(a => a.Id == appointmentId && (a.PatientId == userId || a.DoctorId == userId), cancellationToken);
    }

    public async Task AddAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        await _dbContext.Appointments.AddAsync(appointment, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<Appointment?> GetUpcompingAppointmentByPatientIdAsync(string patientId, CancellationToken cancellationToken = default)
    {
        return _dbContext.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .OrderBy(a => a.AppointmentDateTime)
            .FirstOrDefaultAsync(a => a.PatientId == patientId &&
                                      a.AppointmentDateTime >= DateTime.UtcNow &&
                                      a.Status != AppointmentStatus.Completed && a.Status != AppointmentStatus.Cancelled,
                cancellationToken);
    }
}

internal static class DateTimeExtensions
{
    public static DateTime RoundToNextHalfHour(this DateTime dt)
    {
        var minute = dt.Minute;
        return minute < 30
            ? new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, 30, 0)
            : new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour + 1, 0, 0);
    }
}