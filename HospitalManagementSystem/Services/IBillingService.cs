using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public interface IBillingService
    {
        Task<IEnumerable<Billing>> GetAllAsync();
        Task<Billing?> GetByIdAsync(int id);
        Task<Billing> CreateAsync(Billing billing);
        Task<Billing> UpdateAsync(Billing billing);
        Task<bool> PayAsync(int id, string paymentMethod);
        Task<IEnumerable<Billing>> GetByPatientAsync(int patientId);
    }
}