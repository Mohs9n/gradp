using Beam.Entities.Users;

namespace Beam.Abstractions.Services.Auth;

internal interface IOTPService
{
    public OTP CreateOTP(OTPType type);
}
