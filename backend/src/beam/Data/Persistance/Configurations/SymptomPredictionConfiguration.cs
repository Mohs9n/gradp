using System;
using Beam.Entities.Appointments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beam.Data.Persistance.Configurations;

public class SymptomPredictionConfiguration : IEntityTypeConfiguration<SymptomPrediction>
{
    public void Configure(EntityTypeBuilder<SymptomPrediction> builder)
    {
        builder.ToTable(TableNames.SymptomPredictions);

        builder.HasKey(sp => sp.Id);

        builder
            .OwnsOne(sp => sp.UserRequest, r =>
            {
                r.ToJson();
                r.OwnsMany(p => p.Symptoms, s =>
                {
                    s.ToJson();
                    s.OwnsOne(sa => sa.Answers, a =>
                    {
                        a.ToJson();
                    });
                });
            });

        builder
            .OwnsOne(sp => sp.ModelResult, r =>
            {
                r.ToJson();
            });

        builder.Property(sp => sp.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}
