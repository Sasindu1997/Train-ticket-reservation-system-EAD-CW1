using TrainTicketReservation.ViewModels;

namespace TrainTicketReservation.Services
{
    public interface IReportService
    {
        WeeklyReportViewModel GetWeeklyReport(DateTime anyDateInWeek);
        string ExportWeeklyReportToCsv(WeeklyReportViewModel report);
    }
}
