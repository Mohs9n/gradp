using Beam.Entities.Users;

namespace Beam.Abstractions.Services.Application;

internal interface IPatientRepository
{
    Task<Patient?> GetByIdAsync(string id, CancellationToken ct = default);
    void UpdateAsync(Patient patient, CancellationToken ct = default);
    public Task<bool> DoctorHasAccessToPatient(string doctorId, string patientId, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}