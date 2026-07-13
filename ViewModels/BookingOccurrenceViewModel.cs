using TrainTicketReservation.Models;

namespace TrainTicketReservation.ViewModels
{
    public class BookingOccurrenceViewModel
    {
        public Booking Booking { get; set; }
        public DateTime OccurrenceDate { get; set; }
        public TrainSchedule Schedule { get; set; }
        public List<SpecialRequest> SpecialRequests { get; set; }
    }
}
