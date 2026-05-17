using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly HospitalDbContext _context;

        public DoctorService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<Doctor> CreateAsync(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();
            return doctor;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return false;
            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Doctor>> GetAllAsync()
        {
            return await _context.Doctors
                .Include(d => d.Appointments)
                .Include(d => d.MedicalRecords)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Doctor?> GetByIdAsync(int id)
        {
            return await _context.Doctors
                .Include(d => d.Appointments)
                .Include(d => d.MedicalRecords)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<Doctor>> SearchAsync(string? query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return await GetAllAsync();
            }

            query = query.Trim().ToLowerInvariant();
            return await _context.Doctors
                .Where(d => d.Name.ToLower().Contains(query)
                            || d.Specialty.ToLower().Contains(query)
                            || d.Email.ToLower().Contains(query))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Doctor> UpdateAsync(Doctor doctor)
        {
            var existing = await _context.Doctors.FindAsync(doctor.Id);
            if (existing == null) throw new InvalidOperationException("Doctor not found.");

            existing.Name = doctor.Name;
            existing.Email = doctor.Email;
            existing.Phone = doctor.Phone;
            existing.Address = doctor.Address;
            existing.DateOfBirth = doctor.DateOfBirth;
            existing.Specialty = doctor.Specialty;
            existing.LicenseNumber = doctor.LicenseNumber;
            await _context.SaveChangesAsync();
            return existing;
        }
    }
}