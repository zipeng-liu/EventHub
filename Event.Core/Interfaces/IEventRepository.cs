using Event.Core.Entities;

namespace Event.Core.Interfaces
{
    public interface IEventRepository : IRepository<EventItem>
    {
        Task<IEnumerable<EventItem>> GetUpcomingEventsAsync();
        Task<IEnumerable<EventItem>> GetAllEventsAsync();
        Task<IEnumerable<EventItem>> GetEventsByCategoryAsync(int categoryId);
        Task<int> GetBookingsCountAsync(int eventId);
    }
}