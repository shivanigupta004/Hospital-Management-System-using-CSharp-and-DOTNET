using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    [Authorize]
    public class AppointmentController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;

        public AppointmentController(IAppointmentService appointmentService,
            IPatientService patientService, IDoctorService doctorService)
        {
            _appointmentService = appointmentService;
            _patientService = patientService;
            _doctorService = doctorService;
        }

        public async Task<IActionResult> Index(string? query)
        {
            var appointments = await _appointmentService.SearchAsync(query);
            ViewBag.Query = query;
            return View(appointments);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Patients = await _patientService.GetAllAsync();
            ViewBag.Doctors = await _doctorService.GetAllAsync();
            return View(new Appointment());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Patients = await _patientService.GetAllAsync();
                ViewBag.Doctors = await _doctorService.GetAllAsync();
                return View(appointment);
            }

            await _appointmentService.CreateAsync(appointment);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _appointmentService.GetByIdAsync(id);
            if (appointment == null) return NotFound();
            ViewBag.Patients = await _patientService.GetAllAsync();
            ViewBag.Doctors = await _doctorService.GetAllAsync();
            return View(appointment);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Patients = await _patientService.GetAllAsync();
                ViewBag.Doctors = await _doctorService.GetAllAsync();
                return View(appointment);
            }

            await _appointmentService.UpdateAsync(appointment);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Cancel(int id)
        {
            await _appointmentService.CancelAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}