using Event.Core.Entities;
using Event.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Event.Data.Repositories
{
    public class EventRepository : Repository<EventItem>, IEventRepository
    {
        public EventRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<EventItem>> GetUpcomingEventsAsync()
        {
            return await _dbSet
                .Include(e => e.Category)
                .Include(e => e.EventTags)
                    .ThenInclude(et => et.Tag)
                .Where(e => e.StartDate > DateTime.Now)
                .OrderBy(e => e.StartDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<EventItem>> GetAllEventsAsync()
        {
            return await _dbSet
                .Include(e => e.Category)
                .Include(e => e.EventTags)
                    .ThenInclude(et => et.Tag)
                .OrderBy(e => e.StartDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<EventItem>> GetEventsByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Include(e => e.Category)
                .Include(e => e.EventTags)
                    .ThenInclude(et => et.Tag)
                .Where(e => e.CategoryId == categoryId)
                .OrderBy(e => e.StartDate)
                .ToListAsync();
        }

        public async Task<int> GetBookingsCountAsync(int eventId)
        {
            return await _context.Bookings
                .CountAsync(b => b.EventId == eventId && !b.IsCancelled);
        }
    }
}