using TrainTicketReservation.Data;
using TrainTicketReservation.Models;

namespace TrainTicketReservation.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly InMemoryDataStore _dataStore;

        public ScheduleService(InMemoryDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<TrainSchedule> GetAll()
        {
            return _dataStore.Schedules;
        }

        public TrainSchedule GetById(int id)
        {
            return _dataStore.Schedules.FirstOrDefault(s => s.Id == id);
        }

        public void Add(TrainSchedule schedule)
        {
            schedule.Id = _dataStore.GetNextScheduleId();
            _dataStore.Schedules.Add(schedule);
        }

        public void Update(TrainSchedule schedule)
        {
            var existing = GetById(schedule.Id);
            if (existing != null)
            {
                _dataStore.Schedules.Remove(existing);
                _dataStore.Schedules.Add(schedule);
            }
        }

        public bool Delete(int id)
        {
            var hasBookings = _dataStore.Bookings.Any(b => b.TrainScheduleId == id);
            if (hasBookings)
            {
                return false;
            }

            var schedule = GetById(id);
            if (schedule != null)
            {
                _dataStore.Schedules.Remove(schedule);
                return true;
            }

            return false;
        }

        public int SeatsBookedOn(int scheduleId, DateTime date)
        {
            var total = 0;
            foreach (var booking in _dataStore.Bookings)
            {
                if (booking.TrainScheduleId == scheduleId && booking.Status != BookingStatus.Cancelled)
                {
                    var occurrences = booking.GetOccurrences(date.Date, date.Date);
                    if (occurrences.Any())
                    {
                        total += booking.SeatsBooked;
                    }
                }
            }
            return total;
        }

        public int SeatsRemainingOn(int scheduleId, DateTime date)
        {
            var schedule = GetById(scheduleId);
            if (schedule == null) return 0;

            var booked = SeatsBookedOn(scheduleId, date);
            return schedule.TotalSeats - booked;
        }
    }
}
