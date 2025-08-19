using System.Security.Claims;
using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Application;
using Beam.Application.Features.Appointments.Shared;
using Beam.Application.Features.Users.Shared.DTOs;
using Beam.Application.Features.Users.Shared.Errors;
using Beam.Configurations.Extensions;
using Beam.Entities.Appointments;
using Beam.Entities.Users;
using Microsoft.AspNetCore.Identity;

namespace Beam.Application.Features.Appointments;

internal record AppointmentFilterDto(
    DateTime? StartDate,
    DateTime? EndDate,
    AppointmentStatus? Status
);

internal class GetAppointmentsEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Appointments;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}", GetAppointments)
            .WithName(nameof(GetAppointments))
            .WithOpenApi(o =>
            {
                o.Summary = "Get user appointments (patient or doctor)";
                return o;
            })
            .WithTags(Group)
            .Produces<List<AppointmentDto>>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .RequireCustomAuthorization();
    }

    public async Task<IResult> GetAppointments(
        [AsParameters] AppointmentFilterDto filter,
        ClaimsPrincipal claimsPrincipal,
        UserManager<User> userManager,
        IAppointmentRepository appointmentRepository,
        CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(claimsPrincipal);
        if (userId == null)
            return TypedResults.Unauthorized();

        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
            return UserErrors.UserNotFound();

        // Ensure user is either a patient or doctor
        if (!(user is Patient || user is Doctor))
        {
            return TypedResults.Forbid();
        }

        // Get appointments for the user with filters
        var appointments = await appointmentRepository.GetUserAppointmentsAsync(
            userId,
            filter.StartDate,
            filter.EndDate,
            filter.Status,
            cancellationToken);

        // Map to DTOs
        var appointmentDtos = appointments.Select(a => 
            AppointmentMapper.MapToDto(a, a.Patient.Fullname, a.Doctor.Fullname))
            .ToList();

        return TypedResults.Ok(appointmentDtos);
    }
}
