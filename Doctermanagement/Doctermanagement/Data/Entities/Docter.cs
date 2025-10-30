namespace Doctermanagement.Data.Entities
{
    public class Docter
    {
        public int Id { get; set; }
        public string ?  DoctorName { get; set; }
        public string ? Specialty { get; set; }

        // Navigation property
        public ICollection<Appointment>  Appointments { get; set; }
    }
}
