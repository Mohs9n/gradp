using Beam.Services.Auth;

namespace Beam.Abstractions.Services.Auth;

public interface ICurrentUserProvider
{
    CurrentUser GetCurrentUser();
}
