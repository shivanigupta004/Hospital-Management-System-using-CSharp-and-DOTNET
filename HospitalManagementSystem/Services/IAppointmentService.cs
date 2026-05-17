using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public interface IAppointmentService
    {
        Task<IEnumerable<Appointment>> GetAllAsync();
        Task<Appointment?> GetByIdAsync(int id);
        Task<Appointment> CreateAsync(Appointment appointment);
        Task<Appointment> UpdateAsync(Appointment appointment);
        Task<bool> CancelAsync(int id);
        Task<IEnumerable<Appointment>> SearchAsync(string? query);
    }
}