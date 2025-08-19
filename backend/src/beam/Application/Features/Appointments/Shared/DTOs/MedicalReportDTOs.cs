namespace Beam.Application.Features.Appointments.Shared.DTOs;

internal record MedicalReportDto(
    int Id,
    string PatientId,
    string DoctorId,
    string PatientName,
    string DoctorName,
    int? AppointmentId,
    DateTime ReportDate,
    string Diagnosis,
    string Symptoms,
    string? Treatment,
    string? Notes,
    string? TestResults,
    string? FollowUpInstructions
);

internal record CreateMedicalReportDto(
    int? AppointmentId,
    string Diagnosis,
    string Symptoms,
    string? Treatment,
    string? Notes,
    string? TestResults,
    string? FollowUpInstructions
);

internal record UpdateMedicalReportDto(
    string Diagnosis,
    string Symptoms,
    string? Treatment,
    string? Notes,
    string? TestResults,
    string? FollowUpInstructions
);