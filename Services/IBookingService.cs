using TrainTicketReservation.Models;

namespace TrainTicketReservation.Services
{
    public interface IBookingService
    {
        // Async methods
        Task<List<Booking>> GetAllAsync();
        Task<Booking?> GetByIdAsync(int id);
        Task<BookingResult> AddAsync(Booking booking);
        Task<BookingResult> UpdateAsync(Booking booking);
        Task DeleteAsync(int id);

        // Synchronous methods 
        List<Booking> GetAll();
        Booking GetById(int id);
        BookingResult Add(Booking booking);
        BookingResult Update(Booking booking);
        void Delete(int id);
    }
}
