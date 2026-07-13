using TrainTicketReservation.Data;
using TrainTicketReservation.Models;

namespace TrainTicketReservation.Services
{
    public class BookingService : IBookingService
    {
        private readonly InMemoryDataStore _dataStore;
        private readonly IScheduleService _scheduleService;

        public BookingService(InMemoryDataStore dataStore, IScheduleService scheduleService)
        {
            _dataStore = dataStore;
            _scheduleService = scheduleService;
        }

        public List<Booking> GetAll()
        {
            return _dataStore.Bookings;
        }

        public Booking GetById(int id)
        {
            return _dataStore.Bookings.FirstOrDefault(b => b.Id == id);
        }

        public BookingResult Add(Booking booking)
        {
            var validation = ValidateBooking(booking, null);
            if (!validation.Success)
            {
                return validation;
            }

            booking.Id = _dataStore.GetNextBookingId();
            booking.CreatedAt = DateTime.Now;
            _dataStore.Bookings.Add(booking);
            return BookingResult.Ok();
        }

        public BookingResult Update(Booking booking)
        {
            var existing = GetById(booking.Id);
            if (existing == null)
            {
                return BookingResult.Fail("Booking not found");
            }

            var validation = ValidateBooking(booking, booking.Id);
            if (!validation.Success)
            {
                return validation;
            }

            _dataStore.Bookings.Remove(existing);
            _dataStore.Bookings.Add(booking);
            return BookingResult.Ok();
        }

        public void Delete(int id)
        {
            var booking = GetById(id);
            if (booking != null)
            {
                _dataStore.Bookings.Remove(booking);

                var requests = _dataStore.SpecialRequests.Where(r => r.BookingId == id).ToList();
                foreach (var request in requests)
                {
                    _dataStore.SpecialRequests.Remove(request);
                }
            }
        }

        private BookingResult ValidateBooking(Booking booking, int? excludeBookingId)
        {
            var schedule = _scheduleService.GetById(booking.TrainScheduleId);
            if (schedule == null)
            {
                return BookingResult.Fail("Train schedule not found");
            }

            var occurrences = booking.GetOccurrences(booking.TravelDate, booking.RecurrenceEndDate ?? booking.TravelDate);

            foreach (var occurrenceDate in occurrences)
            {
                if (!schedule.OperatingDays.Contains(occurrenceDate.DayOfWeek))
                {
                    return BookingResult.Fail($"Train does not operate on {occurrenceDate.DayOfWeek}, {occurrenceDate.ToShortDateString()}");
                }

                if (schedule.IsUnderMaintenance)
                {
                    return BookingResult.Fail("Train is currently under maintenance");
                }

                var bookedSeats = 0;
                foreach (var existingBooking in _dataStore.Bookings)
                {
                    if (existingBooking.TrainScheduleId == booking.TrainScheduleId &&
                        existingBooking.Status != BookingStatus.Cancelled &&
                        (excludeBookingId == null || existingBooking.Id != excludeBookingId))
                    {
                        var existingOccurrences = existingBooking.GetOccurrences(occurrenceDate.Date, occurrenceDate.Date);
                        if (existingOccurrences.Any())
                        {
                            bookedSeats += existingBooking.SeatsBooked;
                        }
                    }
                }

                var remainingSeats = schedule.TotalSeats - bookedSeats;
                if (booking.SeatsBooked > remainingSeats)
                {
                    return BookingResult.Fail($"Not enough seats available on {occurrenceDate.ToShortDateString()}. Only {remainingSeats} seats remaining.");
                }
            }

            return BookingResult.Ok();
        }
    }
}
