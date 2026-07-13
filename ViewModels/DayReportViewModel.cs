namespace TrainTicketReservation.ViewModels
{
    public class DayReportViewModel
    {
        public DateTime Date { get; set; }
        public List<BookingOccurrenceViewModel> Occurrences { get; set; } = new List<BookingOccurrenceViewModel>();
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
        public int SpecialRequestCount { get; set; }
    }
}
