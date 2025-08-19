using Beam.Abstractions.Services.Application;
using Beam.Data.Persistance;
using Beam.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace Beam.Services.Application.Users;

internal class PatientRepository(AppDbContext dbContext) : IPatientRepository
{
    public async Task<Patient?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        return await dbContext.Patients.FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public void UpdateAsync(Patient patient, CancellationToken ct = default)
    {
        dbContext.Patients.Update(patient);
    }

    public async Task<bool> DoctorHasAccessToPatient(string doctorId, string patientId, CancellationToken ct = default)
    {
        return await dbContext.Appointments
            .AnyAsync(a => a.DoctorId == doctorId && a.PatientId == patientId && a.Status != Entities.Appointments.AppointmentStatus.Cancelled, ct);
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await dbContext.SaveChangesAsync(ct);
    }
}