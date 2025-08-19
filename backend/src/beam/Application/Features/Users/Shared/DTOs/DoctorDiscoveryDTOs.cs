using System.ComponentModel;
using Beam.Abstractions.Requests;

namespace Beam.Application.Features.Users.Shared.DTOs;

// internal record DoctorSearchRequestDto(
//     string? Specialization = null,
//     string? SearchQuery = null,
//     decimal? MaxConsultationFee = null,
//     [property: DefaultValue(false)] bool IsApproved = false,
//     [property: DefaultValue(1)] int Page = 1,
//     [property: DefaultValue(10)] int PageSize = 10
// );

internal record DoctorSummaryDto(
    string Id,
    string Fullname,
    string PictureUrl,
    string Specialization,
    string HospitalName,
    string LocationDescription,
    decimal ConsultationFee,
    int YearsOfExperience,
    bool IsApproved,
    TimeSpan WorkStart,
    TimeSpan WorkEnd
);