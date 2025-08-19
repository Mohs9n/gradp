using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Application;
using Beam.Application.Features.Users.Shared.DTOs;
using Mapster;

namespace Beam.Application.Features.Users;

internal class GetDoctorByIdEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Users;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/doctors/{{id}}", GetDoctorById)
            .WithName(nameof(GetDoctorById))
            .WithOpenApi(o =>
            {
                o.Summary = "Get detailed information about a specific doctor";
                return o;
            })
            .WithTags(Group)
            .Produces<DoctorDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .AllowAnonymous();
    }

    public async Task<IResult> GetDoctorById(
        string id,
        IDoctorRepository doctorRepository,
        CancellationToken cancellationToken)
    {
        var doctor = await doctorRepository.GetDoctorByIdAsync(id, cancellationToken);

        if (doctor == null)
            return TypedResults.NotFound();

        return TypedResults.Ok(doctor.Adapt<DoctorDto>());
    }
}