using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public interface IReportService
    {
        Task<IEnumerable<Appointment>> GetAppointmentsAsync(DateTime? from, DateTime? to);
        Task<IEnumerable<Billing>> GetOutstandingBillsAsync();
        Task<byte[]> ExportBillingReportAsync();
        Task<byte[]> ExportPatientSummaryAsync();
    }
}