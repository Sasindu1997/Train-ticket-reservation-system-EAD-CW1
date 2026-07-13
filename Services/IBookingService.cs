using TrainTicketReservation.Models;

namespace TrainTicketReservation.Services
{
    public interface IBookingService
    {
        List<Booking> GetAll();
        Booking GetById(int id);
        BookingResult Add(Booking booking);
        BookingResult Update(Booking booking);
        void Delete(int id);
    }
}
