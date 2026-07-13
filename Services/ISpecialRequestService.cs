using TrainTicketReservation.Models;

namespace TrainTicketReservation.Services
{
    public interface ISpecialRequestService
    {
        List<SpecialRequest> GetAll();
        SpecialRequest GetById(int id);
        List<SpecialRequest> GetByBookingId(int bookingId);
        bool Add(SpecialRequest request);
        void Update(SpecialRequest request);
        void Delete(int id);
    }
}
