using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Services
{
    public class PatientService : IPatientService
    {
        private readonly HospitalDbContext _context;

        public PatientService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<Patient> CreateAsync(Patient patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return patient;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return false;
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return await _context.Patients
                .Include(p => p.Appointments)
                .Include(p => p.Billings)
                .Include(p => p.MedicalRecords)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _context.Patients
                .Include(p => p.Appointments)
                .Include(p => p.Billings)
                .Include(p => p.MedicalRecords)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Patient>> SearchAsync(string? query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return await GetAllAsync();
            }

            query = query.Trim().ToLowerInvariant();
            return await _context.Patients
                .Where(p => p.Name.ToLower().Contains(query)
                            || p.Email.ToLower().Contains(query)
                            || p.Phone.Contains(query)
                            || p.BloodGroup.ToLower().Contains(query))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Patient> UpdateAsync(Patient patient)
        {
            var existing = await _context.Patients.FindAsync(patient.Id);
            if (existing == null) throw new InvalidOperationException("Patient not found.");

            existing.Name = patient.Name;
            existing.Email = patient.Email;
            existing.Phone = patient.Phone;
            existing.Address = patient.Address;
            existing.DateOfBirth = patient.DateOfBirth;
            existing.Gender = patient.Gender;
            existing.BloodGroup = patient.BloodGroup;
            await _context.SaveChangesAsync();
            return existing;
        }
    }
}