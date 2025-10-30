namespace Doctermanagement.Data.Entities
{
    public class Room
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; }

        // Navigation property
        public ICollection<Patient> Patients { get; set; }
    }
}
