using System.Numerics;

namespace Doctermanagement.Data.Entities
{
    public class Appointment
    {
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }

        // Navigation properties
        public Docter ? Doctor { get; set; }
        public Patient Patient { get; set; }
    }
}
