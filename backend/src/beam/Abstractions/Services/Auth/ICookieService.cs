namespace Beam.Abstractions.Services.Auth;

public interface ICookieService
{
    void SetAuthCookies(
        string accessToken,
        DateTime accessTokenExpiration,
        string refreshToken,
        DateTime refreshTokenExpiration
    );
    void ClearAuthCookies();
}
