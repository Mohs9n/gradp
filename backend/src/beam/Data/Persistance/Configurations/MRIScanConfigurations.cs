using System;
using Beam.Entities.Appointments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beam.Data.Persistance.Configurations;

public class MRIScanConfigurations : IEntityTypeConfiguration<MRIScan>
{
    void IEntityTypeConfiguration<MRIScan>.Configure(EntityTypeBuilder<MRIScan> builder)
    {
        // builder.Property(s => s.ModelResult)
        //     .HasColumnType("jsonb");

        builder.OwnsOne(s => s.ModelResult, r =>
        {
            r.ToJson();
            r.OwnsOne(p => p.Presence);
            r.OwnsOne(p => p.Class);
        });
    }
}
