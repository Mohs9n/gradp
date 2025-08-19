using Beam.Abstractions.Requests;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Beam.Application.Features.Appointments.Shared;

public static class AppointmentErrors
{
    public static BadRequest<ErrorResponse> AppointmentNotFound()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:NotFound", "The appointment was not found"));
    }

    public static BadRequest<ErrorResponse> InvalidAppointmentStatus()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:InvalidStatus", "The appointment status is invalid"));
    }

    public static BadRequest<ErrorResponse> InvalidAppointmentDateTime()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:InvalidDateTime", "The appointment date time is invalid"));
    }

    public static BadRequest<ErrorResponse> InvalidAppointmentDuration()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:InvalidDuration", "The appointment duration is invalid"));
    }

    public static BadRequest<ErrorResponse> InvalidAppointmentReason()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:InvalidReason", "The appointment reason is invalid"));
    }

    public static BadRequest<ErrorResponse> InvalidAppointmentNotes()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:InvalidNotes", "The appointment notes are invalid"));
    }

    public static BadRequest<ErrorResponse> InvalidAppointmentPatient()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:InvalidPatient", "The appointment patient is invalid"));
    }

    public static BadRequest<ErrorResponse> InvalidAppointmentDoctor()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:InvalidDoctor", "The appointment doctor is invalid"));
    }

    // doctor not found
    public static BadRequest<ErrorResponse> DoctorNotFound()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:DoctorNotFound", "The doctor was not found"));
    }

    internal static BadRequest<ErrorResponse> OutsideWorkingHours()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:OutsideWorkingHours", "The appointment is outside the doctor's working hours"));
    }

    internal static IResult UserNotInvolvedInAppointment()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:UserNotInvolved", "The user is not involved in this appointment"));
    }

    internal static IResult AppointmentAlreadyCancelled()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:AlreadyCancelled", "The appointment is already cancelled"));
    }

    internal static IResult AppointmentInPast()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:InPast", "The appointment is in the past"));
    }

    internal static IResult AppointmentAlreadyCompleted()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:AlreadyCompleted", "The appointment is already completed"));
    }
    internal static BadRequest<ErrorResponse> AppointmentConflict()
    {
        return TypedResults.BadRequest<ErrorResponse>(new("Appointment:Conflict", "The appointment conflicts with another appointment"));
    }
}