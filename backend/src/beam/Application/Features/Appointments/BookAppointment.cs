using System.Security.Claims;
using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Application;
using Beam.Application.Features.Appointments.Shared;
using Beam.Application.Features.Users.Shared.DTOs;
using Beam.Configurations.Extensions;
using Beam.Data.Persistance;
using Beam.Entities.Appointments;
using Beam.Entities.Users;
using Beam.Services.Auth.Authorization;
using Beam.Services.Infrastructure.Email;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Beam.Application.Features.Appointments;

internal record BookAppointmentDto(
    string DoctorId,
    DateTime AppointmentDateTime,
    TimeSpan? Duration,
    string? ReasonForVisit,
    string? PatientNotes,
    AppointmentType Type
);

internal class BookAppointmentEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Appointments;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPost($"{Group}/book", BookAppointment)
            .WithName(nameof(BookAppointment))
            .WithOpenApi(o =>
            {
                o.Summary = "Book an appointment with a doctor";
                return o;
            })
            .WithTags(Group)
            .Produces<AppointmentDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .RequireCustomAuthorization(true, AuthRequirements.RequireRole(Roles.Patient));
    }

    public async Task<IResult> BookAppointment(
        BookAppointmentDto request,
        ClaimsPrincipal claimsPrincipal,
        UserManager<User> userManager,
        AppDbContext dbContext,
        IAppointmentRepository appointmentRepository,
        IEmailService emailService,
        ILogger<BookAppointmentEndpoint> logger,
        CancellationToken cancellationToken)
    {
        // Get current user (patient)
        var userId = userManager.GetUserId(claimsPrincipal);
        if (userId == null)
            return TypedResults.Unauthorized();

        // Check if user is a patient
        var patient = await dbContext.Patients
            .FirstOrDefaultAsync(p => p.Id == userId, cancellationToken);

        if (patient == null)
            return TypedResults.Forbid();

        // Check if doctor exists
        var doctor = await dbContext.Doctors
            .FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancellationToken);

        if (doctor == null)
            return AppointmentErrors.DoctorNotFound();

        // Validate appointment time is within doctor's working hours
        var appointmentTime = request.AppointmentDateTime.TimeOfDay;
        if (appointmentTime < doctor.WorkStart || appointmentTime > doctor.WorkEnd)
            return AppointmentErrors.OutsideWorkingHours();

        // Check if doctor is already booked at this time
        bool isTimeSlotAvailable = await appointmentRepository.IsTimeSlotAvailableAsync(
            request.DoctorId,
            request.AppointmentDateTime,
            cancellationToken);

        if (!isTimeSlotAvailable)
            return AppointmentErrors.AppointmentConflict();

        // Create new appointment
        var appointment = new Appointment
        {
            PatientId = userId,
            DoctorId = request.DoctorId,
            AppointmentDateTime = request.AppointmentDateTime,
            Duration = request.Duration ?? TimeSpan.FromMinutes(30),
            ReasonForVisit = request.ReasonForVisit,
            PatientNotes = request.PatientNotes,
            Status = AppointmentStatus.Scheduled,
            Type = request.Type // Set the appointment type (virtual or in-person)
        };

        await appointmentRepository.AddAsync(appointment, cancellationToken);
        await appointmentRepository.SaveChangesAsync(cancellationToken);


        var patientEmailRequest = new AppointmentBookedEmailRequest(
            patient.Email!,
            patient.Fullname,
            doctor.Fullname,
            appointment.AppointmentDateTime,
            appointment.Type.ToString()
        );

        var doctorEmailRequest = new AppointmentBookedDoctorEmailRequest(
            doctor.Email!,
            doctor.Fullname,
            patient.Fullname,
            appointment.AppointmentDateTime,
            appointment.Type.ToString()
        );

        try
        {
            await emailService.QueueEmailAsync(patientEmailRequest);
            await emailService.QueueEmailAsync(doctorEmailRequest);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to queue appointment booked emails");
        }

        return TypedResults.Created($"/api/{Group}/{appointment.Id}",
            AppointmentMapper.MapToDto(appointment, patient.Fullname, doctor.Fullname));
    }
}

internal class BookAppointmentValidator : AbstractValidator<BookAppointmentDto>
{
    public BookAppointmentValidator()
    {
        RuleFor(x => x.DoctorId)
            .NotEmpty();

        RuleFor(x => x.AppointmentDateTime)
            .NotEmpty()
            .GreaterThan(DateTime.Now.AddMinutes(30))
            .WithMessage("Appointment must be scheduled at least 30 minutes in advance");

        // disallow time slots that are not in half housr increments like 10:00, 10:30, 11:00, etc.
        RuleFor(x => x.AppointmentDateTime)
            .Must(dt => dt.Minute % 30 == 0)
            .WithMessage("Appointment time must be in half-hour increments (e.g., 10:00, 10:30)");

        RuleFor(x => x.ReasonForVisit)
            .MaximumLength(500);

        RuleFor(x => x.PatientNotes)
            .MaximumLength(1000);
    }
}
