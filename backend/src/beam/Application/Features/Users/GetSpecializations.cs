using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Services.Application;

namespace Beam.Application.Features.Users;

internal class GetSpecializationsEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Users;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/doctors/specializations", GetSpecializations)
            .WithName(nameof(GetSpecializations))
            .WithOpenApi(o =>
            {
                o.Summary = "Get list of available doctor specializations";
                return o;
            })
            .WithTags(Group)
            .Produces<List<string>>()
            .AllowAnonymous();
    }

    public async Task<IResult> GetSpecializations(
        IDoctorRepository doctorRepository,
        CancellationToken cancellationToken)
    {
        var specializations = await doctorRepository.GetAvailableSpecializationsAsync(cancellationToken);
        return TypedResults.Ok(specializations);
    }
}