namespace Beam.Configurations.Options;

internal class ImageKitSettings
{
    public const string Section = "ImageKitSettings";

    public string PublicKey { get; set; } = null!;
    public string PrivateKey { get; set; } = null!;
    public string UrlEndpoint { get; set; } = null!;
}