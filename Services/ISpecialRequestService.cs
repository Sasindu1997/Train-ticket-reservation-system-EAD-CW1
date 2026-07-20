using TrainTicketReservation.Models;

namespace TrainTicketReservation.Services
{
    public interface ISpecialRequestService
    {
        // Async methods
        Task<List<SpecialRequest>> GetAllAsync();
        Task<SpecialRequest?> GetByIdAsync(int id);
        Task<List<SpecialRequest>> GetByBookingIdAsync(int bookingId);
        Task<bool> AddAsync(SpecialRequest request);
        Task UpdateAsync(SpecialRequest request);
        Task DeleteAsync(int id);

        // Synchronous methods 
        List<SpecialRequest> GetAll();
        SpecialRequest GetById(int id);
        List<SpecialRequest> GetByBookingId(int bookingId);
        bool Add(SpecialRequest request);
        void Update(SpecialRequest request);
        void Delete(int id);
    }
}
