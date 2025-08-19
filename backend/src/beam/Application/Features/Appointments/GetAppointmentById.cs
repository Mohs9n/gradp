using System.Security.Claims;
using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Application;
using Beam.Application.Features.Appointments.Shared;
using Beam.Application.Features.Users.Shared.DTOs;
using Beam.Configurations.Extensions;
using Beam.Entities.Appointments;
using Beam.Entities.Users;
using Microsoft.AspNetCore.Identity;

namespace Beam.Application.Features.Appointments;

internal record AppointmentPersonDto(string Id, string Name);

internal record AppointmentDetailDto(
    int Id,
    AppointmentPersonDto Patient,
    AppointmentPersonDto Doctor,
    DateTime AppointmentDateTime,
    TimeSpan Duration,
    AppointmentType Type,
    string Status,
    string? ReasonForVisit,
    string? PatientNotes,
    DateTime CreatedAt
);

internal class GetAppointmentByIdEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Appointments;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/{{id:int}}", GetAppointmentById)
            .WithName(nameof(GetAppointmentById))
            .WithOpenApi(o =>
            {
                o.Summary = "Get appointment details by ID";
                return o;
            })
            .WithTags(Group)
            .Produces<AppointmentDetailDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .RequireCustomAuthorization();
    }

    public async Task<IResult> GetAppointmentById(
        int id,
        ClaimsPrincipal claimsPrincipal,
        UserManager<User> userManager,
        IAppointmentRepository appointmentRepository,
        CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(claimsPrincipal);
        if (userId == null)
            return TypedResults.Unauthorized();

        // Get appointment with related entities
        var appointment = await appointmentRepository.GetByIdAsync(id, includeRelated: true, cancellationToken);

        if (appointment == null)
            return AppointmentErrors.AppointmentNotFound();

        // Check if user is related to this appointment
        if (appointment.PatientId != userId && appointment.DoctorId != userId)
        {
            // Only allow access to users involved in the appointment
            return TypedResults.Forbid();
        }

        // Map to detailed DTO
        var appointmentDto = new AppointmentDetailDto(
            Id: appointment.Id,
            Patient: new AppointmentPersonDto(
                Id: appointment.PatientId,
                Name: appointment.Patient.Fullname
            ),
            Doctor: new AppointmentPersonDto(
                Id: appointment.DoctorId,
                Name: appointment.Doctor.Fullname
            ),
            AppointmentDateTime: appointment.AppointmentDateTime,
            Duration: appointment.Duration,
            Type: appointment.Type,
            Status: appointment.Status.ToString(),
            ReasonForVisit: appointment.ReasonForVisit,
            PatientNotes: appointment.PatientNotes,
            CreatedAt: appointment.CreatedAt
        );

        return TypedResults.Ok(appointmentDto);
    }
}
