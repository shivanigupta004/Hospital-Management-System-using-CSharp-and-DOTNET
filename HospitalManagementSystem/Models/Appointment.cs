namespace HospitalManagementSystem.Models
{
    public class Appointment : EntityBase
    {
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }
        public DateTime AppointmentDate { get; set; } = DateTime.UtcNow.AddDays(1);
        public string Status { get; set; } = "Pending";
        public string Notes { get; set; } = string.Empty;
    }
}