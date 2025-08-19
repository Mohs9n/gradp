using Beam.Abstractions.Services.Application;
using Beam.Data.Persistance;
using Beam.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace Beam.Services.Application.Users;

internal class DoctorRepository : IDoctorRepository
{
    private readonly AppDbContext _dbContext;

    public DoctorRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(List<Doctor> Doctors, int TotalCount)> SearchDoctorsAsync(
        string? specialization,
        string? searchQuery,
        decimal? maxConsultationFee,
        bool? isApproved,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default
    )
    {
        var query = _dbContext.Doctors.Where(d => d.IsProfileCompleted);
        if (isApproved is not null)
            query = query.Where(d => d.IsApproved == isApproved.Value);

        if (!string.IsNullOrWhiteSpace(specialization))
            query = query.Where(d => d.Specialization == specialization);

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            var lowerSearch = searchQuery.ToLower();

            query = query.Where(d =>
                (d.Firstname + " " + d.Lastname).ToLower().Contains(lowerSearch)
                || d.HospitalName.ToLower().Contains(lowerSearch)
                || d.LocationDescription.ToLower().Contains(lowerSearch)
            );
        }

        if (maxConsultationFee.HasValue)
            query = query.Where(d => d.ConsultationFee <= maxConsultationFee.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var doctors = await query
            .OrderBy(d => d.ConsultationFee)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (doctors, totalCount);
    }

    public async Task<Doctor?> GetDoctorByIdAsync(
        string id,
        CancellationToken cancellationToken = default
    )
    {
        return await _dbContext.Doctors.FirstOrDefaultAsync(
            d => d.Id == id && d.IsProfileCompleted,
            cancellationToken
        );
    }

    public async Task<List<string>> GetAvailableSpecializationsAsync(
        CancellationToken cancellationToken = default
    )
    {
        return await _dbContext
            .Doctors.Where(d => d.IsProfileCompleted)
            .Where(d => d.IsApproved)
            .Select(d => d.Specialization)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
