using Doctermanagement.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Doctermanagement.Data
{
    public class DoctermanagentDbContext :DbContext
    {
        public DoctermanagentDbContext(DbContextOptions options):base(options) 
        {

            
        }
        public DbSet<Docter> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Room> Rooms { get; set; }

    }
}
