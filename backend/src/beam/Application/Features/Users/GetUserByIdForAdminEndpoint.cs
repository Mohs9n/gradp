using System.Security.Claims;
using Beam.Abstractions.Endpoints;
using Beam.Configurations.Extensions;
using Beam.Entities.Users;
using Beam.Services.Auth.Authorization;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Beam.Application.Features.Users.Shared.DTOs;

namespace Beam.Application.Features.Users;

internal class GetUserByIdForAdminEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Users;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/admin/user/{{id}}", GetUserById)
            .WithName(nameof(GetUserById))
            .WithOpenApi(o =>
            {
                o.Summary = "Get user profile by ID (Admin only)";
                return o;
            })
            .Produces<DoctorDto>(StatusCodes.Status200OK)
            .Produces<PatientDto>(StatusCodes.Status200OK)
            .Produces<GenericUserDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound)
            .WithTags(Group)
            .RequireCustomAuthorization(true, [AuthRequirements.RequireRole(Roles.Admin)]);
    }

    public async Task<IResult> GetUserById(
        string id,
        ClaimsPrincipal claimsPrincipal,
        UserManager<User> userManager
    )
    {
        var isAdmin = claimsPrincipal.IsInRole(Roles.Admin);
        if (!isAdmin)
        {
            return Results.Unauthorized();
        }
        var user = await userManager.FindByIdAsync(id);
        if (user == null)
        {
            return Results.NotFound();
        }
        return user switch
        {
            Doctor doctor => Results.Ok(doctor.Adapt<DoctorDto>()),
            Patient patient => Results.Ok(patient.Adapt<PatientDto>()),
            _ => Results.Ok(user.Adapt<GenericUserDto>())
        };
    }
}