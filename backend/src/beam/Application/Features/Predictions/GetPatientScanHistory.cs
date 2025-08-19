using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Configurations.Extensions;
using Beam.Data.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Beam.Application.Features.Predictions;

public class GetPatientScanHistory : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Predictions;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/patient/{{patientId}}/scans", PatientScanHistory)
            .WithName(nameof(PatientScanHistory))
            .WithTags(Group)
            .RequireCustomAuthorization()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }

    private async Task<IResult> PatientScanHistory(
        string patientId,
        AppDbContext dbContext,
        CancellationToken cancellationToken
    )
    {
        var scans = await dbContext.MRIScans
            .Where(scan => scan.PatientId == patientId)
            .ToListAsync(cancellationToken);

        return TypedResults.Json(scans);
    }
}
