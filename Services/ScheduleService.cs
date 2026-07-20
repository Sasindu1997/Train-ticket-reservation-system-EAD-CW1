using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TrainTicketReservation.Data;
using TrainTicketReservation.Models;

namespace TrainTicketReservation.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly TrainReservationDbContext _context;
        private readonly IMemoryCache _cache;

        public ScheduleService(TrainReservationDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<List<TrainSchedule>> GetAllAsync()
        {
            return await _context.TrainSchedules.ToListAsync();
        }

        public async Task<TrainSchedule?> GetByIdAsync(int id)
        {
            return await _context.TrainSchedules.FindAsync(id);
        }

        public async Task AddAsync(TrainSchedule schedule)
        {
            schedule.CreatedAt = DateTime.Now;
            schedule.UpdatedAt = DateTime.Now;
            await _context.TrainSchedules.AddAsync(schedule);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TrainSchedule schedule)
        {
            schedule.UpdatedAt = DateTime.Now;
            _context.TrainSchedules.Update(schedule);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException("The schedule was modified by another user. Please refresh and try again.");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var schedule = await GetByIdAsync(id);
            if (schedule == null)
            {
                return false;
            }

            var hasBookings = await _context.Bookings.AnyAsync(b => b.TrainScheduleId == id);
            if (hasBookings)
            {
                return false;
            }

            _context.TrainSchedules.Remove(schedule);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> SeatsBookedOnAsync(int scheduleId, DateTime date)
        {
            var cacheKey = $"seats_{scheduleId}_{date:yyyy-MM-dd}";

            if (_cache.TryGetValue(cacheKey, out int seatsBooked))
            {
                return seatsBooked;
            }

            seatsBooked = await CalculateSeatsBookedAsync(scheduleId, date);

            _cache.Set(cacheKey, seatsBooked, TimeSpan.FromMinutes(5));

            return seatsBooked;
        }

        private async Task<int> CalculateSeatsBookedAsync(int scheduleId, DateTime date)
        {
            var total = 0;

            var bookings = await _context.Bookings
                .Where(b => b.TrainScheduleId == scheduleId && b.Status != BookingStatus.Cancelled)
                .ToListAsync();

            foreach (var booking in bookings)
            {
                var occurrences = booking.GetOccurrences(date.Date, date.Date);
                if (occurrences.Any())
                {
                    total += booking.SeatsBooked;
                }
            }

            return total;
        }

        public async Task<int> SeatsRemainingOnAsync(int scheduleId, DateTime date)
        {
            var schedule = await GetByIdAsync(scheduleId);
            if (schedule == null) return 0;

            var booked = await SeatsBookedOnAsync(scheduleId, date);
            return schedule.TotalSeats - booked;
        }

        public List<TrainSchedule> GetAll() => GetAllAsync().Result;
        public TrainSchedule? GetById(int id) => GetByIdAsync(id).Result;
        public void Add(TrainSchedule schedule) => AddAsync(schedule).Wait();

        public void Update(TrainSchedule schedule)
        {
            try
            {
                UpdateAsync(schedule).Wait();
            }
            catch (AggregateException ex)
            {
                if (ex.InnerException != null)
                {
                    throw ex.InnerException;
                }
                throw;
            }
        }

        public bool Delete(int id) => DeleteAsync(id).Result;
        public int SeatsBookedOn(int scheduleId, DateTime date) => SeatsBookedOnAsync(scheduleId, date).Result;
        public int SeatsRemainingOn(int scheduleId, DateTime date) => SeatsRemainingOnAsync(scheduleId, date).Result;
    }
}
