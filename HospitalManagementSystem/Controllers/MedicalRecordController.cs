using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    [Authorize]
    public class MedicalRecordController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;

        public MedicalRecordController(HospitalDbContext context, IPatientService patientService, IDoctorService doctorService)
        {
            _context = context;
            _patientService = patientService;
            _doctorService = doctorService;
        }

        public async Task<IActionResult> Index()
        {
            var records = await _context.MedicalRecords
                .Include(r => r.Patient)
                .Include(r => r.Doctor)
                .AsNoTracking()
                .OrderByDescending(r => r.RecordDate)
                .ToListAsync();
            return View(records);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Patients = await _patientService.GetAllAsync();
            ViewBag.Doctors = await _doctorService.GetAllAsync();
            return View(new MedicalRecord());
        }

        [HttpPost]
        public async Task<IActionResult> Create(MedicalRecord record)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Patients = await _patientService.GetAllAsync();
                ViewBag.Doctors = await _doctorService.GetAllAsync();
                return View(record);
            }

            _context.MedicalRecords.Add(record);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}