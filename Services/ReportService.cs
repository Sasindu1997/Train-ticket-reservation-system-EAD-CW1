using System.Text;
using TrainTicketReservation.Data;
using TrainTicketReservation.Models;
using TrainTicketReservation.ViewModels;

namespace TrainTicketReservation.Services
{
    public class ReportService : IReportService
    {
        private readonly InMemoryDataStore _dataStore;
        private readonly IScheduleService _scheduleService;
        private readonly ISpecialRequestService _requestService;

        public ReportService(InMemoryDataStore dataStore, IScheduleService scheduleService, ISpecialRequestService requestService)
        {
            _dataStore = dataStore;
            _scheduleService = scheduleService;
            _requestService = requestService;
        }

        public WeeklyReportViewModel GetWeeklyReport(DateTime anyDateInWeek)
        {
            var weekStart = anyDateInWeek.Date.AddDays(-(int)anyDateInWeek.DayOfWeek + (int)DayOfWeek.Monday);
            if (anyDateInWeek.DayOfWeek == DayOfWeek.Sunday)
            {
                weekStart = weekStart.AddDays(-7);
            }

            var report = new WeeklyReportViewModel
            {
                WeekStart = weekStart
            };

            for (int i = 0; i < 7; i++)
            {
                var currentDate = weekStart.AddDays(i);
                var dayReport = new DayReportViewModel
                {
                    Date = currentDate
                };

                foreach (var booking in _dataStore.Bookings)
                {
                    var occurrences = booking.GetOccurrences(currentDate.Date, currentDate.Date);
                    if (occurrences.Any())
                    {
                        var schedule = _scheduleService.GetById(booking.TrainScheduleId);
                        var requests = _requestService.GetByBookingId(booking.Id);

                        dayReport.Occurrences.Add(new BookingOccurrenceViewModel
                        {
                            Booking = booking,
                            OccurrenceDate = currentDate,
                            Schedule = schedule,
                            SpecialRequests = requests
                        });

                        dayReport.BookingCount++;
                        dayReport.Revenue += booking.PricePaid;
                        dayReport.SpecialRequestCount += requests.Count;
                    }
                }

                report.Days.Add(dayReport);
                report.TotalBookings += dayReport.BookingCount;
                report.TotalRevenue += dayReport.Revenue;
                report.TotalSpecialRequests += dayReport.SpecialRequestCount;
            }

            return report;
        }

        public string ExportWeeklyReportToCsv(WeeklyReportViewModel report)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Date,Day,Passenger Name,Train,Route,Seats Booked,Price Paid,Special Requests");

            foreach (var day in report.Days)
            {
                foreach (var occurrence in day.Occurrences)
                {
                    var specialRequestsSummary = string.Join("; ", occurrence.SpecialRequests.Select(r => $"{r.Type}: {r.Details}"));
                    sb.AppendLine($"{day.Date:yyyy-MM-dd},{day.Date.DayOfWeek},{occurrence.Booking.PassengerName},{occurrence.Schedule.TrainName},{occurrence.Schedule.RouteLabel},{occurrence.Booking.SeatsBooked},{occurrence.Booking.PricePaid:F2},\"{specialRequestsSummary}\"");
                }
            }

            sb.AppendLine();
            sb.AppendLine($"Week Total Bookings,{report.TotalBookings}");
            sb.AppendLine($"Week Total Revenue,{report.TotalRevenue:F2}");
            sb.AppendLine($"Week Total Special Requests,{report.TotalSpecialRequests}");

            return sb.ToString();
        }
    }
}
