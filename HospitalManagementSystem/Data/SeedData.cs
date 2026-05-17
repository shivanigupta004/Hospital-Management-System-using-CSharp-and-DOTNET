using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
            context.Database.EnsureCreated();

            if (context.Users.Any())
            {
                return;
            }

            var admin = new User
            {
                Username = "admin@hospital",
                Role = "Admin",
                IsActive = true,
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin@1234");

            var doctor = new Doctor
            {
                Name = "Dr. Asha Kapoor",
                Email = "asha.kapoor@hospital.com",
                Phone = "555-0101",
                Address = "3 Clinic Road, Pune",
                DateOfBirth = new DateTime(1982, 4, 17),
                Specialty = "Cardiology",
                LicenseNumber = "DOC-2024-1001"
            };

            var patient = new Patient
            {
                Name = "Rahul Sharma",
                Email = "rahul.sharma@example.com",
                Phone = "555-0202",
                Address = "21 Residency Road, Pune",
                DateOfBirth = new DateTime(1992, 7, 9),
                Gender = "Male",
                BloodGroup = "O+"
            };

            var appointment = new Appointment
            {
                Patient = patient,
                Doctor = doctor,
                AppointmentDate = DateTime.UtcNow.AddDays(2),
                Status = "Confirmed",
                Notes = "Initial consultation for chest discomfort."
            };

            var billing = new Billing
            {
                Patient = patient,
                Amount = 4500m,
                Paid = false,
                DueDate = DateTime.UtcNow.AddDays(15),
                PaymentMethod = "Credit Card",
                InvoiceNumber = "INV-1001"
            };

            var record = new MedicalRecord
            {
                Patient = patient,
                Doctor = doctor,
                RecordDate = DateTime.UtcNow,
                Diagnosis = "Hypertension",
                Treatment = "Lifestyle modification, medications",
                Notes = "Recommended follow-up after four weeks."
            };

            context.Users.Add(admin);
            context.Doctors.Add(doctor);
            context.Patients.Add(patient);
            context.Appointments.Add(appointment);
            context.Billings.Add(billing);
            context.MedicalRecords.Add(record);
            context.SaveChanges();
        }
    }
}