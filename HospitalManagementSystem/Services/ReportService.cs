using System.Text;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Services
{
    public class ReportService : IReportService
    {
        private readonly HospitalDbContext _context;

        public ReportService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<byte[]> ExportBillingReportAsync()
        {
            var bills = await GetOutstandingBillsAsync();
            var builder = new StringBuilder();
            builder.AppendLine("InvoiceNumber,Patient,Amount,Paid,DueDate,PaymentMethod");
            foreach (var bill in bills)
            {
                builder.AppendLine($"{bill.InvoiceNumber},{bill.Patient?.Name},{bill.Amount},{bill.Paid},{bill.DueDate:yyyy-MM-dd},{bill.PaymentMethod}");
            }

            return Encoding.UTF8.GetBytes(builder.ToString());
        }

        public async Task<byte[]> ExportPatientSummaryAsync()
        {
            var patients = await _context.Patients
                .Include(p => p.Appointments)
                .Include(p => p.Billings)
                .AsNoTracking()
                .ToListAsync();

            var builder = new StringBuilder();
            builder.AppendLine("Patient,Email,Phone,TotalAppointments,OutstandingBalance");

            foreach (var patient in patients)
            {
                var balance = patient.Billings.Where(b => !b.Paid).Sum(b => b.Amount);
                builder.AppendLine($"{patient.Name},{patient.Email},{patient.Phone},{patient.Appointments.Count},{balance}");
            }

            return Encoding.UTF8.GetBytes(builder.ToString());
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsAsync(DateTime? from, DateTime? to)
        {
            var query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .AsNoTracking()
                .AsQueryable();

            if (from.HasValue)
            {
                query = query.Where(a => a.AppointmentDate >= from.Value);
            }

            if (to.HasValue)
            {
                query = query.Where(a => a.AppointmentDate <= to.Value);
            }

            return await query.OrderBy(a => a.AppointmentDate).ToListAsync();
        }

        public async Task<IEnumerable<Billing>> GetOutstandingBillsAsync()
        {
            return await _context.Billings
                .Include(b => b.Patient)
                .Where(b => !b.Paid)
                .AsNoTracking()
                .OrderBy(b => b.DueDate)
                .ToListAsync();
        }
    }
}