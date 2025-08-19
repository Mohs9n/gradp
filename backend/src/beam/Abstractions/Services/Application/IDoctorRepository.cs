using Beam.Entities.Users;

namespace Beam.Abstractions.Services.Application;

internal interface IDoctorRepository
{
    Task<(List<Doctor> Doctors, int TotalCount)> SearchDoctorsAsync(
        string? specialization,
        string? searchQuery,
        decimal? maxConsultationFee,
        bool? isApproved,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default
    );

    Task<Doctor?> GetDoctorByIdAsync(string id, CancellationToken cancellationToken = default);

    Task<List<string>> GetAvailableSpecializationsAsync(
        CancellationToken cancellationToken = default
    );
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
