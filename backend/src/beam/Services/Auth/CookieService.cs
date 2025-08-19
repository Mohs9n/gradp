using Beam.Abstractions.Services.Auth;

namespace Beam.Services.Auth;

public class CookieService(IHttpContextAccessor httpContextAccessor) : ICookieService
{
    private readonly HttpContext _httpContext = httpContextAccessor.HttpContext!;

    public void SetAuthCookies(
        string accessToken,
        DateTime accessTokenExpiration,
        string refreshToken,
        DateTime refreshTokenExpiration
    )
    {
        var accessTokenCookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/",
            // Domain = "localhost",
            // Expires = accessTokenExpiration,
            MaxAge = accessTokenExpiration - DateTime.UtcNow,
        };

        // Set access token cookie
        _httpContext.Response.Cookies.Append("beam_access", accessToken, accessTokenCookieOptions);

        // Set refresh token cookie
        var refreshTokenCookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/",
            // Domain = "localhost",
            // Expires = refreshTokenExpiration,
            MaxAge = refreshTokenExpiration - DateTime.UtcNow,
        };

        _httpContext.Response.Cookies.Append(
            "beam_remember",
            refreshToken,
            refreshTokenCookieOptions
        );
    }

    public void ClearAuthCookies()
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = DateTime.Now.AddDays(-1), // Expire immediately
        };

        _httpContext.Response.Cookies.Append("beam_access", "", cookieOptions);
        _httpContext.Response.Cookies.Append("beam_remember", "", cookieOptions);
    }
}
