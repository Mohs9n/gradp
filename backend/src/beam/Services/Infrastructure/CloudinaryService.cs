using Beam.Abstractions.Services.Infrastructure;
using Beam.Configurations.Options;
using CloudinaryDotNet;
using Microsoft.Extensions.Options;

namespace Beam.Services.Infrastructure;

internal class CloudinaryService : ICloudinaryService
{
    private readonly Cloudinary _cloudinaryClient;
    private CloudinarySettings _options;
    public CloudinaryService(IOptions<CloudinarySettings> options)
    {
        _options = options.Value;
        _cloudinaryClient = new Cloudinary(new Account()
        {
            Cloud = _options.CloudName,
            ApiKey = _options.Key,
            ApiSecret = _options.Secret,
        });
    }

    public CloudinarySignedUploadParams GetSignedUploadParams(string? folder)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var parameters = new Dictionary<string, object>
        {
            { "folder", folder ?? string.Empty},
            // { "public_id", _options.CloudName},
            { "timestamp", timestamp },
        };
        var signiture = _cloudinaryClient.Api.SignParameters(parameters);

        return new CloudinarySignedUploadParams
        {
            ApiKey = _options.Key,
            CloudName = _options.CloudName,
            Timestamp = timestamp,
            signature = signiture,
        };
    }
}