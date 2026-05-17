using HospitalManagementSystem.Models;
using System.IO;

namespace HospitalManagementSystem.Services
{
    public class AppointmentEventArgs : EventArgs
    {
        public Appointment Appointment { get; }
        public AppointmentEventArgs(Appointment appointment) => Appointment = appointment;
    }

    public class NotificationService
    {
        public event EventHandler<AppointmentEventArgs>? AppointmentCreated;

        public Task NotifyAppointmentCreatedAsync(Appointment appointment)
        {
            return Task.Run(() =>
            {
                AppointmentCreated?.Invoke(this, new AppointmentEventArgs(appointment));
                var logDirectory = Path.Combine(AppContext.BaseDirectory, "Logs");
                Directory.CreateDirectory(logDirectory);
                var logPath = Path.Combine(logDirectory, "appointments.log");
                var message = $"[{DateTime.UtcNow:O}] Appointment created: PatientId={appointment.PatientId}, DoctorId={appointment.DoctorId}, Date={appointment.AppointmentDate:O}\r\n";
                File.AppendAllText(logPath, message);
            });
        }
    }
}