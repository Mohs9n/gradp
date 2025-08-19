using System.Text.Json;
using System.Text.Json.Serialization;
using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Auth;
using Beam.Application.Features.Predictions.Shared;
using Beam.Application.Features.Users.Shared.Errors;
using Beam.Configurations.Extensions;
using Beam.Data.Persistance;
using Beam.Entities.Appointments;
using Beam.Entities.Users;
using Microsoft.AspNetCore.Identity;

namespace Beam.Application.Features.Predictions;

internal class SymptomsHandler : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Predictions;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPost($"{Group}/symptoms", Symptomps)
            .WithName(nameof(Symptomps))
            .WithTags(Group)
            .RequireCustomAuthorization();
    }

    private async Task<IResult> Symptomps(
        FrontendPredictionRequestDto frontendRequest,
        ICurrentUserProvider currentUserProvider,
        UserManager<User> userManager,
        AppDbContext dbContext,
        IHttpClientFactory httpClientFactory,
        CancellationToken cancellationToken
    )
    {
        var userId = currentUserProvider.GetCurrentUser().Id;
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
            return UserErrors.UserNotFound();

        if (user is not Patient patient)
            return UserErrors.Unauthorized();

        var modelServerRequest = PredictionMapperService.MapToModelServerRequest(frontendRequest, patient.DateOfBirth, patient.Gender);

        using var httpClient = httpClientFactory.CreateClient("ModelServerClient");
        httpClient.Timeout = TimeSpan.FromSeconds(30);

        try
        {
        try
        {
            HttpResponseMessage response = await httpClient.PostAsJsonAsync("predict/symptoms", modelServerRequest);

            response.EnsureSuccessStatusCode();

            var predictionResult = await response.Content.ReadFromJsonAsync<SymptomsModelResponse>();
            if (predictionResult == null)
            {
                return TypedResults.Json(new { error = "Error getting predetion" }, statusCode: 500);
            }

            var symptomPrediction = new SymptomPrediction
            {
                PatientId = patient.Id,
                CreatedAt = DateTime.UtcNow,
                UserRequest = frontendRequest,
                ModelResult = predictionResult
            };
            
            dbContext.SymptomPredictions.Add(symptomPrediction);
            await dbContext.SaveChangesAsync(cancellationToken);
            
            return Results.Ok(predictionResult);
        }
        catch (HttpRequestException e)
        {
            return TypedResults.Json(new { error = $"Error calling prediction model: {e.Message}" }, statusCode: 503);
        }
        catch (Exception ex)
        {
            // Log error
            return TypedResults.Json(new { error = $"An unexpected error occurred: {ex.Message}" }, statusCode: 500);
        }
        }
        catch (HttpRequestException ex)
        {
            return TypedResults.Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Service.Mri.Unavailable",
                detail: $"Prediction API is unavailable: {ex.Message}"
            );
        }
        catch (Exception ex)
        {
            return TypedResults.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Service.Mri.Error",
                detail: $"An error occurred while processing the MRI: {ex.Message}"
            );
        }
    }
}

public class SymptomsModelResponse
{
    [JsonPropertyName("probability")]
    public float Probability { get; set; }

    [JsonPropertyName("risk")]
    public string Risk { get; set; } = string.Empty;
}

public class SymptomAnswersDto
{
    [JsonPropertyName("severity")]
    public Severity Severity { get; set; }

    [JsonPropertyName("duration")]
    public Duration Duration { get; set; }

    [JsonPropertyName("progression")]
    public Progression Progression { get; set; }
}



// The main request DTO from the frontend
public class FrontendPredictionRequestDto
{

    [JsonPropertyName("symptoms")]
    public List<SymptomInputDto> Symptoms { get; set; } = [];
}

// Represents a single symptom entry from the frontend, combining parts of TS Symptom
public class SymptomInputDto
{
    [JsonPropertyName("name")] // e.g., "headaches", "weakness". This will be key for mapping.
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("answers")]
    public SymptomAnswersDto Answers { get; set; } = null!;
}


public enum Severity
{
    None = 0,
    Mild = 1,
    Moderate = 2,
    Severe = 3,
}

public enum Duration
{
    None = 0,
    Weeks = 1,
    Months = 2,
    Year = 3,
}

public enum Progression
{
    Stable = 0,
    Worsening = 1,
}
