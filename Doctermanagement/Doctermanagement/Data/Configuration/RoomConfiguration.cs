using Doctermanagement.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Doctermanagement.Data.Configuration
{
    public class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.HasKey(r => r.RoomID);

            builder.Property(r => r.RoomNumber)
                   .IsRequired()
                   .HasMaxLength(10);

            builder.Property(r => r.RoomType)
                   .IsRequired()
                   .HasMaxLength(50);
        }
    }
}
