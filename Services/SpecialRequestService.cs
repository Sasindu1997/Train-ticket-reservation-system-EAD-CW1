using Microsoft.EntityFrameworkCore;
using TrainTicketReservation.Data;
using TrainTicketReservation.Models;

namespace TrainTicketReservation.Services
{
    public class SpecialRequestService : ISpecialRequestService
    {
        private readonly TrainReservationDbContext _context;

        public SpecialRequestService(TrainReservationDbContext context)
        {
            _context = context;
        }

        public async Task<List<SpecialRequest>> GetAllAsync()
        {
            return await _context.SpecialRequests
                .Include(r => r.Booking)
                .ToListAsync();
        }

        public async Task<SpecialRequest?> GetByIdAsync(int id)
        {
            return await _context.SpecialRequests
                .Include(r => r.Booking)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<SpecialRequest>> GetByBookingIdAsync(int bookingId)
        {
            return await _context.SpecialRequests
                .Where(r => r.BookingId == bookingId)
                .ToListAsync();
        }

        public async Task<bool> AddAsync(SpecialRequest request)
        {
            var bookingExists = await _context.Bookings.AnyAsync(b => b.Id == request.BookingId);
            if (!bookingExists)
            {
                return false;
            }

            request.CreatedAt = DateTime.Now;
            request.UpdatedAt = DateTime.Now;
            await _context.SpecialRequests.AddAsync(request);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task UpdateAsync(SpecialRequest request)
        {
            request.UpdatedAt = DateTime.Now;
            _context.SpecialRequests.Update(request);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException("The special request was modified by another user. Please refresh and try again.");
            }
        }

        public async Task DeleteAsync(int id)
        {
            var request = await _context.SpecialRequests.FindAsync(id);
            if (request != null)
            {
                _context.SpecialRequests.Remove(request);
                await _context.SaveChangesAsync();
            }
        }

        // Synchronous wrapper methods 
        public List<SpecialRequest> GetAll() => GetAllAsync().Result;
        public SpecialRequest? GetById(int id) => GetByIdAsync(id).Result;
        public List<SpecialRequest> GetByBookingId(int bookingId) => GetByBookingIdAsync(bookingId).Result;
        public bool Add(SpecialRequest request) => AddAsync(request).Result;
        public void Update(SpecialRequest request) => UpdateAsync(request).Wait();
        public void Delete(int id) => DeleteAsync(id).Wait();
    }
}
