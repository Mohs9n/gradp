using Beam.Abstractions.Services.Application;
using Beam.Abstractions.Services.Infrastructure.Email;
using Beam.Entities.Appointments;
using Beam.Configurations.Options.Email;
using Microsoft.Extensions.Options;

namespace Beam.Services.Infrastructure.Email;

/// <summary>
/// Background service that checks for upcoming appointments and sends reminder emails
/// </summary>
public class AppointmentReminderService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AppointmentReminderService> _logger;
    private readonly TimeSpan _reminderLeadTime = TimeSpan.FromHours(24); // Send reminders 24 hours before appointment
    private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(4);

    public AppointmentReminderService(
        IServiceProvider serviceProvider,
        ILogger<AppointmentReminderService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Appointment reminder service starting");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation("Checking for appointments requiring reminders");
                await CheckAndSendReminders(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing appointment reminders");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }
    }

    private async Task CheckAndSendReminders(CancellationToken stoppingToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var appointmentRepository = scope.ServiceProvider.GetRequiredService<IAppointmentRepository>();
        var notificationService = scope.ServiceProvider.GetRequiredService<IAppointmentNotificationService>();

        var now = DateTime.UtcNow;
        var reminderWindowStart = now + _reminderLeadTime - TimeSpan.FromMinutes(5);
        var reminderWindowEnd = now + _reminderLeadTime + TimeSpan.FromMinutes(5);

        var appointments = await appointmentRepository.GetAppointmentsForReminderAsync(
            reminderWindowStart,
            reminderWindowEnd,
            stoppingToken);

        _logger.LogInformation("Found {Count} appointments requiring reminders", appointments.Count);

        if (appointments.Count > 0)
        {
            foreach (var appointment in appointments)
            {
                try
                {
                    // Skip cancelled appointments
                    if (appointment.Status == AppointmentStatus.Cancelled)
                        continue;

                    // Send the reminder
                    await notificationService.SendAppointmentReminderAsync(appointment, stoppingToken);

                    // Mark as reminded
                    appointment.ReminderSent = true;
                    appointment.ReminderSentAt = DateTime.UtcNow;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending reminder for appointment {AppointmentId}", appointment.Id);
                }
            }

            // Save all changes
            await appointmentRepository.SaveChangesAsync(stoppingToken);
        }
    }
}