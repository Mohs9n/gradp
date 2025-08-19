using Beam.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beam.Data.Persistance.Configurations;

internal class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable(TableNames.Users);

        builder.Property(u => u.Firstname).HasMaxLength(100);
        builder.Property(u => u.Lastname).HasMaxLength(100);

        builder
            .HasDiscriminator<string>("Role")
            .HasValue<Admin>(Roles.Admin)
            .HasValue<Patient>(Roles.Patient)
            .HasValue<Doctor>(Roles.Doctor);
    }
}
