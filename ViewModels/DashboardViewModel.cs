namespace TrainTicketReservation.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalSchedules { get; set; }
        public int UpcomingBookings { get; set; }
        public int PendingRequests { get; set; }
        public decimal WeekRevenue { get; set; }
    }
}
