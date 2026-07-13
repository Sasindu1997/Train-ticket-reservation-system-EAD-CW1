namespace TrainTicketReservation.ViewModels
{
    public class WeeklyReportViewModel
    {
        public DateTime WeekStart { get; set; }
        public List<DayReportViewModel> Days { get; set; } = new List<DayReportViewModel>();
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalSpecialRequests { get; set; }
    }
}
