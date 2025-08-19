using System.Text.Json;
using System.Text.Json.Serialization;
using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Auth;
using Beam.Configurations.Extensions;
using Beam.Data.Persistance;
using Beam.Entities.Appointments;
using Microsoft.AspNetCore.Mvc;

namespace Beam.Application.Features.Predictions;

internal class MRIHandler : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Predictions;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPost($"{Group}/mri", MRI)
            .WithName(nameof(MRI))
            .WithTags(Group)
            .DisableAntiforgery()
            .RequireCustomAuthorization()
            .Produces<MRIPredictionResult>()
            .Produces<ErrorResponse>(StatusCodes.Status503ServiceUnavailable);
    }

    private async Task<IResult> MRI(
        [FromForm] string scanUrl,
        IHttpClientFactory httpClientFactory,
        AppDbContext dbContext,
        ICurrentUserProvider currentUserProvider,
        CancellationToken cancellationToken
    )
    {
        using var httpClient = httpClientFactory.CreateClient("ModelServerClient");
        httpClient.Timeout = TimeSpan.FromSeconds(30);

        try
        {
            var response = await httpClient.GetAsync(
                "/predict/image?image_url=" + scanUrl,
                cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync(
                    cancellationToken
                );
                var predictionResponse = JsonSerializer.Deserialize<MRIPredictionResult>(responseContent);
                if (predictionResponse == null)
                {
                    var error = new ErrorResponse("Service:MRI:Error", "Failed to deserialize prediction response");
                    return TypedResults.Json(
                        error,
                        statusCode: StatusCodes.Status500InternalServerError
                    );
                }

                var currentUser = currentUserProvider.GetCurrentUser();
                
                // Save the prediction result to the database
                var mriScan = new MRIScan
                {
                    PatientId = currentUser.Id,
                    ScanPictureUrl = scanUrl,
                    ModelResult = predictionResponse,
                    ScanTime = DateTime.UtcNow
                };
                dbContext.MRIScans.Add(mriScan);
                await dbContext.SaveChangesAsync(cancellationToken);

                return TypedResults.Ok(predictionResponse);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync(
                    cancellationToken
                );
                var jsonObject = JsonSerializer.Deserialize<JsonElement>(errorContent);

                var errorDict = new Dictionary<string, object?>
                        {
                            { "errorDetails", jsonObject },
                        };
                var error = new ErrorResponse("Service:MRI:Error", "An error was returned by the prediction API", errorDict);
                return TypedResults.Json(
                    error,
                    statusCode: (int)response.StatusCode
                );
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


// internal class PredictionResponse
// {
//     [JsonPropertyName("presence_prediction")]
//     public PredictionResult Presence { get; set; } = null!;

//     [JsonPropertyName("class_prediction")]
//     public PredictionResult? Class { get; set; }
// }

// internal class PredictionResult
// {
//     [JsonPropertyName("prediction")]
//     public string Prediction { get; set; } = string.Empty;

//     [JsonPropertyName("confidence")]
//     public float Confidence { get; set; }
// }
