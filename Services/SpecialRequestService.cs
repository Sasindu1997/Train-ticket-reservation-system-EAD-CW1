using TrainTicketReservation.Data;
using TrainTicketReservation.Models;

namespace TrainTicketReservation.Services
{
    public class SpecialRequestService : ISpecialRequestService
    {
        private readonly InMemoryDataStore _dataStore;

        public SpecialRequestService(InMemoryDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<SpecialRequest> GetAll()
        {
            return _dataStore.SpecialRequests;
        }

        public SpecialRequest GetById(int id)
        {
            return _dataStore.SpecialRequests.FirstOrDefault(r => r.Id == id);
        }

        public List<SpecialRequest> GetByBookingId(int bookingId)
        {
            return _dataStore.SpecialRequests.Where(r => r.BookingId == bookingId).ToList();
        }

        public bool Add(SpecialRequest request)
        {
            var bookingExists = _dataStore.Bookings.Any(b => b.Id == request.BookingId);
            if (!bookingExists)
            {
                return false;
            }

            request.Id = _dataStore.GetNextRequestId();
            request.CreatedAt = DateTime.Now;
            _dataStore.SpecialRequests.Add(request);
            return true;
        }

        public void Update(SpecialRequest request)
        {
            var existing = GetById(request.Id);
            if (existing != null)
            {
                _dataStore.SpecialRequests.Remove(existing);
                _dataStore.SpecialRequests.Add(request);
            }
        }

        public void Delete(int id)
        {
            var request = GetById(id);
            if (request != null)
            {
                _dataStore.SpecialRequests.Remove(request);
            }
        }
    }
}
