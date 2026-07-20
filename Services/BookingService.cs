using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TrainTicketReservation.Data;
using TrainTicketReservation.Models;

namespace TrainTicketReservation.Services
{
    public class BookingService : IBookingService
    {
        private readonly TrainReservationDbContext _context;
        private readonly IScheduleService _scheduleService;
        private readonly IMemoryCache _cache;

        public BookingService(TrainReservationDbContext context, IScheduleService scheduleService, IMemoryCache cache)
        {
            _context = context;
            _scheduleService = scheduleService;
            _cache = cache;
        }

        public async Task<List<Booking>> GetAllAsync()
        {
            return await _context.Bookings
                .Include(b => b.TrainSchedule)
                .ToListAsync();
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.TrainSchedule)
                .Include(b => b.SpecialRequests)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<BookingResult> AddAsync(Booking booking)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var validation = await ValidateBookingAsync(booking, null);
                if (!validation.Success)
                {
                    return validation;
                }

                booking.CreatedAt = DateTime.Now;
                booking.UpdatedAt = DateTime.Now;
                await _context.Bookings.AddAsync(booking);
                await _context.SaveChangesAsync();

                InvalidateCacheForBooking(booking);

                await transaction.CommitAsync();
                return BookingResult.Ok();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BookingResult.Fail($"Failed to create booking: {ex.Message}");
            }
        }

        public async Task<BookingResult> UpdateAsync(Booking booking)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await GetByIdAsync(booking.Id);
                if (existing == null)
                {
                    return BookingResult.Fail("Booking not found");
                }

                var validation = await ValidateBookingAsync(booking, booking.Id);
                if (!validation.Success)
                {
                    return validation;
                }

                booking.UpdatedAt = DateTime.Now;
                _context.Entry(existing).CurrentValues.SetValues(booking);

                await _context.SaveChangesAsync();

                InvalidateCacheForBooking(booking);

                await transaction.CommitAsync();
                return BookingResult.Ok();
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                return BookingResult.Fail("The booking was modified by another user. Please refresh and try again.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BookingResult.Fail($"Failed to update booking: {ex.Message}");
            }
        }

        public async Task DeleteAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                InvalidateCacheForBooking(booking);

                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }
        }

        private async Task<BookingResult> ValidateBookingAsync(Booking booking, int? excludeBookingId)
        {
            var schedule = await _scheduleService.GetByIdAsync(booking.TrainScheduleId);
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
                var existingBookings = await _context.Bookings
                    .Where(b => b.TrainScheduleId == booking.TrainScheduleId &&
                               b.Status != BookingStatus.Cancelled &&
                               (excludeBookingId == null || b.Id != excludeBookingId))
                    .ToListAsync();

                foreach (var existingBooking in existingBookings)
                {
                    var existingOccurrences = existingBooking.GetOccurrences(occurrenceDate.Date, occurrenceDate.Date);
                    if (existingOccurrences.Any())
                    {
                        bookedSeats += existingBooking.SeatsBooked;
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

        private void InvalidateCacheForBooking(Booking booking)
        {
            var occurrences = booking.GetOccurrences(booking.TravelDate, booking.RecurrenceEndDate ?? booking.TravelDate);
            foreach (var date in occurrences)
            {
                var cacheKey = $"seats_{booking.TrainScheduleId}_{date:yyyy-MM-dd}";
                _cache.Remove(cacheKey);
            }
        }

        // Synchronous wrapper methods 
        public List<Booking> GetAll() => GetAllAsync().Result;
        public Booking? GetById(int id) => GetByIdAsync(id).Result;
        public BookingResult Add(Booking booking) => AddAsync(booking).Result;
        public BookingResult Update(Booking booking) => UpdateAsync(booking).Result;
        public void Delete(int id) => DeleteAsync(id).Wait();
    }
}
