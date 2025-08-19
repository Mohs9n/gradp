using System.Security.Claims;
using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Application;
using Beam.Application.Features.Appointments.Shared;
using Beam.Configurations.Extensions;
using Beam.Entities.Appointments;
using Beam.Entities.Users;
using FluentValidation;
using Microsoft.AspNetCore.Identity;

namespace Beam.Application.Features.Appointments;

internal record UpdateAppointmentStatusDto(
    AppointmentStatus Status
);

internal class UpdateAppointmentStatusEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Appointments;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPut($"{Group}/{{id:int}}/status", UpdateAppointmentStatus)
            .WithName(nameof(UpdateAppointmentStatus))
            .WithOpenApi(o =>
            {
                o.Summary = "Update appointment status (doctor only)";
                return o;
            })
            .WithTags(Group)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .RequireCustomAuthorization();
    }

    public async Task<IResult> UpdateAppointmentStatus(
        int id,
        UpdateAppointmentStatusDto request,
        ClaimsPrincipal claimsPrincipal,
        UserManager<User> userManager,
        IAppointmentRepository appointmentRepository,
        CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(claimsPrincipal);
        if (userId == null)
            return TypedResults.Unauthorized();

        // Get the appointment with related entities
        var appointment = await appointmentRepository.GetByIdAsync(id, includeRelated: true, cancellationToken);

        if (appointment == null)
            return AppointmentErrors.AppointmentNotFound();

        // Verify that this doctor is associated with this appointment
        if (appointment.DoctorId != userId)
            return TypedResults.Forbid();

        // Prevent invalid status transitions
        if (appointment.Status == AppointmentStatus.Cancelled)
            return AppointmentErrors.AppointmentAlreadyCancelled();

        if (appointment.Status == AppointmentStatus.Completed && request.Status != AppointmentStatus.Cancelled)
            return AppointmentErrors.AppointmentAlreadyCompleted();

        // Update the status
        appointment.Status = request.Status;
        await appointmentRepository.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok();
    }
}

internal class UpdateAppointmentStatusValidator : AbstractValidator<UpdateAppointmentStatusDto>
{
    public UpdateAppointmentStatusValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .NotEqual(AppointmentStatus.Scheduled)
            .WithMessage("Status must be updated to something other than Scheduled");
    }
}