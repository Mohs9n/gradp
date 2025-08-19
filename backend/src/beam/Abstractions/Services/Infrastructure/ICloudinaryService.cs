using System;

namespace Beam.Abstractions.Services.Infrastructure;

internal interface ICloudinaryService
{
    public CloudinarySignedUploadParams GetSignedUploadParams(string? folder);
}

internal class CloudinarySignedUploadParams
{
    public required string ApiKey { get; set; }
    public long Timestamp { get; set; }
    public required string signature { get; set; }
    public required string CloudName { get; set; }
}
