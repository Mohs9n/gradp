using Beam.Abstractions.Services.Auth;
using Beam.Configurations.Options.OTP;
using Beam.Entities.Users;
using Microsoft.Extensions.Options;

namespace Beam.Services.Auth;

internal class OTPService(IOptions<OTPSettings> options) : IOTPService
{
    public OTP CreateOTP(OTPType type)
    {
        var opts = options.Value;

        var expirationTime = DateTime.UtcNow.AddMinutes(opts.ExpirationTimeInMinutes);

        var otp = new OTP(type, opts.CodeLength, expirationTime);

        return otp;
    }
}
