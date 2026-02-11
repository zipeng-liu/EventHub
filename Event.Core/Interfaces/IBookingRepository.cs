using Event.Core.Entities;

namespace Event.Core.Interfaces
{
    public interface IBookingRepository : IRepository<EventBooking>
    {
        Task<IEnumerable<EventBooking>> GetUserBookingsAsync(string userId);
        Task<bool> CancelBookingAsync(int bookingId);
    }
}