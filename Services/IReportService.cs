using TrainTicketReservation.ViewModels;

namespace TrainTicketReservation.Services
{
    public interface IReportService
    {
        // Async methods
        Task<WeeklyReportViewModel> GetWeeklyReportAsync(DateTime anyDateInWeek);

        // Synchronous methods 
        WeeklyReportViewModel GetWeeklyReport(DateTime anyDateInWeek);
        string ExportWeeklyReportToCsv(WeeklyReportViewModel report);
    }
}
