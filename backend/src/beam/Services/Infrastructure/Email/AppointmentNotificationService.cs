using Beam.Abstractions.Services.Infrastructure.Email;
using Beam.Entities.Appointments;
using Beam.Entities.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Beam.Services.Infrastructure.Email;

internal class AppointmentNotificationService : IAppointmentNotificationService
{
    private readonly IEmailService _emailService;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<AppointmentNotificationService> _logger;

    public AppointmentNotificationService(
        IEmailService emailService,
        UserManager<User> userManager,
        ILogger<AppointmentNotificationService> logger)
    {
        _emailService = emailService;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task SendAppointmentReminderAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        try
        {
            // Load related entities if they're not already loaded
            if (appointment.Patient == null)
            {
                var patient = await _userManager.Users
                    .OfType<Patient>()
                    .FirstOrDefaultAsync(p => p.Id == appointment.PatientId, cancellationToken);

                if (patient == null)
                {
                    _logger.LogWarning("Patient {PatientId} not found for appointment {AppointmentId}",
                        appointment.PatientId, appointment.Id);
                    return;
                }

                appointment.Patient = patient;
            }

            if (appointment.Doctor == null)
            {
                var doctor = await _userManager.Users
                    .OfType<Doctor>()
                    .FirstOrDefaultAsync(d => d.Id == appointment.DoctorId, cancellationToken);

                if (doctor == null)
                {
                    _logger.LogWarning("Doctor {DoctorId} not found for appointment {AppointmentId}",
                        appointment.DoctorId, appointment.Id);
                    return;
                }

                appointment.Doctor = doctor;
            }

            // Create the email request
            var reminderRequest = new ReminderEmailRequest(
                appointment.Patient.Email!,
                appointment.Patient.Fullname,
                appointment.Doctor.Fullname,
                appointment.AppointmentDateTime,
                appointment.Type.ToString()
            );

            await _emailService.QueueEmailAsync(reminderRequest);
            _logger.LogInformation("Reminder email queued for appointment {AppointmentId}", appointment.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending appointment reminder for appointment {AppointmentId}", appointment.Id);
        }
    }

    public async Task SendAppointmentStatusChangeAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        // Not implemented yet - reserved for future enhancements
        await Task.CompletedTask;
    }
}