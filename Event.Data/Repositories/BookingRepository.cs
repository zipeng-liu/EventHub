using Event.Core.Entities;
using Event.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Event.Data.Repositories
{
    public class BookingRepository : Repository<EventBooking>, IBookingRepository
    {
        public BookingRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<EventBooking>> GetUserBookingsAsync(string userId)
        {
            return await _dbSet
                .Include(b => b.Event)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<bool> CancelBookingAsync(int bookingId)
        {
            var booking = await _dbSet.FindAsync(bookingId);
            if (booking == null)
            {
                return false;
            }

            booking.IsCancelled = true;
            _context.Entry(booking).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}