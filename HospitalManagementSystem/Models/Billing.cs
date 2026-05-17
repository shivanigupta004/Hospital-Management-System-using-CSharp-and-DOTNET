namespace HospitalManagementSystem.Models
{
    public class Billing : EntityBase
    {
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }
        public decimal Amount { get; set; }
        public bool Paid { get; set; }
        public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(30);
        public string PaymentMethod { get; set; } = "Cash";
        public string InvoiceNumber { get; set; } = string.Empty;
    }
}