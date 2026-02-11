using Microsoft.AspNetCore.Identity;

namespace Event.Core.Entities
{
    public class User : IdentityUser
    {
        public string? Gender { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public virtual ICollection<EventBooking> Bookings { get; set; } = new List<EventBooking>();
    }
}