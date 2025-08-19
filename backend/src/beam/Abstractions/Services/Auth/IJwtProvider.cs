using System.Security.Claims;
using Beam.Entities.Users;

namespace Beam.Abstractions.Services.Auth;

public interface IJwtProvider
{
    public (string, DateTime) GenerateTokenAsync(User user);
    public RefreshToken GenerateRefreshToken();
    public ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
}
