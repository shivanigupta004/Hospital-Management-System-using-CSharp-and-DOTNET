namespace HospitalManagementSystem.Models
{
    public class Patient : PersonBase
    {
        public string Gender { get; set; } = string.Empty;
        public string BloodGroup { get; set; } = string.Empty;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Billing> Billings { get; set; } = new List<Billing>();
        public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    }
}