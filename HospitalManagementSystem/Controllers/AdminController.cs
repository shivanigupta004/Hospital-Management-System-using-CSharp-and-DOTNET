using HospitalManagementSystem.Models.ViewModels;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly IAppointmentService _appointmentService;
        private readonly IBillingService _billingService;

        public AdminController(IPatientService patientService, IDoctorService doctorService,
            IAppointmentService appointmentService, IBillingService billingService)
        {
            _patientService = patientService;
            _doctorService = doctorService;
            _appointmentService = appointmentService;
            _billingService = billingService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var patients = await _patientService.GetAllAsync();
            var doctors = await _doctorService.GetAllAsync();
            var appointments = await _appointmentService.GetAllAsync();
            var bills = await _billingService.GetAllAsync();

            var model = new AdminDashboardViewModel
            {
                TotalPatients = patients.Count(),
                TotalDoctors = doctors.Count(),
                TotalAppointments = appointments.Count(),
                OutstandingBills = bills.Count(b => !b.Paid),
                TotalRevenue = bills.Sum(b => b.Amount)
            };

            return View(model);
        }
    }
}