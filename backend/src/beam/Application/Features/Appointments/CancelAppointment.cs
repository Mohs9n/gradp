using System.Security.Claims;
using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Services.Application;
using Beam.Application.Features.Appointments.Shared;
using Beam.Configurations.Extensions;
using Beam.Entities.Appointments;
using Beam.Entities.Users;
using FluentValidation;
using Microsoft.AspNetCore.Identity;

namespace Beam.Application.Features.Appointments;

internal record CancelAppointmentDto(
    string? CancellationReason
);

internal class CancelAppointmentEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Appointments;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPost($"{Group}/{{id:int}}/cancel", CancelAppointment)
            .WithName(nameof(CancelAppointment))
            .WithOpenApi(o =>
            {
                o.Summary = "Cancel an appointment";
                return o;
            })
            .WithTags(Group)
            .RequireCustomAuthorization();
    }

    public async Task<IResult> CancelAppointment(
        int id,
        CancelAppointmentDto request,
        ClaimsPrincipal claimsPrincipal,
        UserManager<User> userManager,
        IAppointmentRepository appointmentRepository,
        CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(claimsPrincipal);
        if (userId == null)
            return TypedResults.Unauthorized();

        // Get the appointment
        var appointment = await appointmentRepository.GetByIdAsync(id, cancellationToken: cancellationToken);

        if (appointment == null)
            return AppointmentErrors.AppointmentNotFound();

        // Check if the user is involved in this appointment
        bool isUserInvolved = await appointmentRepository.UserInvolvedInAppointmentAsync(id, userId, cancellationToken);
        if (!isUserInvolved)
            return AppointmentErrors.UserNotInvolvedInAppointment();

        // Check if appointment is already cancelled or completed
        if (appointment.Status == AppointmentStatus.Cancelled)
            return AppointmentErrors.AppointmentAlreadyCancelled();

        if (appointment.Status == AppointmentStatus.Completed)
            return AppointmentErrors.AppointmentAlreadyCompleted();

        // Check if appointment is in the past
        if (appointment.AppointmentDateTime < DateTime.Now)
            return AppointmentErrors.AppointmentInPast();

        // Update the status
        appointment.Status = AppointmentStatus.Cancelled;
        
        // Store cancellation reason in PatientNotes if provided
        if (!string.IsNullOrEmpty(request.CancellationReason))
        {
            // Add cancellation reason to notes, preserving any existing notes
            var existingNotes = appointment.PatientNotes ?? string.Empty;
            if (existingNotes.Length > 0) existingNotes += "\n\n";
            appointment.PatientNotes = existingNotes + $"[Cancellation Reason] {request.CancellationReason}";
        }

        await appointmentRepository.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(new { 
            appointment.Id, 
            Status = appointment.Status.ToString(),
            Message = "Appointment cancelled successfully"
        });
    }
}

internal class CancelAppointmentValidator : AbstractValidator<CancelAppointmentDto>
{
    public CancelAppointmentValidator()
    {
        RuleFor(x => x.CancellationReason)
            .MaximumLength(500);
    }
}
