using Doctermanagement.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Doctermanagement.Data.Configuration
{
    public class Docterconfiguration : IEntityTypeConfiguration<Docter>
    {
        public void Configure(EntityTypeBuilder<Docter> builder)
        {
            builder.HasKey(d => d.Id);

            builder.Property(d => d.DoctorName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(d => d.Specialty)
                   .IsRequired()
                   .HasMaxLength(100);

            // Optional: You can add seed data here if needed
            // builder.HasData(
            //     new Doctor { DoctorID = 1, DoctorName = "Dr. Ali", Specialty = "Cardiology" }
            // );
        }
    }
}
