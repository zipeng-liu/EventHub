namespace Event.Core.Entities
{
    public class EventBooking
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public int NumberOfTickets { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsCancelled { get; set; }
        public virtual EventItem Event { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}