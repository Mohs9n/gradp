using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Application;
using Beam.Abstractions.Services.Auth;
using Beam.Application.Features.Users.Shared.Errors;
using Beam.Configurations.Extensions;
using Beam.Data.Persistance;
using Beam.Entities.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;

namespace Beam.Application.Features.Predictions;

public class GetPatientSymptomHistory : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Predictions;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/patient/{{patientId}}/symptoms", PatientSymptomHistory)
            .WithName(nameof(PatientSymptomHistory))
            .WithTags(Group)
            .RequireCustomAuthorization()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }
    
    private async Task<IResult> PatientSymptomHistory(
        string patientId,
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

        if (user is Doctor doctor)
        {
            if (!await patientRepository.DoctorHasAccessToPatient(doctor.Id, patientId, cancellationToken))
                return UserErrors.Unauthorized();
        }
        else if (user is not Patient patient || patient.Id != patientId)
        {
            return UserErrors.Unauthorized();
        }

        
        var symptoms = await dbContext.SymptomPredictions
            .Where(symptom => symptom.PatientId == patientId)
            .Select(symptom => new
            {
                symptom.Id,
                symptom.PatientId,
                symptom.CreatedAt,
                symptom.ModelResult
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return TypedResults.Json(symptoms);
    }
}
