namespace HospitalManagementSystem.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalAppointments { get; set; }
        public int OutstandingBills { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}