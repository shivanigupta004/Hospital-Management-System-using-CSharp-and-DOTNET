using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Services
{
    public class BillingService : IBillingService
    {
        private readonly HospitalDbContext _context;

        public BillingService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<Billing> CreateAsync(Billing billing)
        {
            _context.Billings.Add(billing);
            await _context.SaveChangesAsync();
            return billing;
        }

        public async Task<bool> PayAsync(int id, string paymentMethod)
        {
            var bill = await _context.Billings.FindAsync(id);
            if (bill == null) return false;
            bill.Paid = true;
            bill.PaymentMethod = paymentMethod;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Billing>> GetAllAsync()
        {
            return await _context.Billings
                .Include(b => b.Patient)
                .AsNoTracking()
                .OrderByDescending(b => b.DueDate)
                .ToListAsync();
        }

        public async Task<Billing?> GetByIdAsync(int id)
        {
            return await _context.Billings
                .Include(b => b.Patient)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Billing>> GetByPatientAsync(int patientId)
        {
            return await _context.Billings
                .Where(b => b.PatientId == patientId)
                .Include(b => b.Patient)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Billing> UpdateAsync(Billing billing)
        {
            var existing = await _context.Billings.FindAsync(billing.Id);
            if (existing == null) throw new InvalidOperationException("Billing record not found.");

            existing.Amount = billing.Amount;
            existing.DueDate = billing.DueDate;
            existing.PaymentMethod = billing.PaymentMethod;
            existing.Paid = billing.Paid;
            existing.InvoiceNumber = billing.InvoiceNumber;
            await _context.SaveChangesAsync();
            return existing;
        }
    }
}