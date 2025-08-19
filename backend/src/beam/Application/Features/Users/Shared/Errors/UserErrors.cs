using Beam.Abstractions.Requests;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Beam.Application.Features.Users.Shared.Errors;

public static class UserErrors
{
    public static BadRequest<ErrorResponse> InvalidLoginDetails()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("User:InvalidLoginDetails", "Invalid Login Details"));
    }

    public static BadRequest<ErrorResponse> EmailNotConfirmed()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("User:EmailNotConfirmed", "Please Confirm Your Email Address"));
    }

    public static BadRequest<ErrorResponse> EmailAlreadyInUse()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("User:EmailAlreadyInUse", "The Email Address Is Already In Use"));
    }

    public static NotFound<ErrorResponse> UserNotFound()
    {
        return TypedResults.NotFound<ErrorResponse>(new("User:NotFound", "The user was not found"));
    }

    public static BadRequest<ErrorResponse> InvalidOTPCode()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("User:InvalidOTPCode", "The otp code is invalid"));
    }

    public static BadRequest<ErrorResponse> EmailAlreadyConfirmed()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("User:EmailAlreadyConfirmed", "The Email is already confirmed"));
    }

    public static BadRequest<ErrorResponse> InvalidAccessToken()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("User:InvalidAccessToken", "Invalid Access Token"));
    }

    public static BadRequest<ErrorResponse> InvalidRefreshToken() => TypedResults.BadRequest<ErrorResponse>(new("User:InvalidRefreshToken", "Invalid Refresh Token"));


    public static BadRequest<ErrorResponse> InvalidRole()
        => TypedResults.BadRequest<ErrorResponse>(new("User:InvalidRole", "Invalid user role specified"));


    public static JsonHttpResult<ErrorResponse> Unauthorized()
    {
        return TypedResults.Json<ErrorResponse>(new("User:Unauthorized", "User is not authorized for this operation"), statusCode: StatusCodes.Status401Unauthorized);
    }

    public static BadRequest<ErrorResponse> IncompleteProfile()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("User:IncompleteProfile", "Your profile is incomplete. Please complete your profile before proceeding."));
    }
    public static BadRequest<ErrorResponse> InvalidToken()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("User:InvalidToken", "Invalid Token"));
    }
}