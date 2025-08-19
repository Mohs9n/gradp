using Beam.Entities.Appointments;
using Beam.Entities.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Beam.Data.Persistance;

internal class AppDbContext : IdentityDbContext<User>
{
    public AppDbContext(DbContextOptions options)
        : base(options) { }

    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<MRIScan> MRIScans => Set<MRIScan>();
    public DbSet<SymptomPrediction> SymptomPredictions => Set<SymptomPrediction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
