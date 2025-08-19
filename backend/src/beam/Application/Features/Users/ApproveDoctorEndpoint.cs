using System.Security.Claims;
using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Services.Application;
using Beam.Application.Features.Users.Shared.DTOs;
using Beam.Application.Features.Users.Shared.Errors;
using Beam.Configurations.Extensions;
using Beam.Entities.Users;
using Beam.Services.Auth.Authorization;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace Beam.Application.Features.Users;

internal class ApproveDoctorEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Users;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPatch($"{Group}/doctors/{{doctorId}}/toggle-approval", ApproveDoctor)
            .WithName(nameof(ApproveDoctor))
            .WithOpenApi(o =>
            {
                o.Summary = "Approve or reject a doctor registration by ID (Admin only)";
                return o;
            })
            .WithTags(Group)
            .Produces<DoctorDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound)
            .RequireCustomAuthorization(true, [AuthRequirements.RequireRole(Roles.Admin)]);
    }

    public async Task<IResult> ApproveDoctor(
        string doctorId,
        ClaimsPrincipal claimsPrincipal,
        IDoctorRepository doctorRepository,
        CancellationToken cancellationToken
    )
    {
        var doctor = await doctorRepository.GetDoctorByIdAsync(doctorId, cancellationToken);
        if (doctor == null)
        {
            return UserErrors.UserNotFound();
        }

        doctor.IsApproved = !doctor.IsApproved;
        await doctorRepository.SaveChangesAsync(cancellationToken);

        return Results.Ok(doctor.Adapt<DoctorDto>());
    }
}
