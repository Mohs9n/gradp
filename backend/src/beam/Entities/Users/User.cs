using Microsoft.AspNetCore.Identity;

namespace Beam.Entities.Users;

public class User : IdentityUser
{
    public string Firstname { get; set; } = null!;
    public string Lastname { get; set; } = null!;
    public string Fullname => $"{Firstname} {Lastname}";
    public string Role { get; init; } = null!;
    public bool IsProfileCompleted { get; set; } = false;
    public Guid? OTPId { get; set; }
    public virtual OTP? OTP { get; set; }
    public List<RefreshToken> RefreshTokens { get; set; } = [];
}
