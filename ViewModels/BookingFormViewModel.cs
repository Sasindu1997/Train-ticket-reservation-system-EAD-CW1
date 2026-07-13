using TrainTicketReservation.Models;

namespace TrainTicketReservation.ViewModels
{
    public class BookingFormViewModel
    {
        public Booking Booking { get; set; }
        public List<TrainSchedule> AvailableSchedules { get; set; }
    }
}
