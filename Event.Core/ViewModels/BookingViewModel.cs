namespace Event.Core.ViewModels
{
    public class BookingViewModel
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventStartDate { get; set; }
        public DateTime EventEndDate { get; set; }
        public string EventLocation { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public int NumberOfTickets { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsCancelled { get; set; }
        public string UserEmail { get; set; } = string.Empty;
    }
}