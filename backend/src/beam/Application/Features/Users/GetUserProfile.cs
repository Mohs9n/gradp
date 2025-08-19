using System.Security.Claims;
using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Application.Features.Users.Shared.DTOs;
using Beam.Configurations.Extensions;
using Beam.Entities.Users;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace Beam.Application.Features.Users;

internal class GetUserProfileEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Users;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/profile", GetUserProfile)
            .WithName(nameof(GetUserProfile))
            .WithOpenApi(o =>
            {
                o.Summary = "Get current user profile";
                return o;
            })
            .WithTags(Group)
            .Produces<DoctorDto>(StatusCodes.Status200OK)
            .Produces<PatientDto>(StatusCodes.Status200OK)
            .Produces<GenericUserDto>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .RequireCustomAuthorization();
    }

    public async Task<IResult> GetUserProfile(
        ClaimsPrincipal claimsPrincipal,
        UserManager<User> userManager
    )
    {
        var userId = userManager.GetUserId(claimsPrincipal);

        if (userId == null)
            return TypedResults.Unauthorized();

        var user = await userManager.FindByIdAsync(userId);

        if (user == null)
            return TypedResults.NotFound();

        return user switch
        {
            Doctor doctor => TypedResults.Ok(doctor.Adapt<DoctorDto>()),
            Patient patient => TypedResults.Ok(patient.Adapt<PatientDto>()),
            _ => TypedResults.Ok(user.Adapt<GenericUserDto>())
        };
    }


}
