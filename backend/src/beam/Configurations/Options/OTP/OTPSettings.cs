namespace Beam.Configurations.Options.OTP;

internal class OTPSettings
{
    public const string Section = "OTPSettings";

    public int CodeLength { get; set; }
    public int ExpirationTimeInMinutes { get; set; }
}
