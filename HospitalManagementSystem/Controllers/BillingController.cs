using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    [Authorize]
    public class BillingController : Controller
    {
        private readonly IBillingService _billingService;
        private readonly IPatientService _patientService;

        public BillingController(IBillingService billingService, IPatientService patientService)
        {
            _billingService = billingService;
            _patientService = patientService;
        }

        public async Task<IActionResult> Index()
        {
            var bills = await _billingService.GetAllAsync();
            return View(bills);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Patients = await _patientService.GetAllAsync();
            return View(new Billing());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Billing billing)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Patients = await _patientService.GetAllAsync();
                return View(billing);
            }

            await _billingService.CreateAsync(billing);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Pay(int id)
        {
            var paid = await _billingService.PayAsync(id, "Online");
            if (!paid) return NotFound();
            return RedirectToAction(nameof(Index));
        }
    }
}