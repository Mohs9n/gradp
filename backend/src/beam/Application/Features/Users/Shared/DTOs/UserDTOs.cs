using Beam.Entities.Appointments;

namespace Beam.Application.Features.Users.Shared.DTOs;

internal record DoctorDto(
    string Id,
    string Email,
    string Firstname,
    string Lastname,
    // string Fullname,
    string Role,
    string NationalId,
    string PictureUrl,
    string HospitalName,
    string LocationDescription,
    TimeSpan WorkStart,
    TimeSpan WorkEnd,
    string Specialization,
    string Qualifications,
    int YearsOfExperience,
    bool IsApproved,
    decimal ConsultationFee,
    string Biography
);

internal record PatientDto(
    string Id,
    string Role,
    string Firstname,
    string Lastname,
    // string Fullname,
    string Email,
    DateTime DateOfBirth,
    string Gender,
    string BloodType,
    string? AllergiesDescription,
    string? ChronicDiseasesDescription,
    string EmergencyContactName,
    string EmergencyContactPhone,
    string? InsuranceProvider,
    string? InsuranceNumber
);

internal record GenericUserDto(
    string Id,
    string Role,
    string Firstname,
    string Lastname,
    // string Fullname,
    string Email
);

internal record AppointmentDto(
    int Id,
    string PatientId,
    string DoctorId,
    string PatientName,
    string DoctorName,
    DateTime AppointmentDateTime,
    TimeSpan Duration,
    AppointmentStatus Status,
    string? ReasonForVisit,
    string? PatientNotes,
    DateTime CreatedAt
);
