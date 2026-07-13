using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TrainTicketReservation.Models;
using TrainTicketReservation.Services;
using TrainTicketReservation.ViewModels;

namespace TrainTicketReservation.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IScheduleService _scheduleService;
    private readonly IBookingService _bookingService;
    private readonly ISpecialRequestService _requestService;
    private readonly IReportService _reportService;

    public HomeController(ILogger<HomeController> logger, IScheduleService scheduleService,
        IBookingService bookingService, ISpecialRequestService requestService, IReportService reportService)
    {
        _logger = logger;
        _scheduleService = scheduleService;
        _bookingService = bookingService;
        _requestService = requestService;
        _reportService = reportService;
    }

    public IActionResult Index()
    {
        var model = new DashboardViewModel();
        model.TotalSchedules = _scheduleService.GetAll().Count;

        var today = DateTime.Today;
        model.UpcomingBookings = _bookingService.GetAll()
            .Where(b => b.Status == BookingStatus.Confirmed)
            .Count(b => b.GetOccurrences(today, today.AddDays(30)).Any());

        model.PendingRequests = _requestService.GetAll()
            .Count(r => r.Status == SpecialRequestStatus.Pending);

        var weekStart = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
        if (today.DayOfWeek == DayOfWeek.Sunday)
        {
            weekStart = weekStart.AddDays(-7);
        }
        var weekReport = _reportService.GetWeeklyReport(weekStart);
        model.WeekRevenue = weekReport.TotalRevenue;

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
