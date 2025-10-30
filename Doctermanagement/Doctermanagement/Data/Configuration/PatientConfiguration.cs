using Doctermanagement.Data.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Doctermanagement.Data.Configuration
{
    public class Patientconfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.HasKey(p => p.PatientID);

            builder.Property(p => p.FirstName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.LastName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.Email)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasOne(p => p.Room)
                   .WithMany(r => r.Patients)
                   .HasForeignKey(p => p.RoomID)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
