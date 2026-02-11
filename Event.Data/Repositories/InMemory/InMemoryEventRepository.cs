using Event.Core.Entities;
using Event.Core.Interfaces;
using System.Linq.Expressions;

namespace Event.Data.Repositories.InMemory
{
    public class InMemoryEventRepository : IEventRepository
    {
        private readonly List<EventItem> _events = new();
        private readonly List<EventBooking> _bookings = new();
        private int _nextId = 1;

        public Task<IEnumerable<EventItem>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<EventItem>>(_events);
        }

        public Task<EventItem?> GetByIdAsync(object id)
        {
            return Task.FromResult(_events.FirstOrDefault(e => e.Id == (int)id));
        }

        public Task<IEnumerable<EventItem>> FindAsync(Expression<Func<EventItem, bool>> predicate)
        {
            var func = predicate.Compile();
            return Task.FromResult(_events.Where(func).AsEnumerable());
        }

        public Task AddAsync(EventItem entity)
        {
            entity.Id = _nextId++;
            _events.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(EventItem entity)
        {
            var existing = _events.FirstOrDefault(e => e.Id == entity.Id);
            if (existing != null)
            {
                var index = _events.IndexOf(existing);
                _events[index] = entity;
            }
        }

        public Task RemoveAsync(object id)
        {
            var entity = _events.FirstOrDefault(e => e.Id == (int)id);
            if (entity != null)
            {
                _events.Remove(entity);
            }
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync()
        {
            return Task.CompletedTask;
        }

        public Task<IEnumerable<EventItem>> GetUpcomingEventsAsync()
        {
            return Task.FromResult<IEnumerable<EventItem>>(
                _events.Where(e => e.StartDate > DateTime.Now)
                .OrderBy(e => e.StartDate)
                .ToList());
        }

        public Task<IEnumerable<EventItem>> GetAllEventsAsync()
        {
            return Task.FromResult<IEnumerable<EventItem>>(
                _events.OrderBy(e => e.StartDate)
                .ToList());
        }

        public Task<IEnumerable<EventItem>> GetEventsByCategoryAsync(int categoryId)
        {
            return Task.FromResult<IEnumerable<EventItem>>(
                _events.Where(e => e.CategoryId == categoryId)
                .OrderBy(e => e.StartDate)
                .ToList());
        }

        public Task<int> GetBookingsCountAsync(int eventId)
        {
            return Task.FromResult(_bookings.Count(b => b.EventId == eventId && !b.IsCancelled));
        }
    }
}