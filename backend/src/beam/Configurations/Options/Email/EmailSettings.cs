namespace Beam.Configurations.Options.Email;

public class EmailSettings
{
    public const string Section = "EmailSettings";

    public bool EnableEmailServices { get; init; }

    public string DefaultFromEmail { get; init; } = null!;

    public string DefaultFromName { get; init; } = null!;

    public SmtpSettings SmtpSettings { get; init; } = null!;

    public int ProcessingInterval { get; init; }

    public int ProcessingBatchSize { get; init; }
}

public class SmtpSettings
{
    public string Server { get; init; } = null!;
    public int Port { get; init; }
    public string Username { get; init; } = null!;
    public string Password { get; init; } = null!;
}
