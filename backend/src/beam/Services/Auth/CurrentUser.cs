using System.Security.Claims;
using Beam.Abstractions.Services.Auth;

namespace Beam.Services.Auth;

public record CurrentUser(string Id, string Fullname, string Email, string Role);

internal class CurrentUserProvider : ICurrentUserProvider
{
    private readonly IHttpContextAccessor _context;

    public CurrentUserProvider(IHttpContextAccessor context)
    {
        _context = context;
    }

    public CurrentUser GetCurrentUser()
    {
        var user = _context.HttpContext!.User;

        var id = user.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var email = user.FindFirstValue(ClaimTypes.Email)!;
        var fullname = user.FindFirstValue(ClaimTypes.Name)!;
        var role = user.FindFirstValue(ClaimTypes.Role)!;

        return new CurrentUser(id, fullname, email, role);
    }
}
