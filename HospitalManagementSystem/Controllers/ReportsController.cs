using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> BillingCsv()
        {
            var content = await _reportService.ExportBillingReportAsync();
            return File(content, "text/csv", "BillingReport.csv");
        }

        public async Task<IActionResult> PatientSummary()
        {
            var content = await _reportService.ExportPatientSummaryAsync();
            return File(content, "text/csv", "PatientSummary.csv");
        }
    }
}