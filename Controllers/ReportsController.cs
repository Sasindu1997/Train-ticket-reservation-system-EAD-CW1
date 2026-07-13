using Microsoft.AspNetCore.Mvc;
using TrainTicketReservation.Services;
using System.Text;

namespace TrainTicketReservation.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        public IActionResult Weekly(DateTime? weekStart)
        {
            var date = weekStart ?? DateTime.Today;
            var report = _reportService.GetWeeklyReport(date);
            return View(report);
        }

        public IActionResult ExportCsv(DateTime weekStart)
        {
            var report = _reportService.GetWeeklyReport(weekStart);
            var csv = _reportService.ExportWeeklyReportToCsv(report);

            var bytes = Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", $"weekly-report-{weekStart:yyyy-MM-dd}.csv");
        }
    }
}
