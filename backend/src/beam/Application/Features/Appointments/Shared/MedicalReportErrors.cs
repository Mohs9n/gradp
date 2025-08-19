using Beam.Abstractions.Requests;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Beam.Application.Features.Appointments.Shared;

public static class MedicalReportErrors
{
    public static BadRequest<ErrorResponse> MedicalReportNotFound()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("MedicalReport:NotFound", "The medical report was not found"));
    }

    public static BadRequest<ErrorResponse> InvalidMedicalReport()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("MedicalReport:Invalid", "The medical report data is invalid"));
    }

    public static BadRequest<ErrorResponse> MedicalReportAlreadyExists()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("MedicalReport:AlreadyExists", "A medical report already exists for this appointment"));
    }

    public static IResult Unauthorized()
    {
        return TypedResults.Forbid();
    }

    public static IResult NotADoctor()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("MedicalReport:NotADoctor", "Only doctors can create or modify medical reports"));
    }
}