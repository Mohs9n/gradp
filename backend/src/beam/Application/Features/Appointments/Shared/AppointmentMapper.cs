using Beam.Application.Features.Users.Shared.DTOs;
using Beam.Entities.Appointments;

namespace Beam.Application.Features.Appointments.Shared;

internal static class AppointmentMapper
{
    public static AppointmentDto MapToDto(Appointment appointment, string patientName, string doctorName)
    {
        return new AppointmentDto(
            Id: appointment.Id,
            PatientId: appointment.PatientId,
            DoctorId: appointment.DoctorId,
            PatientName: patientName,
            DoctorName: doctorName,
            AppointmentDateTime: appointment.AppointmentDateTime,
            Duration: appointment.Duration,
            Status: appointment.Status,
            ReasonForVisit: appointment.ReasonForVisit,
            PatientNotes: appointment.PatientNotes,
            CreatedAt: appointment.CreatedAt
        );
    }
}
