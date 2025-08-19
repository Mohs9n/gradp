using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Services.Application;
using Beam.Abstractions.Services.Auth;
using Beam.Application.Features.Users.Shared.Errors;
using Beam.Configurations.Extensions;
using Beam.Data.Persistance;
using Beam.Entities.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Beam.Application.Features.Predictions;

public class GetSymptomPredectionDetails : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Predictions;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/symptoms/{{predictionId}}", SymptomPredictionDetails)
            .WithName(nameof(SymptomPredictionDetails))
            .WithTags(Group)
            .RequireCustomAuthorization()
            .Produces(StatusCodes.Status404NotFound);
    }
    
    private async Task<IResult> SymptomPredictionDetails(
        int predictionId,
        AppDbContext dbContext,
        ICurrentUserProvider currentUser,
        UserManager<User> userManager,
        IPatientRepository patientRepository,
        CancellationToken cancellationToken
    )
    {
        
        var currentUserId = currentUser.GetCurrentUser().Id;

        var user = await userManager.FindByIdAsync(currentUserId);
        if (user == null)
            return UserErrors.UserNotFound();


        
        var prediction = await dbContext.SymptomPredictions
            .FirstOrDefaultAsync(p => p.Id == predictionId, cancellationToken);

        if (prediction == null)
            return TypedResults.NotFound();
        
        var patientId = prediction.PatientId;
        
        if (user is Doctor doctor)
        {
            if (!await patientRepository.DoctorHasAccessToPatient(doctor.Id, patientId, cancellationToken))
                return UserErrors.Unauthorized();
        }
        else if (user is not Patient patient || patient.Id != patientId)
        {
            return UserErrors.Unauthorized();
        }

        return Results.Ok(prediction);
    }
}
