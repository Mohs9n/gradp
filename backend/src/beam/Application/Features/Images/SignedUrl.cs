using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Services.Infrastructure;
using Imagekit.Models;
using Microsoft.AspNetCore.Mvc;

namespace Beam.Application.Features.Users;

internal class SignedUrlEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Images;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/signed-params", GetPresignedUrl)
            .WithName(nameof(GetPresignedUrl))
            .Produces<AuthParamResponse>()
            .WithTags(Group);
    }

    internal IResult GetPresignedUrl([FromQuery]string? folder, ICloudinaryService cloudinaryService)
    {
        var uploadParams = cloudinaryService.GetSignedUploadParams(folder);
        return TypedResults.Ok(uploadParams);
    }
}

