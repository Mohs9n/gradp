namespace Beam.Configurations.Options;

internal class CloudinarySettings
{
    public const string Section = "CloudinarySettings";
    public required string CloudName { get; set; }
    public required string Key { get; set; }
    public required string Secret { get; set; }
}
