using Beam.Configurations.Options;
using Imagekit.Models;
using Imagekit.Sdk;
using Microsoft.Extensions.Options;

namespace Beam.Services.Infrastructure;

internal class ImageKitService : IImageKitService
{
    private readonly ImagekitClient _imagekit;

    public ImageKitService(IOptions<ImageKitSettings> options)
    {
        var _options = options.Value;
        _imagekit = new ImagekitClient(
            _options.PublicKey,
            _options.PrivateKey,
            _options.UrlEndpoint
        );
    }

    public AuthParamResponse GetUploadAuthParameters()
    {
        /* var expire = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds().ToString(); */
        return _imagekit.GetAuthenticationParameters();
    }
}
