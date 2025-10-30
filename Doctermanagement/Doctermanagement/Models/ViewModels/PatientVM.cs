using Doctermanagement.Data.Entities;

namespace Doctermanagement.Models.ViewModels
{
    public class PatientVM
    {
        public int PatientID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int RoomID { get; set; }
    }
}
