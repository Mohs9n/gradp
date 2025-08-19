using Beam.Abstractions.Entities;

namespace Beam.Entities.Users;

public class OTP : Entity<Guid>
{
    public string Code { get; private init; } = null!;
    public OTPType Type { get; private init; }
    public DateTime ExpirationTime { get; private init; }
    public DateTime? ConfirmationTime { get; private set; } = null;

    public OTP(OTPType type, int length, DateTime expirationTime)
    {
        Type = type;
        Code = GenerateCode(length);
        ExpirationTime = expirationTime;
    }

    public OTP() { }

    public void SetConfirmed()
    {
        ConfirmationTime = DateTime.UtcNow;
    }

    private string GenerateCode(int length)
    {
        var random = new Random();
        const string chars = "0123456789";
        return new(
            Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)]).ToArray()
        );
    }
}

public enum OTPType
{
    Email,
}
